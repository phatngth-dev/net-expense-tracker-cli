namespace ExpenseTracker.Application.Domain.Budgets;

public static class BudgetConstraint
{
    #region Amount
    public static class Amount
    {
        public const decimal Min = 0.0m;
        public const decimal Max = 1000000m;
        public static int DecimalPlaces = 2;
    }
    #endregion
}
