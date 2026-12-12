using AwesomeAssertions;

using ExpenseTracker.Cli.Modules.Budgets;

namespace ExpenseTracker.Cli.Test.Modules.Budgets;

public sealed class BudgetCommandsConstantSpec
{
    #region Tests
    [Fact]
    public void BudgetConstants_ShouldFormatTemplates()
    {
        string.Format(BudgetCommands.Constants.Commands.Set.Results.Success, 2024, 6, "500.00")
            .Should().Be("Set budget 2024-06: 500.00");
        string.Format(BudgetCommands.Constants.Commands.Remove.Results.Success, 2024, 6)
            .Should().Be("Removed budget 2024-06.");
        BudgetCommands.Constants.Arguments.YearArgument.Name.Should().Be("--year");
        BudgetCommands.Constants.Arguments.YearArgument.Description.Should().Be("Budget year (defaults to the current year)");
        BudgetCommands.Constants.Commands.Set.Examples.Workflow.Should().Contain("expense-cli budget set");
        BudgetCommands.Constants.Commands.Set.Name.Should().Be("set");
        BudgetCommands.Constants.Commands.Set.Description.Should().Be("Set the budget for a month");
    }
    #endregion
}