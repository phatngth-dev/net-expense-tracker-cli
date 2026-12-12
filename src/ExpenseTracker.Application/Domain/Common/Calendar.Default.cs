namespace ExpenseTracker.Application.Domain.Common;

public static class CalendarDefault
{
    public static class Year
    {
        public const int Default = CalendarConstraint.Year.Min;
    }

    public static class Month
    {
        public const int Default = CalendarConstraint.Month.Min;
    }

    public static class Day
    {
        public const int Default = CalendarConstraint.Day.Min;
    }
}
