using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Infrastructure.Repositories;

namespace ExpenseTracker.Unit.Test.Infrastructure.Repositories;

public sealed class JsonDataStoreSpec
{
    private static string CreateTempFilePath() =>
        Path.Combine(Path.GetTempPath(), $"expense-tracker-json-{42:N}.json");

    #region Tests
    [Fact]
    public async Task SaveAndLoad_ExpenseList_ShouldRoundTrip()
    {
        var path = CreateTempFilePath();
        try
        {
            var expense = new Expense
            {
                Id = 42,
                Description = "Lunch",
                Amount = 12.30m,
                Date = new DateTime(2024, 6, 15, 12, 30, 0),
                Category = "Food",
                CreatedAt = new DateTime(2024, 6, 15, 13, 0, 0),
                UpdatedAt = new DateTime(2024, 6, 16, 9, 30, 0)
            };

            (await JsonDataStore.SaveAsync(path, [expense], CancellationToken.None))
                .IsError.Should().BeFalse();
            var loadResult = await JsonDataStore.LoadAsync<Expense>(path, CancellationToken.None);

            loadResult.IsError.Should().BeFalse();
            loadResult.Value.Should().ContainSingle();
            loadResult.Value[0].Id.Should().Be(expense.Id);
            loadResult.Value[0].Description.Should().Be(expense.Description);
            loadResult.Value[0].Amount.Should().Be(expense.Amount);
            loadResult.Value[0].Date.Should().Be(expense.Date);
            loadResult.Value[0].Category.Should().Be(expense.Category);
            loadResult.Value[0].CreatedAt.Should().Be(expense.CreatedAt);
            loadResult.Value[0].UpdatedAt.Should().Be(expense.UpdatedAt);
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
        var result = await JsonDataStore.LoadAsync<Expense>(
            CreateTempFilePath(),
            CancellationToken.None);

        result.IsError.Should().BeFalse();
        result.Value.Should().BeEmpty();
    }
    #endregion
}