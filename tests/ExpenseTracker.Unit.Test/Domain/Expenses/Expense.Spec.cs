using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Unit.Test.Domain.Expenses;

public sealed class ExpenseSpec
{
    private static readonly Guid Id = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly DateTime Date = new(2024, 6, 15, 12, 30, 0);
    private static readonly DateTime CreatedAt = new(2024, 6, 15, 13, 0, 0);
    private static readonly DateTime UpdatedAt = new(2024, 6, 16, 9, 0, 0);

    private static Expense CreateExpense() => new()
    {
        Id = Id,
        Description = "Lunch",
        Amount = 12.30m,
        Date = Date,
        Category = "Food",
        CreatedAt = CreatedAt,
        UpdatedAt = UpdatedAt
    };

    #region Tests
    [Fact]
    public void Expense_Properties_ShouldHoldAssignedValues()
    {
        var expense = CreateExpense();

        expense.Id.Should().Be(Id);
        expense.Description.Should().Be("Lunch");
        expense.Amount.Should().Be(12.30m);
        expense.Date.Should().Be(Date);
        expense.Category.Should().Be("Food");
        expense.CreatedAt.Should().Be(CreatedAt);
        expense.UpdatedAt.Should().Be(UpdatedAt);
    }

    [Fact]
    public void Expense_DefaultInstance_ShouldHaveDefaultValues()
    {
        var expense = new Expense();

        expense.Id.Should().Be(Guid.Empty);
        expense.Description.Should().Be(string.Empty);
        expense.Amount.Should().Be(0m);
        expense.Date.Should().Be(default(DateTime));
        expense.Category.Should().Be(string.Empty);
        expense.CreatedAt.Should().Be(default(DateTime));
        expense.UpdatedAt.Should().Be(default(DateTime));
    }

    [Fact]
    public void Expense_Properties_ShouldBeSettable()
    {
        var expense = CreateExpense();
        var newId = Guid.Parse("55555555-5555-5555-5555-555555555555");
        var newDate = new DateTime(2025, 1, 1);
        var newUpdatedAt = new DateTime(2025, 1, 2, 10, 0, 0);

        expense.Id = newId;
        expense.Description = "Dinner";
        expense.Amount = 25.50m;
        expense.Date = newDate;
        expense.Category = "Travel";
        expense.UpdatedAt = newUpdatedAt;

        expense.Id.Should().Be(newId);
        expense.Description.Should().Be("Dinner");
        expense.Amount.Should().Be(25.50m);
        expense.Date.Should().Be(newDate);
        expense.Category.Should().Be("Travel");
        expense.CreatedAt.Should().Be(CreatedAt);
        expense.UpdatedAt.Should().Be(newUpdatedAt);
    }
    #endregion
}
