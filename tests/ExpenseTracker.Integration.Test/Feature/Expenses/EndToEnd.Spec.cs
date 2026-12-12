using AwesomeAssertions;

using ExpenseTracker.Application.Feature;
using ExpenseTracker.Application.Feature.Budgets;
using ExpenseTracker.Application.Feature.Categories;
using ExpenseTracker.Application.Feature.Expenses;
using ExpenseTracker.Application.Feature.Exports;
using ExpenseTracker.Application.Infrastructure;
using ExpenseTracker.Application.Infrastructure.Storages;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Integration.Test.Feature.Expenses;

[Collection("StorageEnvironment")]
public sealed class EndToEndSpec : IDisposable
{
    private readonly string _dataDirectory =
        Path.Combine(Path.GetTempPath(), $"expense-tracker-integration-{42:N}");
    private readonly string? _originalDataDirectory = Environment.GetEnvironmentVariable(
        ExpenseTrackerStorageDefault.EnvironmentVariable.Default);

    public EndToEndSpec()
    {
        Environment.SetEnvironmentVariable(
            ExpenseTrackerStorageDefault.EnvironmentVariable.Default,
            _dataDirectory);
    }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable(
            ExpenseTrackerStorageDefault.EnvironmentVariable.Default,
            _originalDataDirectory);
        try
        {
            if (Directory.Exists(_dataDirectory))
            {
                Directory.Delete(_dataDirectory, recursive: true);
            }
        }
        catch (IOException)
        {
            // Best-effort cleanup of the temporary data directory.
        }
    }

    private static ServiceProvider CreateProvider()
    {
        var configuration = new ConfigurationBuilder().Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddInfrastructure(configuration);
        services.AddFeatures(configuration);
        return services.BuildServiceProvider();
    }

    #region Tests
    [Fact]
    public async Task AddListUpdateDelete_ShouldWorkAgainstRealStorage()
    {
        await using var provider = CreateProvider();
        var addHandler = provider.GetRequiredService<AddExpense.Handler>();
        var listHandler = provider.GetRequiredService<ListExpenses.Handler>();
        var updateHandler = provider.GetRequiredService<UpdateExpense.Handler>();
        var deleteHandler = provider.GetRequiredService<DeleteExpense.Handler>();

        var added = await addHandler.HandleAsync(new AddExpense.Request
        {
            Description = "Lunch",
            Amount = 12.30m,
            Date = new DateOnly(2024, 6, 15)
        });
        added.IsError.Should().BeFalse();

        var listed = await listHandler.HandleAsync(new ListExpenses.Request());
        listed.IsError.Should().BeFalse();
        listed.Value.Should().ContainSingle()
            .Which.Description.Should().Be("Lunch");

        var updated = await updateHandler.HandleAsync(new UpdateExpense.Request
        {
            Id = added.Value.Id,
            Description = "Dinner",
            Amount = 20m
        });
        updated.IsError.Should().BeFalse();

        var afterUpdate = await listHandler.HandleAsync(new ListExpenses.Request());
        afterUpdate.Value.Should().ContainSingle()
            .Which.Amount.Should().Be(20m);

        var deleted = await deleteHandler.HandleAsync(
            new DeleteExpense.Request { Id = added.Value.Id });
        deleted.IsError.Should().BeFalse();

        var afterDelete = await listHandler.HandleAsync(new ListExpenses.Request());
        afterDelete.IsError.Should().BeFalse();
        afterDelete.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task SummarizeCurrentMonth_ShouldWarnWhenBudgetExceeded()
    {
        await using var provider = CreateProvider();
        var category = await provider.GetRequiredService<AddCategory.Handler>()
            .HandleAsync(new AddCategory.Request { Name = "Food" });
        category.IsError.Should().BeFalse();

        var today = DateOnly.FromDateTime(DateTime.Today);
        var budget = await provider.GetRequiredService<SetBudget.Handler>()
            .HandleAsync(new SetBudget.Request
            {
                Year = today.Year,
                Month = today.Month,
                Amount = 5m
            });
        budget.IsError.Should().BeFalse();

        var added = await provider.GetRequiredService<AddExpense.Handler>().HandleAsync(
            new AddExpense.Request
            {
                Description = "Lunch",
                Amount = 12.30m,
                Category = "Food",
                Date = today
            });
        added.IsError.Should().BeFalse();

        var summary = await provider.GetRequiredService<SummarizeExpenses.Handler>()
            .HandleAsync(new SummarizeExpenses.Request(Month: today.Month));

        summary.IsError.Should().BeFalse();
        summary.Value.Year.Should().Be(today.Year);
        summary.Value.Total.Should().Be(12.30m);
        summary.Value.BudgetExceeded.Should().BeTrue();
        summary.Value.Remaining.Should().Be(-7.30m);
    }

    [Fact]
    public async Task SummarizeMonthOnly_ShouldUseCurrentYear()
    {
        await using var provider = CreateProvider();
        var today = DateOnly.FromDateTime(DateTime.Today);
        var added = await provider.GetRequiredService<AddExpense.Handler>().HandleAsync(
            new AddExpense.Request
            {
                Description = "Lunch",
                Amount = 12.30m,
                Date = today
            });
        added.IsError.Should().BeFalse();

        var summary = await provider.GetRequiredService<SummarizeExpenses.Handler>()
            .HandleAsync(new SummarizeExpenses.Request(Month: today.Month));

        summary.IsError.Should().BeFalse();
        summary.Value.Year.Should().Be(today.Year);
        summary.Value.Total.Should().Be(12.30m);
        summary.Value.Count.Should().Be(1);
    }

    [Fact]
    public async Task Export_ShouldWriteCsvContentForStoredExpenses()
    {
        await using var provider = CreateProvider();
        var addHandler = provider.GetRequiredService<AddExpense.Handler>();
        (await addHandler.HandleAsync(new AddExpense.Request
        {
            Description = "Lunch",
            Amount = 12.30m,
            Date = new DateOnly(2024, 6, 15)
        })).IsError.Should().BeFalse();
        (await addHandler.HandleAsync(new AddExpense.Request
        {
            Description = "Taxi",
            Amount = 20m,
            Date = new DateOnly(2024, 6, 16)
        })).IsError.Should().BeFalse();

        var outputPath = Path.Combine(_dataDirectory, "expenses.csv");
        var exported = await provider.GetRequiredService<ExportExpenses.Handler>()
            .HandleAsync(new ExportExpenses.Request(Output: outputPath));

        exported.IsError.Should().BeFalse();
        exported.Value.Count.Should().Be(2);
        exported.Value.Files.Should().ContainSingle();
        var content = await File.ReadAllTextAsync(outputPath);
        content.Should().Contain("Id,Description,Amount,Date,Category,CreatedAt,UpdatedAt");
        content.Should().Contain("Lunch,12.30");
        content.Should().Contain("Taxi,20.00");
    }

    [Fact]
    public async Task AddExpenseWithUnknownCategory_ShouldFailUntilCategoryIsAdded()
    {
        await using var provider = CreateProvider();
        var addExpense = provider.GetRequiredService<AddExpense.Handler>();
        var request = new AddExpense.Request
        {
            Description = "Lunch",
            Amount = 12.30m,
            Category = "Nope",
            Date = new DateOnly(2024, 6, 15)
        };

        var rejected = await addExpense.HandleAsync(request);
        rejected.IsError.Should().BeTrue();
        rejected.FirstError.Code.Should().Be("Category.Name.NotFound");

        var category = await provider.GetRequiredService<AddCategory.Handler>()
            .HandleAsync(new AddCategory.Request { Name = "Nope" });
        category.IsError.Should().BeFalse();

        var accepted = await addExpense.HandleAsync(request);
        accepted.IsError.Should().BeFalse();
        accepted.Value.Category.Should().Be("Nope");
    }

    [Fact]
    public async Task AddExpense_WithBudgetForPeriod_ShouldAutoAssignBudgetId()
    {
        await using var provider = CreateProvider();
        var budget = await provider.GetRequiredService<SetBudget.Handler>()
            .HandleAsync(new SetBudget.Request { Year = 2024, Month = 6, Amount = 500m });
        budget.IsError.Should().BeFalse();
        budget.Value.Id.Should().Be(1);

        var added = await provider.GetRequiredService<AddExpense.Handler>().HandleAsync(
            new AddExpense.Request
            {
                Description = "Lunch",
                Amount = 12.30m,
                Date = new DateOnly(2024, 6, 15)
            });

        added.IsError.Should().BeFalse();
        added.Value.BudgetId.Should().Be(budget.Value.Id);
        added.Value.Id.Should().Be(1);
    }
    #endregion
}


[CollectionDefinition("StorageEnvironment", DisableParallelization = true)]
public sealed class StorageEnvironmentCollection;