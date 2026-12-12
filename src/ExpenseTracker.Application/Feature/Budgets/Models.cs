using ExpenseTracker.Application.Domain.Budgets;

namespace ExpenseTracker.Application.Feature.Budgets;

#region BudgetModel
public sealed record BudgetModel(
    int Id,
    int Year,
    int Month,
    decimal Amount,
    DateTime CreatedAt,
    DateTime UpdatedAt)
{
    public static BudgetModel FromDomain(Budget budget) => new(
        budget.Id,
        budget.Year,
        budget.Month,
        budget.Amount,
        budget.CreatedAt,
        budget.UpdatedAt);
}
#endregion

#region MonthlyBudgetSummary
public sealed record MonthlyBudgetSummary(int Id, int Year, int Month, decimal Amount);
#endregion

#region BudgetSummary
public sealed record BudgetSummary(
    decimal Total,
    int Count,
    IReadOnlyList<MonthlyBudgetSummary> ByMonth,
    int? Year,
    decimal? Average);
#endregion