using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Unit.Test.Domain.Expenses;

public sealed class ExpenseDefaultSpec
{
    #region Values
    [Fact]
    public void Default_ShouldHaveExpectedValues()
    {
        ExpenseDefault.Description.Default.Should().Be("No description");
        ExpenseDefault.Amount.Default.Should().Be(0.01m);
        ExpenseDefault.Category.Default.Should().Be("Uncategorized");

        ExpenseDefault.Description.Default.Length
            .Should().BeLessThanOrEqualTo(ExpenseConstraint.Description.Length.Max);
        ExpenseDefault.Amount.Default
            .Should().BeGreaterThanOrEqualTo(ExpenseConstraint.Amount.Min)
            .And.BeLessThanOrEqualTo(ExpenseConstraint.Amount.Max);
        ExpenseDefault.Category.Default.Length
            .Should().BeGreaterThanOrEqualTo(ExpenseConstraint.Category.Length.Min)
            .And.BeLessThanOrEqualTo(ExpenseConstraint.Category.Length.Max);
    }

    #endregion
    #region Validation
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

    #endregion
    #region Creation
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

    [Fact]
    public void ExpenseCreatedFromDefaults_ShouldPassValidation()
    {
        var expense = new Expense
        {
            Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
            Description = ExpenseDefault.Description.Default,
            Amount = ExpenseDefault.Amount.Default,
            Date = new DateTime(2024, 6, 15),
            Category = ExpenseDefault.Category.Default
        };

        ExpenseValidation.ValidateId(expense.Id).IsError.Should().BeFalse();
        ExpenseValidation.ValidateDescription(expense.Description).IsError.Should().BeFalse();
        ExpenseValidation.ValidateAmount(expense.Amount).IsError.Should().BeFalse();
        ExpenseValidation.ValidateCategory(expense.Category).IsError.Should().BeFalse();
    }
    #endregion
}
