using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Common;

namespace ExpenseTracker.Unit.Test.Domain.Common;

public sealed class CalendarValidationSpec
{
    #region Cases
    public static TheoryData<int?> ValidYearCases => new() { 1, 2, 2024, 9999 };

    public static TheoryData<int?> InvalidYearCases => new() { (int?)null, -1, 0, 10000 };

    public static TheoryData<int?> ValidMonthCases => new() { 1, 6, 12 };

    public static TheoryData<int?> InvalidMonthCases => new() { (int?)null, -1, 0, 13, 100 };

    public static TheoryData<int?> ValidDayCases => new() { 1, 15, 31 };

    public static TheoryData<int?> InvalidDayCases => new() { (int?)null, -1, 0, 32, 100 };

    public static TheoryData<DateOnly?> ValidDateCases => new()
    {
        { new DateOnly(2024, 1, 15) },
        { DateOnly.MaxValue }
    };
    #endregion

    #region Tests
    [Theory]
    [MemberData(nameof(ValidYearCases))]
    public void ValidateYear_ValidYear_ShouldSucceed(int? year)
    {
        var result = CalendarValidation.ValidateYear(year);

        result.IsError.Should().BeFalse();
    }

    [Theory]
    [MemberData(nameof(InvalidYearCases))]
    public void ValidateYear_InvalidYear_ShouldReturnInvalidError(int? year)
    {
        var result = CalendarValidation.ValidateYear(year);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Year.Invalid.Code);
        result.FirstError.Type.Should().Be(ErrorType.Validation);
    }

    [Theory]
    [MemberData(nameof(ValidMonthCases))]
    public void ValidateMonth_ValidMonth_ShouldSucceed(int? month)
    {
        var result = CalendarValidation.ValidateMonth(month);

        result.IsError.Should().BeFalse();
    }

    [Theory]
    [MemberData(nameof(InvalidMonthCases))]
    public void ValidateMonth_InvalidMonth_ShouldReturnInvalidError(int? month)
    {
        var result = CalendarValidation.ValidateMonth(month);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Month.Invalid.Code);
        result.FirstError.Type.Should().Be(ErrorType.Validation);
    }

    [Theory]
    [MemberData(nameof(ValidDayCases))]
    public void ValidateDay_ValidDay_ShouldSucceed(int? day)
    {
        var result = CalendarValidation.ValidateDay(day);

        result.IsError.Should().BeFalse();
    }

    [Theory]
    [MemberData(nameof(InvalidDayCases))]
    public void ValidateDay_InvalidDay_ShouldReturnInvalidError(int? day)
    {
        var result = CalendarValidation.ValidateDay(day);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Day.Invalid.Code);
        result.FirstError.Type.Should().Be(ErrorType.Validation);
    }

    [Fact]
    public void ValidateDate_DefaultDate_ShouldReturnEmptyError()
    {
        var result = CalendarValidation.ValidateDate(default(DateOnly));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Date.EmptyError.Code);
    }

    [Theory]
    [MemberData(nameof(ValidDateCases))]
    public void ValidateDate_ValidDate_ShouldSucceed(DateOnly? date)
    {
        var result = CalendarValidation.ValidateDate(date);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void ValidateDate_Null_ShouldSucceed()
    {
        // Null does not match the default-value pattern, so it falls through to success.
        var result = CalendarValidation.ValidateDate(null);

        result.IsError.Should().BeFalse();
    }
    #endregion
}
