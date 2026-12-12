using System.CommandLine;
using System.Globalization;

using ExpenseTracker.Application.Feature.Budgets;
using ExpenseTracker.Cli.Formatting;

using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli.Modules.Budgets;

public static partial class BudgetCommands
{
    #region Set
    private static Command CreateSetCommand(IServiceProvider provider)
    {
        var id = CommandHelpers.CreateOption<int?>(
            Constants.Arguments.IdArgument.Name,
            Constants.Arguments.IdArgument.Description);
        var year = CommandHelpers.CreateOption<int?>(Constants.Arguments.YearArgument.Name, Constants.Arguments.YearArgument.Description);
        var month = CommandHelpers.CreateOption<int>(Constants.Arguments.MonthArgument.Name, Constants.Arguments.MonthArgument.Description, required: true);
        var amount = CommandHelpers.CreateOption<decimal>(Constants.Arguments.AmountArgument.Name, Constants.Arguments.AmountArgument.Description, required: true);
        var command = new Command(Constants.Commands.Set.Name, Constants.Commands.Set.Description);
        command.Add(id);
        command.Add(year);
        command.Add(month);
        command.Add(amount);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            var handler = provider.GetRequiredService<SetBudget.Handler>();
            var result = await handler.HandleAsync(
                new SetBudget.Request
                {
                    Id = parseResult.GetValue(id) ?? 0,
                    Year = parseResult.GetValue(year) ?? DateTime.Today.Year,
                    Month = parseResult.GetValue(month),
                    Amount = parseResult.GetValue(amount)
                },
                cancellationToken);
            if (result.IsError)
            {
                return CommandHelpers.PrintErrors(result, parseResult.InvocationConfiguration.Error);
            }

            parseResult.InvocationConfiguration.Output.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                Constants.Commands.Set.Results.Success,
                result.Value.Year,
                result.Value.Month,
                MoneyFormatter.Format(result.Value.Amount)));
            return ExitCodes.Success;
        });
        return command;
    }
    #endregion
}