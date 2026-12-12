using System.CommandLine;

using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Feature.Budgets;

using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli.Modules.Budgets;

public static partial class BudgetCommands
{
    #region List
    private static Command CreateListCommand(IServiceProvider provider)
    {
        var year = CommandHelpers.CreateOption<int?>(Constants.Arguments.YearFilterArgument.Name, Constants.Arguments.YearFilterArgument.Description);
        var command = new Command(Constants.Commands.List.Name, Constants.Commands.List.Description);
        command.Add(year);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            var requestedYear = parseResult.GetValue(year);
            if (requestedYear is { } value)
            {
                var yearResult = CalendarValidation.ValidateYear(value);
                if (yearResult.IsError)
                {
                    CommandHelpers.PrintError(yearResult.FirstError, parseResult.InvocationConfiguration.Error);
                    return ExitCodes.Failure;
                }
            }

            var handler = provider.GetRequiredService<ListBudgets.Handler>();
            var result = await handler.HandleAsync(new ListBudgets.Request(), cancellationToken);
            if (result.IsError)
            {
                return CommandHelpers.PrintErrors(result, parseResult.InvocationConfiguration.Error);
            }

            var budgets = result.Value.Where(
                budget => requestedYear is null || budget.Year == requestedYear).ToList();
            if (budgets.Count == 0)
            {
                parseResult.InvocationConfiguration.Output.WriteLine(Constants.Commands.List.Results.Empty);
                return ExitCodes.Success;
            }

            foreach (var budget in budgets)
            {
                parseResult.InvocationConfiguration.Output.WriteLine(FormatBudget(budget));
            }

            return ExitCodes.Success;
        });
        return command;
    }
    #endregion
}