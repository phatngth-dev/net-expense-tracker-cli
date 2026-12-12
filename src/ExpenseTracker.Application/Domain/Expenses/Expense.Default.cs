namespace ExpenseTracker.Application.Domain.Expenses;

public static class ExpenseDefault
{
    #region Description
    public static class Description
    {
        public const string Default = "No description";
    }

    #endregion
    #region Amount
    public static class Amount
    {
        public const decimal Default = 0.01m;
    }

    #endregion
    #region Category
    public static class Category
    {
        public const string Default = "Uncategorized";
    }
    #endregion
}
