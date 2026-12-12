using System.Globalization;

using ExpenseTracker.Application.Feature.Expenses;
using ExpenseTracker.Cli.Formatting;

namespace ExpenseTracker.Cli.Modules.Expenses;

public static partial class ExpenseCommands
{
    #region Formatting
    public static string FormatExpense(ExpenseModel expense) =>
        $"{expense.Id} | {expense.Description} | {MoneyFormatter.Format(expense.Amount)} | " +
        $"{expense.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} | {expense.Category}";
    #endregion
}