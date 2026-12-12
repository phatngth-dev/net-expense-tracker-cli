using System.CommandLine;

namespace ExpenseTracker.Cli.Modules.Expenses;

public static partial class ExpenseCommands
{
    #region Commands
    public static Command Create(IServiceProvider provider)
    {
        var command = new Command(Constants.Commands.Expense.Name, Constants.Commands.Expense.Description);
        command.Add(CreateAddCommand(provider));
        command.Add(CreateUpdateCommand(provider));
        command.Add(CreateDeleteCommand(provider));
        command.Add(CreateListCommand(provider));
        command.Add(CreateSummaryCommand(provider));
        command.Add(CreateExportCommand(provider));
        return command;
    }

    public static void AddRootCommands(Command rootCommand, IServiceProvider provider)
    {
        rootCommand.Add(CreateAddCommand(provider));
        rootCommand.Add(CreateUpdateCommand(provider));
        rootCommand.Add(CreateDeleteCommand(provider));
        rootCommand.Add(CreateListCommand(provider));
        rootCommand.Add(CreateSummaryCommand(provider));
        rootCommand.Add(CreateExportCommand(provider));
    }
    #endregion
}