namespace ExpenseTracker.Application.Domain.Common;

public static class CalendarDefault
{
    #region Year
    public static class Year
    {
        public const int Default = CalendarConstraint.Year.Min;
    }

    #endregion
    #region Month
    public static class Month
    {
        public const int Default = CalendarConstraint.Month.Min;
    }

    #endregion
    #region Day
    public static class Day
    {
        public const int Default = CalendarConstraint.Day.Min;
    }
    #endregion
}
