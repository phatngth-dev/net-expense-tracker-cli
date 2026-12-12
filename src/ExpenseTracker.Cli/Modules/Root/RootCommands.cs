using System.CommandLine;
using System.Globalization;

using ExpenseTracker.Cli.Modules.Budgets;
using ExpenseTracker.Cli.Modules.Categories;
using ExpenseTracker.Cli.Modules.Expenses;
using ExpenseTracker.Cli.Modules.Storage;

namespace ExpenseTracker.Cli.Modules.Root;

public static partial class RootCommands
{
    #region CommandTree
    public static Command Create(IServiceProvider provider)
    {
        var rootCommand = new RootCommand(Constants.Commands.Root.Description);
        ExpenseCommands.AddRootCommands(rootCommand, provider);
        rootCommand.Add(ExpenseCommands.Create(provider));
        rootCommand.Add(BudgetCommands.Create(provider));
        rootCommand.Add(CategoryCommands.Create(provider));
        rootCommand.Add(StorageCommands.Create(provider));
        rootCommand.Add(CreateHelpCommand(rootCommand));
        rootCommand.SetAction(async (parseResult, cancellationToken) =>
            await InvokeHelpAsync(rootCommand, parseResult, cancellationToken));
        return rootCommand;
    }

    #endregion
    #region Invocation
    public static async Task<int> UseCli(
        this IServiceProvider provider,
        string[] args,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);

        if (args.Contains("--version"))
        {
            var version = typeof(RootCommands).Assembly.GetName().Version;
            await output.WriteLineAsync(
                string.Format(
                    CultureInfo.InvariantCulture,
                    Constants.Messages.VersionFormat,
                    version?.ToString(3) ?? "1.0.0"),
                cancellationToken);
            return ExitCodes.Success;
        }

        var rootCommand = Create(provider);
        var parseResult = rootCommand.Parse(args);
        if (parseResult.Errors.Count > 0)
        {
            foreach (var parseError in parseResult.Errors)
            {
                await error.WriteLineAsync($"[USAGE] {parseError.Message}", cancellationToken);
            }

            return ExitCodes.Usage;
        }

        try
        {
            return await parseResult.InvokeAsync(
                new InvocationConfiguration
                {
                    Output = output,
                    Error = error,
                    EnableDefaultExceptionHandler = false
                },
                cancellationToken);
        }
        catch (Exception exception)
        {
            await error.WriteLineAsync($"Error: {exception.Message}", cancellationToken);
            return ExitCodes.Failure;
        }
    }

    #endregion
    #region CommandTree
    private static Command CreateHelpCommand(RootCommand rootCommand)
    {
        var command = new Command(
            Constants.Commands.Help.Name,
            Constants.Commands.Help.Description);
        command.SetAction(async (parseResult, cancellationToken) =>
            await InvokeHelpAsync(rootCommand, parseResult, cancellationToken));
        return command;
    }

    private static Task<int> InvokeHelpAsync(
        RootCommand rootCommand,
        ParseResult parseResult,
        CancellationToken cancellationToken) =>
        rootCommand
            .Parse(["--help"])
            .InvokeAsync(parseResult.InvocationConfiguration, cancellationToken);
    #endregion
}