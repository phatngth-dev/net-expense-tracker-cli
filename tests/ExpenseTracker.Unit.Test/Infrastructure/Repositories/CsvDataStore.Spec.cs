using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Infrastructure.Repositories;

namespace ExpenseTracker.Unit.Test.Infrastructure.Repositories;

public sealed class CsvDataStoreSpec
{
    private static string CreateTempFilePath() =>
        Path.Combine(Path.GetTempPath(), $"expense-tracker-csv-{42:N}.csv");

    private static Expense CreateExpense(string description = "Lunch") => new()
    {
        Id = 42,
        Description = description,
        Amount = 12.30m,
        Date = new DateTime(2024, 6, 15, 12, 30, 0),
        Category = "Food",
        CreatedAt = new DateTime(2024, 6, 15, 13, 0, 0),
        UpdatedAt = new DateTime(2024, 6, 16, 9, 30, 0)
    };

    #region Tests
    [Fact]
    public async Task SaveAndLoad_ExpenseList_ShouldRoundTrip()
    {
        var path = CreateTempFilePath();
        try
        {
            var expenses = new List<Expense>
            {
                CreateExpense(),
                CreateExpense("Lunch, \"special\"")
            };

            var saveResult = await CsvDataStore.SaveAsync(path, expenses, CancellationToken.None);
            saveResult.IsError.Should().BeFalse();

            var loadResult = await CsvDataStore.LoadAsync<Expense>(path, CancellationToken.None);

            loadResult.IsError.Should().BeFalse();
            loadResult.Value.Should().HaveCount(2);
            loadResult.Value[0].Id.Should().Be(expenses[0].Id);
            loadResult.Value[0].Description.Should().Be("Lunch");
            loadResult.Value[0].Amount.Should().Be(12.30m);
            loadResult.Value[0].Date.Should().Be(expenses[0].Date);
            loadResult.Value[0].Category.Should().Be("Food");
            loadResult.Value[0].CreatedAt.Should().Be(expenses[0].CreatedAt);
            loadResult.Value[1].Description.Should().Be("Lunch, \"special\"");
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    [Fact]
    public async Task SaveAndLoad_BudgetList_ShouldRoundTrip()
    {
        var path = CreateTempFilePath();
        try
        {
            var budgets = new List<Budget>
            {
                new() { Year = 2024, Month = 6, Amount = 500m, CreatedAt = new DateTime(2024, 6, 1, 9, 0, 0), UpdatedAt = new DateTime(2024, 6, 2, 10, 0, 0) },
                new() { Year = 2024, Month = 7, Amount = 300m, CreatedAt = new DateTime(2024, 7, 1, 9, 0, 0), UpdatedAt = new DateTime(2024, 7, 1, 9, 0, 0) }
            };

            (await CsvDataStore.SaveAsync(path, budgets, CancellationToken.None)).IsError.Should().BeFalse();
            var loadResult = await CsvDataStore.LoadAsync<Budget>(path, CancellationToken.None);

            loadResult.IsError.Should().BeFalse();
            loadResult.Value.Should().HaveCount(2);
            loadResult.Value[0].Year.Should().Be(2024);
            loadResult.Value[0].Month.Should().Be(6);
            loadResult.Value[0].Amount.Should().Be(500m);
            loadResult.Value[0].CreatedAt.Should().Be(budgets[0].CreatedAt);
            loadResult.Value[1].Month.Should().Be(7);
            loadResult.Value[1].Amount.Should().Be(300m);
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    [Fact]
    public async Task SaveAndLoad_EmptyList_ShouldRoundTripToEmpty()
    {
        var path = CreateTempFilePath();
        try
        {
            (await CsvDataStore.SaveAsync<Expense>(path, [], CancellationToken.None)).IsError.Should().BeFalse();
            var loadResult = await CsvDataStore.LoadAsync<Expense>(path, CancellationToken.None);

            loadResult.IsError.Should().BeFalse();
            loadResult.Value.Should().BeEmpty();
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    [Fact]
    public async Task Load_MissingFile_ShouldReturnEmptyList()
    {
        var result = await CsvDataStore.LoadAsync<Expense>(CreateTempFilePath(), CancellationToken.None);

        result.IsError.Should().BeFalse();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task Load_MalformedRow_ShouldReturnCorruptDataError()
    {
        var path = CreateTempFilePath();
        try
        {
            await File.WriteAllTextAsync(path, "Id,Description\nonly-one-field");

            var result = await CsvDataStore.LoadAsync<Expense>(path, CancellationToken.None);

            result.IsError.Should().BeTrue();
            result.FirstError.Code.Should().Be(JsonDataStoreError.CorruptData.Code);
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
    #endregion
}