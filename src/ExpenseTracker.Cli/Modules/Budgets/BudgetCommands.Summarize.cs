using System.CommandLine;

using ExpenseTracker.Application.Feature.Budgets;
using ExpenseTracker.Cli.Formatting;

using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli.Modules.Budgets;

public static partial class BudgetCommands
{
    #region Summarize
    private static Command CreateSummarizeCommand(IServiceProvider provider)
    {
        var year = CommandHelpers.CreateOption<int?>(Constants.Arguments.YearSummaryArgument.Name, Constants.Arguments.YearSummaryArgument.Description);
        var command = new Command(Constants.Commands.Summarize.Name, Constants.Commands.Summarize.Description);
        command.Add(year);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            var handler = provider.GetRequiredService<SummarizeBudgets.Handler>();
            var result = await handler.HandleAsync(
                new SummarizeBudgets.Request(parseResult.GetValue(year)),
                cancellationToken);
            if (result.IsError)
            {
                return CommandHelpers.PrintErrors(result, parseResult.InvocationConfiguration.Error);
            }

            var budgetSummary = result.Value;
            parseResult.InvocationConfiguration.Output.WriteLine(
                $"Total: {MoneyFormatter.Format(budgetSummary.Total)} Count: {budgetSummary.Count} " +
                $"Year: {budgetSummary.Year} Average: " +
                $"{(budgetSummary.Average is { } average ? MoneyFormatter.Format(average) : "-")}");
            foreach (var monthly in budgetSummary.ByMonth)
            {
                parseResult.InvocationConfiguration.Output.WriteLine($"  {FormatMonthlyBudget(monthly)}");
            }

            return ExitCodes.Success;
        });
        return command;
    }
    #endregion
}