using ErrorOr;

using ExpenseTracker.Application.Domain.Common;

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
        var validationResult = Validate(id, description, amount, date, category);
        if (validationResult.IsError)
        {
            return validationResult.Errors;
        }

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
        var validationResult = Validate(id, description, amount, date, category);
        if (validationResult.IsError)
        {
            return validationResult.Errors;
        }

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
        var idResult = ExpenseValidation.ValidateId(id);
        if (idResult.IsError)
        {
            return idResult.Errors;
        }

        return Result.Deleted;
    }
    #endregion

    #region Validate
    private static ErrorOr<Success> Validate(
        Guid id,
        string description,
        decimal amount,
        DateTime date,
        string category)
    {
        var idResult = ExpenseValidation.ValidateId(id);
        if (idResult.IsError)
        {
            return idResult.Errors;
        }

        var descriptionResult = ExpenseValidation.ValidateDescription(description);
        if (descriptionResult.IsError)
        {
            return descriptionResult.Errors;
        }

        var amountResult = ExpenseValidation.ValidateAmount(amount);
        if (amountResult.IsError)
        {
            return amountResult.Errors;
        }

        var categoryResult = ExpenseValidation.ValidateCategory(category);
        if (categoryResult.IsError)
        {
            return categoryResult.Errors;
        }

        return CalendarValidation.ValidateDate(DateOnly.FromDateTime(date));
    }
    #endregion
}
