using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Common;

namespace ExpenseTracker.Unit.Test.Domain.Budgets;

public sealed class BudgetDefaultSpec
{
    #region Values
    [Fact]
    public void Default_ShouldHaveExpectedValues()
    {
        BudgetDefault.Amount.Default.Should().Be(0m);
        BudgetDefault.Amount.Default.Should().Be(BudgetConstraint.Amount.Min);
        BudgetDefault.Amount.Default
            .Should().BeLessThanOrEqualTo(BudgetConstraint.Amount.Max);
    }

    #endregion
    #region Validation
    [Fact]
    public void DefaultAmount_ShouldPassValidation()
    {
        var result = BudgetValidation.ValidateAmount(BudgetDefault.Amount.Default);

        result.IsError.Should().BeFalse();
    }

    #endregion
    #region Creation
    [Fact]
    public void BudgetCreatedFromDefaults_ShouldHaveDefaultValues()
    {
        var budget = new Budget
        {
            Year = CalendarDefault.Year.Default,
            Month = CalendarDefault.Month.Default,
            Amount = BudgetDefault.Amount.Default
        };

        budget.Year.Should().Be(CalendarDefault.Year.Default);
        budget.Month.Should().Be(CalendarDefault.Month.Default);
        budget.Amount.Should().Be(BudgetDefault.Amount.Default);
    }

    [Fact]
    public void BudgetCreatedFromDefaults_ShouldPassValidation()
    {
        var budget = new Budget
        {
            Year = CalendarDefault.Year.Default,
            Month = CalendarDefault.Month.Default,
            Amount = BudgetDefault.Amount.Default
        };

        var result = BudgetValidation.Validate(budget);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void BudgetCreatedFromDefaults_ShouldEvaluateStatus()
    {
        var budget = new Budget
        {
            Year = CalendarDefault.Year.Default,
            Month = CalendarDefault.Month.Default,
            Amount = BudgetDefault.Amount.Default
        };

        var result = BudgetStatus.Evaluate(budget, 0m);

        result.IsError.Should().BeFalse();
        result.Value.Amount.Should().Be(BudgetDefault.Amount.Default);
        result.Value.SpentAmount.Should().Be(0m);
        result.Value.Remaining.Should().Be(0m);
        result.Value.IsExceeded.Should().BeFalse();
        result.Value.IsExactlyMet.Should().BeTrue();
    }
    #endregion
}
