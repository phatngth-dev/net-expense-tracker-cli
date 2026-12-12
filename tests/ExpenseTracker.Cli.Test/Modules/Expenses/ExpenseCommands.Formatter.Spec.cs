using AwesomeAssertions;

using ExpenseTracker.Application.Feature.Expenses;
using ExpenseTracker.Cli.Modules.Expenses;

namespace ExpenseTracker.Cli.Test.Modules.Expenses;

public sealed class ExpenseCommandsFormatterSpec
{
    #region Tests
    [Fact]
    public void FormatExpense_ShouldFormatExpenseLine()
    {
        var expense = new ExpenseModel(
            11111111,
            "Lunch",
            12.30m,
            new DateTime(2024, 6, 15),
            "Food",
            new DateTime(2024, 6, 15, 13, 0, 0),
            new DateTime(2024, 6, 15, 13, 0, 0));

        ExpenseCommands.FormatExpense(expense)
            .Should().Be("11111111 | Lunch | 12.30 | 2024-06-15 | Food");
    }
    #endregion
}