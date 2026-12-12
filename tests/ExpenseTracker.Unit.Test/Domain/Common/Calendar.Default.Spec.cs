using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Common;

namespace ExpenseTracker.Unit.Test.Domain.Common;

public sealed class CalendarDefaultSpec
{
    #region Values
    [Fact]
    public void Default_ShouldHaveExpectedValues()
    {
        CalendarDefault.Year.Default.Should().Be(1);
        CalendarDefault.Month.Default.Should().Be(1);
        CalendarDefault.Day.Default.Should().Be(1);

        CalendarDefault.Year.Default.Should().Be(CalendarConstraint.Year.Min);
        CalendarDefault.Month.Default.Should().Be(CalendarConstraint.Month.Min);
        CalendarDefault.Day.Default.Should().Be(CalendarConstraint.Day.Min);
    }

    #endregion
    #region Validation
    [Fact]
    public void DefaultYear_ShouldPassValidation()
    {
        var result = CalendarValidation.ValidateYear(CalendarDefault.Year.Default);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void DefaultMonth_ShouldPassValidation()
    {
        var result = CalendarValidation.ValidateMonth(CalendarDefault.Month.Default);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void DefaultDay_ShouldPassValidation()
    {
        var result = CalendarValidation.ValidateDay(CalendarDefault.Day.Default);

        result.IsError.Should().BeFalse();
    }

    #endregion
    #region Creation
    [Fact]
    public void DateCreatedFromDefaults_ShouldUseDefaultComponents()
    {
        var date = new DateOnly(
            CalendarDefault.Year.Default,
            CalendarDefault.Month.Default,
            CalendarDefault.Day.Default);

        date.Should().Be(new DateOnly(1, 1, 1));
        // Each component passes its own validation. The combined 0001-01-01
        // equals default(DateOnly), which ValidateDate treats as empty, so
        // defaults are validated per component rather than as a whole date.
        CalendarValidation.ValidateYear(date.Year).IsError.Should().BeFalse();
        CalendarValidation.ValidateMonth(date.Month).IsError.Should().BeFalse();
        CalendarValidation.ValidateDay(date.Day).IsError.Should().BeFalse();
    }

    [Fact]
    public void DateCreatedFromDefaults_ShouldBeWithinConstraints()
    {
        var date = new DateOnly(
            CalendarDefault.Year.Default,
            CalendarDefault.Month.Default,
            CalendarDefault.Day.Default);

        date.Year.Should().BeInRange(CalendarConstraint.Year.Min, CalendarConstraint.Year.Max);
        date.Month.Should().BeInRange(CalendarConstraint.Month.Min, CalendarConstraint.Month.Max);
        date.Day.Should().BeInRange(CalendarConstraint.Day.Min, CalendarConstraint.Day.Max);
    }
    #endregion
}
