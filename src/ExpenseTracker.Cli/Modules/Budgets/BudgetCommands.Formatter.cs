using ExpenseTracker.Application.Feature.Budgets;
using ExpenseTracker.Cli.Formatting;

namespace ExpenseTracker.Cli.Modules.Budgets;

public static partial class BudgetCommands
{
    #region Formatting
    public static string FormatBudget(BudgetModel budget) =>
        $"{budget.Id} | {budget.Year}-{budget.Month:D2}: {MoneyFormatter.Format(budget.Amount)}";

    public static string FormatMonthlyBudget(MonthlyBudgetSummary monthly) =>
        $"{monthly.Year}-{monthly.Month:D2}: {MoneyFormatter.Format(monthly.Amount)}";
    #endregion
}