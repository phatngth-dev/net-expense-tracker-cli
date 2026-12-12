namespace ExpenseTracker.Application.Domain.Budgets;

public static class BudgetDefault
{
    #region Amount
    public static class Amount
    {
        public const decimal Default = BudgetConstraint.Amount.Min;
    }
    #endregion
}
