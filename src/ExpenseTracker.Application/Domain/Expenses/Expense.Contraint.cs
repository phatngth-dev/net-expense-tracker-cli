namespace ExpenseTracker.Application.Domain.Expenses;

public static class ExpenseConstraint
{
    public static class Description
    {
        public static class Length
        {
            public const int Max = 100;
        }
    }

    public static class Amount
    {
        public const decimal Min = 0.0m;
        public const decimal Max = 1000000m;
        public static int DecimalPlaces = 2;
    }

    public static class Category
    {
        public static class Length
        {
            public const int Min = 1;
            public const int Max = 50;
        }
    }
    public static class Date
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
}