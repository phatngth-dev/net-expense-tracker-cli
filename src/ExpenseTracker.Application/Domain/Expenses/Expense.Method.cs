using ErrorOr;

namespace ExpenseTracker.Application.Domain.Expenses;

public static class ExpenseMethod
{
    #region Add
    public static ErrorOr<Expense> Add(
        int id,
        string description,
        decimal amount,
        DateTime date,
        string category,
        int? budgetId = null)
    {
        var now = DateTime.UtcNow;
        return new Expense
        {
            Id = id,
            Description = description,
            Amount = amount,
            Date = date,
            Category = category,
            BudgetId = budgetId,
            CreatedAt = now,
            UpdatedAt = now
        };
    }
    #endregion

    #region Update
    public static ErrorOr<Expense> Update(
        int id,
        string description,
        decimal amount,
        DateTime date,
        string category,
        int? budgetId = null)
    {
        var now = DateTime.UtcNow;
        return new Expense
        {
            Id = id,
            Description = description,
            Amount = amount,
            Date = date,
            Category = category,
            BudgetId = budgetId,
            CreatedAt = now,
            UpdatedAt = now
        };
    }
    #endregion

    #region Delete
    public static ErrorOr<Deleted> Delete(int id)
    {
        return Result.Deleted;
    }
    #endregion
}