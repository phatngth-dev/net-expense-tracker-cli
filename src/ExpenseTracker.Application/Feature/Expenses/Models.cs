using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Budgets;

namespace ExpenseTracker.Application.Feature.Expenses;

#region ExpenseModel
public sealed record ExpenseModel(
    Guid Id,
    string Description,
    decimal Amount,
    DateTime Date,
    string Category,
    DateTime CreatedAt,
    DateTime UpdatedAt)
{
    public static ExpenseModel FromDomain(Expense expense) => new(
        expense.Id,
        expense.Description,
        expense.Amount,
        expense.Date,
        expense.Category,
        expense.CreatedAt,
        expense.UpdatedAt);
}
#endregion

#region CategorySummary
public sealed record CategorySummary(string Category, decimal Total, int Count);
#endregion

#region ExpenseSummary
public sealed record ExpenseSummary(
    decimal Total,
    int Count,
    IReadOnlyList<CategorySummary> ByCategory,
    int? Month,
    int? Year,
    BudgetModel? Budget,
    decimal? Remaining,
    bool BudgetExceeded);
#endregion
