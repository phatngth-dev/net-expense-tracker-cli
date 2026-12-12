using System.CommandLine;

namespace ExpenseTracker.Cli.Modules.Budgets;

public static partial class BudgetCommands
{
    #region Commands
    public static Command Create(IServiceProvider provider)
    {
        var command = new Command(Constants.Commands.Budget.Name, Constants.Commands.Budget.Description);
        command.Add(CreateSetCommand(provider));
        command.Add(CreateListCommand(provider));
        command.Add(CreateUpdateCommand(provider));
        command.Add(CreateRemoveCommand(provider));
        command.Add(CreateSummarizeCommand(provider));
        return command;
    }
    #endregion
}