using ErrorOr;

namespace ExpenseTracker.Application.Domain.Common;

public static class CalendarError
{
    #region Year
    public static class Year
    {
        public static readonly Error Invalid = Error.Validation(
            code: "Calendar.Year.Invalid",
            description: $"Year must be between {CalendarConstraint.Year.Min} and {CalendarConstraint.Year.Max}.");
    }

    #endregion
    #region Month
    public static class Month
    {
        public static readonly Error Invalid = Error.Validation(
            code: "Calendar.Month.Invalid",
            description: $"Month must be between {CalendarConstraint.Month.Min} and {CalendarConstraint.Month.Max}.");
    }

    #endregion
    #region Day
    public static class Day
    {
        public static readonly Error Invalid = Error.Validation(
            code: "Calendar.Day.Invalid",
            description: $"Day must be between {CalendarConstraint.Day.Min} and {CalendarConstraint.Day.Max}.");
    }

    #endregion
    #region Date
    public static class Date
    {
        public static readonly Error EmptyError = Error.Validation(
            code: "Calendar.Date.Empty",
            description: "Date cannot be empty.");
    }
    #endregion
}
