using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Unit.Test.Domain;

public sealed class ExpenseDefaultSpec
{
    [Fact]
    public void Default_ShouldHaveExpectedValues()
    {
        ExpenseDefault.Description.Default.Should().Be("No description");
        ExpenseDefault.Amount.Default.Should().Be(0.01m);
        ExpenseDefault.Category.Default.Should().Be("Uncategorized");
    }

    [Fact]
    public void DefaultDescription_ShouldPassValidation()
    {
        var result = ExpenseValidation.ValidateDescription(ExpenseDefault.Description.Default);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void DefaultAmount_ShouldPassValidation()
    {
        var result = ExpenseValidation.ValidateAmount(ExpenseDefault.Amount.Default);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void DefaultCategory_ShouldPassValidation()
    {
        var result = ExpenseValidation.ValidateCategory(ExpenseDefault.Category.Default);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void ExpenseCreatedFromDefaults_ShouldHaveDefaultValues()
    {
        var id = Guid.Parse("66666666-6666-6666-6666-666666666666");
        var date = new DateTime(2024, 6, 15);

        var expense = new Expense
        {
            Id = id,
            Description = ExpenseDefault.Description.Default,
            Amount = ExpenseDefault.Amount.Default,
            Date = date,
            Category = ExpenseDefault.Category.Default
        };

        expense.Description.Should().Be(ExpenseDefault.Description.Default);
        expense.Amount.Should().Be(ExpenseDefault.Amount.Default);
        expense.Category.Should().Be(ExpenseDefault.Category.Default);
    }
}
