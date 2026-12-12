using ErrorOr;

using ExpenseTracker.Application.Domain.Common;

namespace ExpenseTracker.Application.Domain.Budgets;

public static class BudgetValidation
{
    #region Id
    public static ErrorOr<Success> ValidateId(int id)
    {
        if (id <= 0)
        {
            return BudgetError.Id.Invalid;
        }
        return Result.Success;
    }
    #endregion

    #region Amount
    public static ErrorOr<Success> ValidateAmount(decimal? amount)
    {
        return amount switch
        {
            null => BudgetError.Amount.EmptyError,
            < BudgetConstraint.Amount.Min or > BudgetConstraint.Amount.Max =>
                BudgetError.Amount.OutOfRangeError,
            _ when decimal.Round(amount ?? BudgetConstraint.Amount.Min, BudgetConstraint.Amount.DecimalPlaces) != amount =>
                BudgetError.Amount.DecimalPlacesError,
            _ => Result.Success
        };
    }

    #endregion
    #region Validate
    public static ErrorOr<Success> Validate(Budget budget)
    {
        var yearResult = CalendarValidation.ValidateYear(budget.Year);
        if (yearResult.IsError)
        {
            return yearResult.Errors;
        }

        var monthResult = CalendarValidation.ValidateMonth(budget.Month);
        if (monthResult.IsError)
        {
            return monthResult.Errors;
        }

        return ValidateAmount(budget.Amount);
    }
    #endregion
}