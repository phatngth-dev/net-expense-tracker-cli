using ErrorOr;

namespace ExpenseTracker.Application.Domain.Expenses;

public static class ExpenseMethod
{
    #region Add
    public static ErrorOr<Expense> Add(
        Guid id,
        string description,
        decimal amount,
        DateTime date,
        string category)
    {
        var now = DateTime.UtcNow;
        return new Expense
        {
            Id = id,
            Description = description,
            Amount = amount,
            Date = date,
            Category = category,
            CreatedAt = now,
            UpdatedAt = now
        };
    }
    #endregion

    #region Update
    public static ErrorOr<Expense> Update(
        Guid id,
        string description,
        decimal amount,
        DateTime date,
        string category)
    {
        var now = DateTime.UtcNow;
        return new Expense
        {
            Id = id,
            Description = description,
            Amount = amount,
            Date = date,
            Category = category,
            CreatedAt = now,
            UpdatedAt = now
        };
    }
    #endregion

    #region Delete
    public static ErrorOr<Deleted> Delete(Guid id)
    {
        return Result.Deleted;
    }
    #endregion
}
