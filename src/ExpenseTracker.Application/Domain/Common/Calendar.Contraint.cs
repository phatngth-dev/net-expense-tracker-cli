namespace ExpenseTracker.Application.Domain.Common;

public static class CalendarConstraint
{
    #region Year
    public static class Year
    {
        public const int Min = 1;
        public const int Max = 9999;
    }

    #endregion
    #region Month
    public static class Month
    {
        public const int Min = 1;
        public const int Max = 12;
    }

    #endregion
    #region Day
    public static class Day
    {
        public const int Min = 1;
        public const int Max = 31;
    }
    #endregion
}
