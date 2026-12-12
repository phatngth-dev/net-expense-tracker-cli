namespace ExpenseTracker.Application.Domain.Common;

public static class CalendarConstraint
{
    public static class Year
    {
        public const int Min = 1;
        public const int Max = 9999;
    }

    public static class Month
    {
        public const int Min = 1;
        public const int Max = 12;
    }

    public static class Day
    {
        public const int Min = 1;
        public const int Max = 31;
    }
}
