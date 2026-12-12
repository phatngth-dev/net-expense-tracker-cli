using System.Globalization;

namespace ExpenseTracker.Cli.Formatting;

public static class MoneyFormatter
{
    #region Methods
    public static string Format(decimal amount) =>
        amount.ToString("0.00", CultureInfo.InvariantCulture);
    #endregion
}