using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Common;

namespace ExpenseTracker.Unit.Test.Domain.Budgets;

public sealed class BudgetMethodSpec
{
    #region Cases
    public static TheoryData<int, int, decimal, string> InvalidCases => new()
    {
        { 0, 6, 500m, CalendarError.Year.Invalid.Code },
        { 10000, 6, 500m, CalendarError.Year.Invalid.Code },
        { 2024, 0, 500m, CalendarError.Month.Invalid.Code },
        { 2024, 13, 500m, CalendarError.Month.Invalid.Code },
        { 2024, 6, -1m, BudgetError.Amount.OutOfRangeError.Code },
        { 2024, 6, 10.999m, BudgetError.Amount.DecimalPlacesError.Code }
    };
    #endregion

    #region Tests
    [Fact]
    public void Add_ValidParameters_ShouldReturnBudget()
    {
        var result = BudgetMethod.Add(2024, 6, 500m);

        result.IsError.Should().BeFalse();
        result.Value.Year.Should().Be(2024);
        result.Value.Month.Should().Be(6);
        result.Value.Amount.Should().Be(500m);
        result.Value.CreatedAt.Should().Be(result.Value.UpdatedAt);
        result.Value.CreatedAt.Should().NotBe(default(DateTime));
    }

    [Fact]
    public void Update_ValidParameters_ShouldReturnBudget()
    {
        var result = BudgetMethod.Update(2024, 6, 750.50m);

        result.IsError.Should().BeFalse();
        result.Value.Year.Should().Be(2024);
        result.Value.Month.Should().Be(6);
        result.Value.Amount.Should().Be(750.50m);
        result.Value.CreatedAt.Should().Be(result.Value.UpdatedAt);
        result.Value.CreatedAt.Should().NotBe(default(DateTime));
    }

    [Theory]
    [MemberData(nameof(InvalidCases))]
    public void Add_InvalidParameters_ShouldReturnExpectedError(
        int year,
        int month,
        decimal amount,
        string expectedCode)
    {
        var result = BudgetMethod.Add(year, month, amount);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(expectedCode);
    }

    [Theory]
    [MemberData(nameof(InvalidCases))]
    public void Update_InvalidParameters_ShouldReturnExpectedError(
        int year,
        int month,
        decimal amount,
        string expectedCode)
    {
        var result = BudgetMethod.Update(year, month, amount);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(expectedCode);
    }

    [Fact]
    public void Add_InvalidYearAndMonth_ShouldReportYearFirst()
    {
        var result = BudgetMethod.Add(0, 13, -1m);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Year.Invalid.Code);
    }

    [Fact]
    public void Add_InvalidMonthAndAmount_ShouldReportMonthFirst()
    {
        var result = BudgetMethod.Add(2024, 13, -1m);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Month.Invalid.Code);
    }

    [Fact]
    public void Delete_ValidYearAndMonth_ShouldSucceed()
    {
        var result = BudgetMethod.Delete(2024, 6);

        result.IsError.Should().BeFalse();
    }

    [Theory]
    [InlineData(0, 6, "Calendar.Year.Invalid")]
    [InlineData(2024, 13, "Calendar.Month.Invalid")]
    public void Delete_InvalidYearOrMonth_ShouldReturnExpectedError(
        int year,
        int month,
        string expectedCode)
    {
        var result = BudgetMethod.Delete(year, month);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(expectedCode);
    }
    #endregion
}
