using System.CommandLine;

using ExpenseTracker.Application.Feature.Expenses;

using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli.Modules.Expenses;

public static partial class ExpenseCommands
{
    #region List
    private static Command CreateListCommand(IServiceProvider provider)
    {
        var command = new Command(Constants.Commands.List.Name, Constants.Commands.List.Description);
        CommandHelpers.AddFilterOptions(command, out var description, out var month,
            out var year, out var day, out var category, out var categoryId, out var budgetId);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            var handler = provider.GetRequiredService<ListExpenses.Handler>();
            var result = await handler.HandleAsync(
                new ListExpenses.Request(
                    parseResult.GetValue(description),
                    parseResult.GetValue(month),
                    parseResult.GetValue(year),
                    parseResult.GetValue(day),
                    parseResult.GetValue(category),
                    parseResult.GetValue(categoryId),
                    parseResult.GetValue(budgetId)),
                cancellationToken);
            if (result.IsError)
            {
                return CommandHelpers.PrintErrors(result, parseResult.InvocationConfiguration.Error);
            }

            if (result.Value.Count == 0)
            {
                parseResult.InvocationConfiguration.Output.WriteLine(Constants.Commands.List.Results.Empty);
                return ExitCodes.Success;
            }

            foreach (var expense in result.Value)
            {
                parseResult.InvocationConfiguration.Output.WriteLine(FormatExpense(expense));
            }

            return ExitCodes.Success;
        });
        return command;
    }
    #endregion
}