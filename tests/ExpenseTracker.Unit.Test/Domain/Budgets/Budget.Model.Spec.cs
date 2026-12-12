using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Common;

namespace ExpenseTracker.Unit.Test.Domain.Budgets;

public sealed class BudgetModelSpec
{
    private static Budget CreateBudget(
        int year = 2024,
        int month = 6,
        decimal amount = 500m) => new()
        {
            Year = year,
            Month = month,
            Amount = amount
        };

    #region Cases
    public static TheoryData<decimal, decimal, decimal, bool, bool> EvaluationCases => new()
    {
        // budget amount, spent amount, remaining, isExceeded, isExactlyMet
        { 500m, 0m, 500m, false, false },
        { 500m, 200m, 300m, false, false },
        { 500m, 500m, 0m, false, true },
        { 500m, 600m, -100m, true, false },
        { 0m, 0m, 0m, false, true },
        { 0m, 0.01m, -0.01m, true, false }
    };
    #endregion

    #region Tests
    [Theory]
    [MemberData(nameof(EvaluationCases))]
    public void Evaluate_ShouldReturnExpectedStatus(
        decimal amount,
        decimal spentAmount,
        decimal expectedRemaining,
        bool expectedExceeded,
        bool expectedExactlyMet)
    {
        var result = BudgetStatus.Evaluate(CreateBudget(amount: amount), spentAmount);

        result.IsError.Should().BeFalse();
        result.Value.Amount.Should().Be(amount);
        result.Value.SpentAmount.Should().Be(spentAmount);
        result.Value.Remaining.Should().Be(expectedRemaining);
        result.Value.IsExceeded.Should().Be(expectedExceeded);
        result.Value.IsExactlyMet.Should().Be(expectedExactlyMet);
    }

    [Fact]
    public void BudgetStatus_ShouldComputeRemainingExceededAndExactlyMet()
    {
        var status = new BudgetStatus(100m, 150m);

        status.Remaining.Should().Be(-50m);
        status.IsExceeded.Should().BeTrue();
        status.IsExactlyMet.Should().BeFalse();
    }

    [Fact]
    public void Evaluate_NegativeSpentAmount_ShouldReturnAmountRangeError()
    {
        var result = BudgetStatus.Evaluate(CreateBudget(), -0.01m);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(BudgetError.Amount.OutOfRangeError.Code);
    }

    [Theory]
    [InlineData(0, 6, 500, "Calendar.Year.Invalid")]
    [InlineData(2024, 13, 500, "Calendar.Month.Invalid")]
    [InlineData(2024, 6, 1000001, "Budget.Amount.Range")]
    [InlineData(2024, 6, 10.999, "Budget.Amount.DecimalPlaces")]
    public void Evaluate_InvalidBudget_ShouldReturnBudgetValidationError(
        int year,
        int month,
        decimal amount,
        string expectedCode)
    {
        var result = BudgetStatus.Evaluate(CreateBudget(year, month, amount), 0m);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(expectedCode);
    }

    [Fact]
    public void Evaluate_InvalidBudget_ShouldReportYearBeforeMonthAndAmount()
    {
        var result = BudgetStatus.Evaluate(CreateBudget(year: 0, month: 13, amount: -1m), -1m);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Year.Invalid.Code);
    }
    #endregion
}
