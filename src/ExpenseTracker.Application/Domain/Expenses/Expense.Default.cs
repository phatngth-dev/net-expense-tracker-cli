namespace ExpenseTracker.Application.Domain.Expenses;

public static class ExpenseDefault
{
    public static class Description
    {
        public const string Default = "No description";
    }

    public static class Amount
    {
        public const decimal Default = 0.01m;
    }

    public static class Category
    {
        public const string Default = "Uncategorized";
    }
}
