using ErrorOr;

using ExpenseTracker.Application.Domain.Common;

namespace ExpenseTracker.Application.Domain.Budgets;

public static class BudgetMethod
{
    #region Add
    public static ErrorOr<Budget> Add(int year, int month, decimal amount)
    {
        var validationResult = Validate(year, month, amount);
        if (validationResult.IsError)
        {
            return validationResult.Errors;
        }

        var now = DateTime.UtcNow;
        return new Budget
        {
            Year = year,
            Month = month,
            Amount = amount,
            CreatedAt = now,
            UpdatedAt = now
        };
    }
    #endregion

    #region Update
    public static ErrorOr<Budget> Update(int year, int month, decimal amount)
    {
        var validationResult = Validate(year, month, amount);
        if (validationResult.IsError)
        {
            return validationResult.Errors;
        }

        var now = DateTime.UtcNow;
        return new Budget
        {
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
        var yearResult = CalendarValidation.ValidateYear(year);
        if (yearResult.IsError)
        {
            return yearResult.Errors;
        }

        var monthResult = CalendarValidation.ValidateMonth(month);
        if (monthResult.IsError)
        {
            return monthResult.Errors;
        }

        return Result.Deleted;
    }
    #endregion

    #region Validate
    private static ErrorOr<Success> Validate(int year, int month, decimal amount)
    {
        var yearResult = CalendarValidation.ValidateYear(year);
        if (yearResult.IsError)
        {
            return yearResult.Errors;
        }

        var monthResult = CalendarValidation.ValidateMonth(month);
        if (monthResult.IsError)
        {
            return monthResult.Errors;
        }

        return BudgetValidation.ValidateAmount(amount);
    }
    #endregion
}
