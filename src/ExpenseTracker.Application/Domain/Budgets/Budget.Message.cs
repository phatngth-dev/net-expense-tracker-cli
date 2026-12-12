namespace ExpenseTracker.Application.Domain.Budgets;

public static class BudgetMessage
{
    #region Messages
    public const string Remaining =
        "Budget: {0} (remaining: {1})";

    public const string Exceeded =
        "Budget exceeded by {0} (budget: {1}, spent: {2}).";

    public const string Set =
        "Budget for {0} set to {1}.";

    public const string Removed =
        "Budget for {0} removed.";

    public const string NoBudgetsFound =
        "No budgets found.";
    #endregion
}
