using AwesomeAssertions;

using ExpenseTracker.Application.Feature.Budgets;
using ExpenseTracker.Cli.Modules.Budgets;

namespace ExpenseTracker.Cli.Test.Modules.Budgets;

public sealed class BudgetCommandsFormatterSpec
{
    #region Tests
    [Fact]
    public void FormatBudget_ShouldFormatBudgetLines()
    {
        var budget = new BudgetModel(7, 2024, 6, 500m, new DateTime(2024, 6, 1), new DateTime(2024, 6, 1));

        BudgetCommands.FormatBudget(budget).Should().Be("7 | 2024-06: 500.00");
        BudgetCommands.FormatMonthlyBudget(new MonthlyBudgetSummary(8, 2024, 7, 300m)).Should().Be("2024-07: 300.00");
    }
    #endregion
}