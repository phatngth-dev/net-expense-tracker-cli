using System.CommandLine;

namespace ExpenseTracker.Cli.Modules.Categories;

public static partial class CategoryCommands
{
    #region Commands
    public static Command Create(IServiceProvider provider)
    {
        var command = new Command(Constants.Commands.Category.Name, Constants.Commands.Category.Description);
        command.Add(CreateAddCommand(provider));
        command.Add(CreateListCommand(provider));
        command.Add(CreateUpdateCommand(provider));
        command.Add(CreateDeleteCommand(provider));
        command.Add(CreateSummarizeCommand(provider));
        return command;
    }
    #endregion
}