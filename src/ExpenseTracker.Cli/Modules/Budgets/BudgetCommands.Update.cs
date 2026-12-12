using System.CommandLine;
using System.Globalization;

using ExpenseTracker.Application.Feature.Budgets;
using ExpenseTracker.Cli.Formatting;

using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli.Modules.Budgets;

public static partial class BudgetCommands
{
    #region Update
    private static Command CreateUpdateCommand(IServiceProvider provider)
    {
        var year = CommandHelpers.CreateOption<int?>(Constants.Arguments.YearArgument.Name, Constants.Arguments.YearArgument.Description);
        var month = CommandHelpers.CreateOption<int>(Constants.Arguments.MonthArgument.Name, Constants.Arguments.MonthArgument.Description, required: true);
        var amount = CommandHelpers.CreateOption<decimal>(Constants.Arguments.NewAmountArgument.Name, Constants.Arguments.NewAmountArgument.Description, required: true);
        var command = new Command(Constants.Commands.Update.Name, Constants.Commands.Update.Description);
        command.Add(year);
        command.Add(month);
        command.Add(amount);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            var handler = provider.GetRequiredService<UpdateBudget.Handler>();
            var result = await handler.HandleAsync(
                new UpdateBudget.Request
                {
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
                Constants.Commands.Update.Results.Success,
                result.Value.Year,
                result.Value.Month,
                MoneyFormatter.Format(result.Value.Amount)));
            return ExitCodes.Success;
        });
        return command;
    }
    #endregion
}