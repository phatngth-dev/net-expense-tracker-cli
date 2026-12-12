using AwesomeAssertions;

using ExpenseTracker.Cli.Modules.Expenses;

namespace ExpenseTracker.Cli.Test.Modules.Expenses;

public sealed class ExpenseCommandsConstantSpec
{
    #region Tests
    [Fact]
    public void ExpenseConstants_ShouldFormatTemplates()
    {
        string.Format(ExpenseCommands.Constants.Commands.Add.Results.Success, "id-1", "Lunch", "12.30", "Food", "2024-06-15")
            .Should().Be("Added expense id-1: Lunch 12.30 [Food] 2024-06-15");
        string.Format(ExpenseCommands.Constants.Commands.Summary.Results.Errors.BudgetExceeded, "7.30", "5.00", "12.30")
            .Should().Be("Warning: budget exceeded by 7.30 (budget 5.00, spent 12.30)");
        string.Format(ExpenseCommands.Constants.Commands.Export.Results.Success, 2, "out.csv")
            .Should().Be("Exported 2 expense(s) to out.csv");
        ExpenseCommands.Constants.Arguments.DescriptionArgument.Name.Should().Be("--description");
        ExpenseCommands.Constants.Arguments.DescriptionArgument.Description.Should().Be("Expense description");
        ExpenseCommands.Constants.Commands.Add.Examples.Workflow.Should().Contain("expense-cli expense add");
        ExpenseCommands.Constants.Commands.Add.Name.Should().Be("add");
        ExpenseCommands.Constants.Commands.Add.Description.Should().Be("Add an expense");
    }
    #endregion
}