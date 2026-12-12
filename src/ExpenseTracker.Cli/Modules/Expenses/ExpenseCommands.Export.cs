using System.CommandLine;

using ExpenseTracker.Cli.Modules.Exports;

namespace ExpenseTracker.Cli.Modules.Expenses;

public static partial class ExpenseCommands
{
    #region Export
    private static Command CreateExportCommand(IServiceProvider provider) =>
        ExportCommands.CreateExportCommand(provider);
    #endregion
}