using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Expenses;

namespace ExpenseTracker.Unit.Test.Feature.Expenses;

public sealed class ExpenseModelsSpec
{
    #region Tests
    [Fact]
    public void ExpenseModel_FromDomain_ShouldMapAllFields()
    {
        var id = Guid.Parse("44444444-4444-4444-4444-444444444444");
        var date = new DateTime(2024, 6, 15, 12, 30, 0);
        var createdAt = new DateTime(2024, 6, 15, 13, 0, 0);
        var updatedAt = new DateTime(2024, 6, 16, 9, 0, 0);
        var expense = new Expense
        {
            Id = id,
            Description = "Lunch",
            Amount = 12.30m,
            Date = date,
            Category = "Food",
            CreatedAt = createdAt,
            UpdatedAt = updatedAt
        };

        var model = ExpenseModel.FromDomain(expense);

        model.Id.Should().Be(id);
        model.Description.Should().Be("Lunch");
        model.Amount.Should().Be(12.30m);
        model.Date.Should().Be(date);
        model.Category.Should().Be("Food");
        model.CreatedAt.Should().Be(createdAt);
        model.UpdatedAt.Should().Be(updatedAt);
    }
    #endregion
}
