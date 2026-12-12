using ErrorOr;

namespace ExpenseTracker.Application.Domain.Budgets;

/// <summary>
/// Spending status of a <see cref="Budget"/> for a single month.
/// </summary>
public sealed record BudgetStatus(decimal Amount, decimal SpentAmount)
{
    #region Properties
    public decimal Remaining => Amount - SpentAmount;

    public bool IsExceeded => SpentAmount > Amount;

    public bool IsExactlyMet => SpentAmount == Amount;

    #endregion
    #region Methods
    public static ErrorOr<BudgetStatus> Evaluate(Budget budget, decimal spentAmount)
    {
        var validationResult = BudgetValidation.Validate(budget);
        if (validationResult.IsError)
        {
            return validationResult.Errors;
        }

        if (spentAmount < BudgetConstraint.Amount.Min)
        {
            return BudgetError.Amount.OutOfRangeError;
        }

        return new BudgetStatus(budget.Amount, spentAmount);
    }
    #endregion
}
