using ErrorOr;

namespace ExpenseTracker.Application.Domain.Budgets;

public static class BudgetMethod
{
    #region Add
    public static ErrorOr<Budget> Add(int id, int year, int month, decimal amount)
    {
        var now = DateTime.UtcNow;
        return new Budget
        {
            Id = id,
            Year = year,
            Month = month,
            Amount = amount,
            CreatedAt = now,
            UpdatedAt = now
        };
    }
    #endregion

    #region Update
    public static ErrorOr<Budget> Update(int id, int year, int month, decimal amount)
    {
        var now = DateTime.UtcNow;
        return new Budget
        {
            Id = id,
            Year = year,
            Month = month,
            Amount = amount,
            CreatedAt = now,
            UpdatedAt = now
        };
    }
    #endregion

    #region Delete
    public static ErrorOr<Deleted> Delete(int year, int month)
    {
        return Result.Deleted;
    }
    #endregion
}