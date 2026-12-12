using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Common;

namespace ExpenseTracker.Unit.Test.Domain.Budgets;

public sealed class BudgetValidationSpec
{
    #region Cases
    public static TheoryData<int> InvalidIdCases => new() { 0, -1 };

    public static TheoryData<int> ValidIdCases => new() { 1, 42 };

    public static TheoryData<decimal?, Error> InvalidAmountCases => new()
    {
        { null, BudgetError.Amount.EmptyError },
        { -0.01m, BudgetError.Amount.OutOfRangeError },
        { -100m, BudgetError.Amount.OutOfRangeError },
        { BudgetConstraint.Amount.Max + 1m, BudgetError.Amount.OutOfRangeError },
        { BudgetConstraint.Amount.Max + 0.01m, BudgetError.Amount.OutOfRangeError },
        // Range is checked before decimal places.
        { -1.234m, BudgetError.Amount.OutOfRangeError },
        { 10.999m, BudgetError.Amount.DecimalPlacesError },
        { 0.001m, BudgetError.Amount.DecimalPlacesError },
        { 1.005m, BudgetError.Amount.DecimalPlacesError }
    };

    public static TheoryData<decimal?> ValidAmountCases => new()
    {
        { BudgetConstraint.Amount.Min },
        { 0.01m },
        { 10.9m },
        { 10.99m },
        { 10.990m },
        { 999999.99m },
        { BudgetConstraint.Amount.Max }
    };

    #endregion

    #region Tests
    [Theory]
    [MemberData(nameof(InvalidAmountCases))]
    public void ValidateAmount_InvalidAmount_ShouldReturnExpectedError(
        decimal? amount,
        Error expectedError)
    {
        var result = BudgetValidation.ValidateAmount(amount);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(expectedError.Code);
        result.FirstError.Type.Should().Be(ErrorType.Validation);
    }

    [Theory]
    [MemberData(nameof(ValidAmountCases))]
    public void ValidateAmount_ValidAmount_ShouldSucceed(decimal? amount)
    {
        var result = BudgetValidation.ValidateAmount(amount);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void Validate_ValidBudget_ShouldSucceed()
    {
        var budget = new Budget { Year = 2024, Month = 6, Amount = 500m };

        var result = BudgetValidation.Validate(budget);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void Validate_InvalidYear_ShouldReportYearFirst()
    {
        var budget = new Budget { Year = 0, Month = 13, Amount = -1m };

        var result = BudgetValidation.Validate(budget);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Year.Invalid.Code);
    }

    [Fact]
    public void Validate_InvalidMonth_ShouldReportMonthBeforeAmount()
    {
        var budget = new Budget { Year = 2024, Month = 13, Amount = -1m };

        var result = BudgetValidation.Validate(budget);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Month.Invalid.Code);
    }

    [Fact]
    public void Validate_InvalidAmount_ShouldReportAmountError()
    {
        var budget = new Budget { Year = 2024, Month = 6, Amount = 10.999m };

        var result = BudgetValidation.Validate(budget);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(BudgetError.Amount.DecimalPlacesError.Code);
    }

    [Theory]
    [MemberData(nameof(InvalidIdCases))]
    public void ValidateId_InvalidId_ShouldReturnInvalidError(int id)
    {
        var result = BudgetValidation.ValidateId(id);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(BudgetError.Id.Invalid.Code);
    }

    [Theory]
    [MemberData(nameof(ValidIdCases))]
    public void ValidateId_ValidId_ShouldSucceed(int id)
    {
        var result = BudgetValidation.ValidateId(id);

        result.IsError.Should().BeFalse();
    }
    #endregion
}