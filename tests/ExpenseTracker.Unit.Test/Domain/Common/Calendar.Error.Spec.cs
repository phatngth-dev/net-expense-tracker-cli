using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Common;

namespace ExpenseTracker.Unit.Test.Domain.Common;

public sealed class CalendarErrorSpec
{
    #region Cases
    public static TheoryData<Error, string> ValidationErrorCases => new()
    {
        { CalendarError.Year.Invalid, "Calendar.Year.Invalid" },
        { CalendarError.Month.Invalid, "Calendar.Month.Invalid" },
        { CalendarError.Day.Invalid, "Calendar.Day.Invalid" },
        { CalendarError.Date.EmptyError, "Calendar.Date.Empty" }
    };

    public static TheoryData<Error, string> ValidationErrorDescriptionCases => new()
    {
        { CalendarError.Year.Invalid, "Year must be between 1 and 9999." },
        { CalendarError.Month.Invalid, "Month must be between 1 and 12." },
        { CalendarError.Day.Invalid, "Day must be between 1 and 31." },
        { CalendarError.Date.EmptyError, "Date cannot be empty." }
    };
    #endregion

    #region Tests
    [Theory]
    [MemberData(nameof(ValidationErrorCases))]
    public void CalendarError_ShouldHaveCorrectCode(Error error, string expectedCode)
    {
        error.Type.Should().Be(ErrorType.Validation);
        error.Code.Should().Be(expectedCode);
        error.Description.Should().NotBeNullOrWhiteSpace();
    }

    [Theory]
    [MemberData(nameof(ValidationErrorDescriptionCases))]
    public void CalendarError_ShouldHaveCorrectDescription(
        Error error,
        string expectedDescription)
    {
        error.Description.Should().Be(expectedDescription);
    }
    #endregion
}
