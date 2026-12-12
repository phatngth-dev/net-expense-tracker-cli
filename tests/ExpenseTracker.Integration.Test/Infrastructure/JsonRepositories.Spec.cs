using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Infrastructure;
using ExpenseTracker.Application.Infrastructure.Storages;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Integration.Test.Infrastructure;

[Collection("StorageEnvironment")]
public sealed class JsonRepositoriesSpec : IDisposable
{
    private static readonly int ExpenseId = 11111111;
    private static readonly int CategoryId = 22222222;

    private readonly string _dataDirectory =
        Path.Combine(Path.GetTempPath(), $"expense-tracker-integration-{42:N}");
    private readonly string? _originalDataDirectory = Environment.GetEnvironmentVariable(
        ExpenseTrackerStorageDefault.EnvironmentVariable.Default);

    public JsonRepositoriesSpec()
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

    private static ServiceProvider CreateProvider(StorageMode mode)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [StorageModeResolver.ConfigurationKey] = mode.ToString()
            })
            .Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddInfrastructure(configuration);
        return services.BuildServiceProvider();
    }

    private static ServiceProvider CreateProvider()
    {
        var configuration = new ConfigurationBuilder().Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddInfrastructure(configuration);
        return services.BuildServiceProvider();
    }

    private static Expense CreateExpense() => new()
    {
        Id = ExpenseId,
        Description = "Lunch",
        Amount = 12.30m,
        Date = new DateTime(2024, 6, 15),
        Category = "Food",
        CreatedAt = new DateTime(2024, 6, 15, 13, 0, 0),
        UpdatedAt = new DateTime(2024, 6, 15, 13, 0, 0)
    };

    #region Tests
    [Fact]
    public async Task ExpenseRepository_ShouldPersistAcrossInstances()
    {
        await using (var provider = CreateProvider())
        {
            var repository = provider.GetRequiredService<IExpenseRepository>();
            var added = await repository.AddAsync(CreateExpense());
            added.IsError.Should().BeFalse();
        }

        File.Exists(Path.Combine(_dataDirectory, "expenses.json")).Should().BeTrue();

        await using var secondProvider = CreateProvider();
        var secondRepository = secondProvider.GetRequiredService<IExpenseRepository>();
        var fetched = await secondRepository.GetByIdAsync(ExpenseId);

        fetched.IsError.Should().BeFalse();
        fetched.Value.Description.Should().Be("Lunch");
        fetched.Value.Amount.Should().Be(12.30m);
    }

    [Fact]
    public async Task ExpenseRepository_DuplicateAdd_ShouldReturnAlreadyExists()
    {
        await using var provider = CreateProvider();
        var repository = provider.GetRequiredService<IExpenseRepository>();
        (await repository.AddAsync(CreateExpense())).IsError.Should().BeFalse();

        var duplicate = await repository.AddAsync(CreateExpense());

        duplicate.IsError.Should().BeTrue();
        duplicate.FirstError.Code.Should().Be(ExpenseError.Repository.AlreadyExists(ExpenseId).Code);
    }

    [Fact]
    public async Task ExpenseRepository_UpdateAndDeleteMissing_ShouldReturnNotFound()
    {
        await using var provider = CreateProvider();
        var repository = provider.GetRequiredService<IExpenseRepository>();

        var updated = await repository.UpdateAsync(CreateExpense());
        var deleted = await repository.DeleteAsync(ExpenseId);

        updated.IsError.Should().BeTrue();
        updated.FirstError.Code.Should().Be(ExpenseError.Repository.NotFound(ExpenseId).Code);
        deleted.IsError.Should().BeTrue();
        deleted.FirstError.Code.Should().Be(ExpenseError.Repository.NotFound(ExpenseId).Code);
    }

    [Fact]
    public async Task BudgetRepository_SetFindReplaceDelete_ShouldRoundTripThroughFile()
    {
        await using var provider = CreateProvider();
        var repository = provider.GetRequiredService<IBudgetRepository>();

        (await repository.SetBudgetAsync(new Budget { Year = 2024, Month = 6, Amount = 500m }))
            .IsError.Should().BeFalse();
        var found = await repository.FindBudgetAsync(2024, 6);
        found.IsError.Should().BeFalse();
        found.Value!.Amount.Should().Be(500m);

        (await repository.SetBudgetAsync(new Budget { Year = 2024, Month = 6, Amount = 750m }))
            .IsError.Should().BeFalse();
        var replaced = await repository.FindBudgetAsync(2024, 6);
        replaced.Value!.Amount.Should().Be(750m);

        (await repository.DeleteBudgetAsync(2024, 6)).IsError.Should().BeFalse();
        var afterDelete = await repository.FindBudgetAsync(2024, 6);
        afterDelete.IsError.Should().BeFalse();
        afterDelete.Value.Should().BeNull();
        File.Exists(Path.Combine(_dataDirectory, "budgets.json")).Should().BeTrue();
    }

    [Fact]
    public async Task CategoryRepository_DuplicateName_ShouldReturnAlreadyExists()
    {
        await using var provider = CreateProvider();
        var repository = provider.GetRequiredService<ICategoryRepository>();
        var category = new Category
        {
            Id = CategoryId,
            Name = "Food",
            CreatedAt = new DateTime(2024, 6, 1),
            UpdatedAt = new DateTime(2024, 6, 1)
        };
        (await repository.AddAsync(category)).IsError.Should().BeFalse();

        var duplicate = await repository.AddAsync(new Category
        {
            Id = 42,
            Name = "food",
            CreatedAt = new DateTime(2024, 6, 2),
            UpdatedAt = new DateTime(2024, 6, 2)
        });

        duplicate.IsError.Should().BeTrue();
        duplicate.FirstError.Code.Should().Be(CategoryError.Repository.AlreadyExists(CategoryId).Code);
    }

    [Fact]
    public async Task ExpenseRepository_UnchangedFile_ShouldServeFromCacheWithoutRereading()
    {
        await using var provider = CreateProvider();
        var repository = provider.GetRequiredService<IExpenseRepository>();
        (await repository.AddAsync(CreateExpense())).IsError.Should().BeFalse();

        var path = Path.Combine(_dataDirectory, "expenses.json");
        var stamp = File.GetLastWriteTimeUtc(path);

        // Same-length edit with the original stamp restored: the cached
        // content is served without re-reading the file.
        var changed = File.ReadAllText(path).Replace("Lunch", "Pizza", StringComparison.Ordinal);
        File.WriteAllText(path, changed);
        File.SetLastWriteTimeUtc(path, stamp);

        var cached = await repository.GetByIdAsync(ExpenseId);
        cached.IsError.Should().BeFalse();
        cached.Value.Description.Should().Be("Lunch");

        // A changed stamp invalidates the cache and reloads from disk.
        File.SetLastWriteTimeUtc(path, stamp.AddMinutes(1));
        var reloaded = await repository.GetByIdAsync(ExpenseId);
        reloaded.IsError.Should().BeFalse();
        reloaded.Value.Description.Should().Be("Pizza");
    }

    [Fact]
    public async Task ExpenseRepository_CsvMode_ShouldPersistToCsvFile()
    {
        await using var provider = CreateProvider(StorageMode.Csv);
        var repository = provider.GetRequiredService<IExpenseRepository>();

        (await repository.AddAsync(CreateExpense())).IsError.Should().BeFalse();

        File.Exists(Path.Combine(_dataDirectory, "expenses.csv")).Should().BeTrue();
        File.Exists(Path.Combine(_dataDirectory, "expenses.json")).Should().BeFalse();
        var fetched = await repository.GetByIdAsync(ExpenseId);
        fetched.IsError.Should().BeFalse();
        fetched.Value.Description.Should().Be("Lunch");
    }

    [Fact]
    public async Task ExpenseRepository_TextMode_ShouldPersistToTextFile()
    {
        await using var provider = CreateProvider(StorageMode.Text);
        var repository = provider.GetRequiredService<IExpenseRepository>();

        (await repository.AddAsync(CreateExpense())).IsError.Should().BeFalse();

        File.Exists(Path.Combine(_dataDirectory, "expenses.txt")).Should().BeTrue();
        var fetched = await repository.GetByIdAsync(ExpenseId);
        fetched.IsError.Should().BeFalse();
        fetched.Value.Amount.Should().Be(12.30m);
    }

    [Fact]
    public async Task BudgetRepository_GetById_ShouldFindAndReportMissing()
    {
        await using var provider = CreateProvider();
        var repository = provider.GetRequiredService<IBudgetRepository>();
        (await repository.SetBudgetAsync(new Budget { Year = 2024, Month = 6, Amount = 500m }))
            .IsError.Should().BeFalse();

        var found = await repository.GetByIdAsync(1);
        found.IsError.Should().BeFalse();
        found.Value.Year.Should().Be(2024);
        found.Value.Month.Should().Be(6);

        var missing = await repository.GetByIdAsync(99);
        missing.IsError.Should().BeTrue();
        missing.FirstError.Code.Should().Be(BudgetError.Repository.NotFoundById(99).Code);
    }

    [Fact]
    public async Task BudgetRepository_SetExplicitDuplicateId_ShouldReturnAlreadyExists()
    {
        await using var provider = CreateProvider();
        var repository = provider.GetRequiredService<IBudgetRepository>();
        (await repository.SetBudgetAsync(new Budget { Id = 5, Year = 2024, Month = 6, Amount = 500m }))
            .IsError.Should().BeFalse();

        var duplicatePeriod = await repository.SetBudgetAsync(
            new Budget { Id = 6, Year = 2024, Month = 6, Amount = 600m });
        duplicatePeriod.IsError.Should().BeTrue();
        duplicatePeriod.FirstError.Code.Should().Be(BudgetError.Repository.AlreadyExists(5).Code);

        var duplicateId = await repository.SetBudgetAsync(
            new Budget { Id = 5, Year = 2024, Month = 7, Amount = 700m });
        duplicateId.IsError.Should().BeTrue();
        duplicateId.FirstError.Code.Should().Be(BudgetError.Repository.AlreadyExists(5).Code);
    }

    [Fact]
    public async Task CategoryRepository_UpdateDuplicateName_ShouldReturnAlreadyExists()
    {
        await using var provider = CreateProvider();
        var repository = provider.GetRequiredService<ICategoryRepository>();
        (await repository.AddAsync(new Category
        {
            Id = CategoryId,
            Name = "Food",
            CreatedAt = new DateTime(2024, 6, 1),
            UpdatedAt = new DateTime(2024, 6, 1)
        })).IsError.Should().BeFalse();
        var travelId = 2;
        (await repository.AddAsync(new Category
        {
            Id = travelId,
            Name = "Travel",
            CreatedAt = new DateTime(2024, 6, 1),
            UpdatedAt = new DateTime(2024, 6, 1)
        })).IsError.Should().BeFalse();

        var duplicate = await repository.UpdateAsync(new Category
        {
            Id = travelId,
            Name = "food",
            CreatedAt = new DateTime(2024, 6, 1),
            UpdatedAt = new DateTime(2024, 6, 2)
        });

        duplicate.IsError.Should().BeTrue();
        duplicate.FirstError.Code.Should().Be(CategoryError.Repository.AlreadyExists(CategoryId).Code);
    }

    [Fact]
    public async Task CategoryRepository_DeleteMissing_ShouldReturnNotFound()
    {
        await using var provider = CreateProvider();
        var repository = provider.GetRequiredService<ICategoryRepository>();

        var result = await repository.DeleteAsync(99);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CategoryError.Repository.NotFound(99).Code);
    }

    [Fact]
    public async Task ExpenseRepository_AddNegativeId_ShouldReturnInvalidError()
    {
        await using var provider = CreateProvider();
        var repository = provider.GetRequiredService<IExpenseRepository>();
        var expense = CreateExpense();
        expense.Id = -1;

        var result = await repository.AddAsync(expense);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Id.Invalid.Code);
    }

    [Fact]
    public async Task ExpenseRepository_GetAllInvalidFilter_ShouldReturnFilterError()
    {
        await using var provider = CreateProvider();
        var repository = provider.GetRequiredService<IExpenseRepository>();
        (await repository.AddAsync(CreateExpense())).IsError.Should().BeFalse();

        var result = await repository.GetAllAsync(new ExpenseFilter(Month: 13));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Month.Invalid.Code);
    }
    #endregion
}