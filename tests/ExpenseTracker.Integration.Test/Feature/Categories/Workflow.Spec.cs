using AwesomeAssertions;

using ExpenseTracker.Application.Feature;
using ExpenseTracker.Application.Feature.Categories;
using ExpenseTracker.Application.Feature.Expenses;
using ExpenseTracker.Application.Infrastructure;
using ExpenseTracker.Application.Infrastructure.Storages;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Integration.Test.Feature.Categories;

[Collection("StorageEnvironment")]
public sealed class CategoryWorkflowSpec : IDisposable
{
    private readonly string _dataDirectory =
        Path.Combine(Path.GetTempPath(), $"expense-tracker-integration-{42:N}");
    private readonly string? _originalDataDirectory = Environment.GetEnvironmentVariable(
        ExpenseTrackerStorageDefault.EnvironmentVariable.Default);

    public CategoryWorkflowSpec()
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
    public async Task RenameCategory_ShouldCascadeToStoredExpenses()
    {
        await using var provider = CreateProvider();
        var category = await provider.GetRequiredService<AddCategory.Handler>()
            .HandleAsync(new AddCategory.Request { Name = "Food" });
        category.IsError.Should().BeFalse();

        var expense = await provider.GetRequiredService<AddExpense.Handler>().HandleAsync(
            new AddExpense.Request
            {
                Description = "Lunch",
                Amount = 12.30m,
                Category = "Food",
                Date = new DateOnly(2024, 6, 15)
            });
        expense.IsError.Should().BeFalse();

        var updated = await provider.GetRequiredService<UpdateCategory.Handler>()
            .HandleAsync(new UpdateCategory.Request { Id = category.Value.Id, Name = "Travel" });
        updated.IsError.Should().BeFalse();

        var listed = await provider.GetRequiredService<ListExpenses.Handler>()
            .HandleAsync(new ListExpenses.Request());
        listed.IsError.Should().BeFalse();
        listed.Value.Should().ContainSingle()
            .Which.Category.Should().Be("Travel");
    }

    [Fact]
    public async Task DeleteCategoryInUse_ShouldFailUntilExpenseIsDeleted()
    {
        await using var provider = CreateProvider();
        var category = await provider.GetRequiredService<AddCategory.Handler>()
            .HandleAsync(new AddCategory.Request { Name = "Food" });
        category.IsError.Should().BeFalse();

        var expense = await provider.GetRequiredService<AddExpense.Handler>().HandleAsync(
            new AddExpense.Request
            {
                Description = "Lunch",
                Amount = 12.30m,
                Category = "Food",
                Date = new DateOnly(2024, 6, 15)
            });
        expense.IsError.Should().BeFalse();

        var deleteHandler = provider.GetRequiredService<DeleteCategory.Handler>();
        var blocked = await deleteHandler.HandleAsync(
            new DeleteCategory.Request { Id = category.Value.Id });
        blocked.IsError.Should().BeTrue();
        blocked.FirstError.Code.Should().Be("Category.Repository.InUse");

        var expenseDeleted = await provider.GetRequiredService<DeleteExpense.Handler>()
            .HandleAsync(new DeleteExpense.Request { Id = expense.Value.Id });
        expenseDeleted.IsError.Should().BeFalse();

        var deleted = await deleteHandler.HandleAsync(
            new DeleteCategory.Request { Id = category.Value.Id });
        deleted.IsError.Should().BeFalse();
    }

    [Fact]
    public async Task SummarizeCategories_ShouldReportUsagePerCategory()
    {
        await using var provider = CreateProvider();
        (await provider.GetRequiredService<AddCategory.Handler>()
            .HandleAsync(new AddCategory.Request { Name = "Food" })).IsError.Should().BeFalse();
        (await provider.GetRequiredService<AddCategory.Handler>()
            .HandleAsync(new AddCategory.Request { Name = "Travel" })).IsError.Should().BeFalse();
        (await provider.GetRequiredService<AddExpense.Handler>().HandleAsync(
            new AddExpense.Request
            {
                Description = "Lunch",
                Amount = 12.30m,
                Category = "Food",
                Date = new DateOnly(2024, 6, 15)
            })).IsError.Should().BeFalse();

        var summary = await provider.GetRequiredService<SummarizeCategories.Handler>()
            .HandleAsync(new SummarizeCategories.Request());

        summary.IsError.Should().BeFalse();
        summary.Value.Total.Should().Be(12.30m);
        summary.Value.Count.Should().Be(1);
        summary.Value.ByCategory.Should().HaveCount(2);
        summary.Value.ByCategory[0].Category.Should().Be("Food");
        summary.Value.ByCategory[0].Count.Should().Be(1);
        summary.Value.ByCategory[0].Total.Should().Be(12.30m);
        summary.Value.ByCategory[1].Category.Should().Be("Travel");
        summary.Value.ByCategory[1].Count.Should().Be(0);
    }
    #endregion
}