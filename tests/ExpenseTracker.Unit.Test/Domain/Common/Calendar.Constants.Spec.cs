using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Common;

namespace ExpenseTracker.Unit.Test.Domain.Common;

public sealed class CalendarConstantsSpec
{
    #region Constraints
    [Fact]
    public void Constraint_ShouldHaveExpectedValues()
    {
        CalendarConstraint.Year.Min.Should().Be(1);
        CalendarConstraint.Year.Max.Should().Be(9999);

        CalendarConstraint.Month.Min.Should().Be(1);
        CalendarConstraint.Month.Max.Should().Be(12);

        CalendarConstraint.Day.Min.Should().Be(1);
        CalendarConstraint.Day.Max.Should().Be(31);
    }
    #endregion
}
