using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Unit.Test.Domain;

public sealed class ExpenseSpec
{
    private static readonly Guid Id = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly DateTime Date = new(2024, 6, 15, 12, 30, 0);

    [Fact]
    public void Expense_Constructor_ShouldAssignAllProperties()
    {
        var expense = new Expense(Id, "Lunch", 12.30m, Date, "Food");

        expense.Id.Should().Be(Id);
        expense.Description.Should().Be("Lunch");
        expense.Amount.Should().Be(12.30m);
        expense.Date.Should().Be(Date);
        expense.Category.Should().Be("Food");
    }

    [Fact]
    public void Expense_Properties_ShouldBeSettable()
    {
        var expense = new Expense(Id, "Lunch", 12.30m, Date, "Food");
        var newId = Guid.Parse("55555555-5555-5555-5555-555555555555");
        var newDate = new DateTime(2025, 1, 1);

        expense.Id = newId;
        expense.Description = "Dinner";
        expense.Amount = 25.50m;
        expense.Date = newDate;
        expense.Category = "Travel";

        expense.Id.Should().Be(newId);
        expense.Description.Should().Be("Dinner");
        expense.Amount.Should().Be(25.50m);
        expense.Date.Should().Be(newDate);
        expense.Category.Should().Be("Travel");
    }
}
