namespace ExpenseTracker.Application.Domain.Expenses;

public static class ExpenseMessage
{
    #region Messages
    public const string Added =
        "Expense added successfully (ID : {0}).";

    public const string Updated =
        "Expense updated successfully (ID : {0}).";

    public const string Deleted =
        "Expense deleted successfully (ID : {0}).";
    #endregion
}
