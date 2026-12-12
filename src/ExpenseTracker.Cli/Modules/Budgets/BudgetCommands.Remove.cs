using System.CommandLine;
using System.Globalization;

using ExpenseTracker.Application.Feature.Budgets;

using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli.Modules.Budgets;

public static partial class BudgetCommands
{
    #region Remove
    private static Command CreateRemoveCommand(IServiceProvider provider)
    {
        var year = CommandHelpers.CreateOption<int?>(Constants.Arguments.YearArgument.Name, Constants.Arguments.YearArgument.Description);
        var month = CommandHelpers.CreateOption<int>(Constants.Arguments.MonthArgument.Name, Constants.Arguments.MonthArgument.Description, required: true);
        var command = new Command(Constants.Commands.Remove.Name, Constants.Commands.Remove.Description);
        command.Add(year);
        command.Add(month);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            var handler = provider.GetRequiredService<RemoveBudget.Handler>();
            var result = await handler.HandleAsync(
                new RemoveBudget.Request
                {
                    Year = parseResult.GetValue(year) ?? DateTime.Today.Year,
                    Month = parseResult.GetValue(month)
                },
                cancellationToken);
            if (result.IsError)
            {
                return CommandHelpers.PrintErrors(result, parseResult.InvocationConfiguration.Error);
            }

            parseResult.InvocationConfiguration.Output.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                Constants.Commands.Remove.Results.Success,
                parseResult.GetValue(year) ?? DateTime.Today.Year,
                parseResult.GetValue(month)));
            return ExitCodes.Success;
        });
        return command;
    }
    #endregion
}