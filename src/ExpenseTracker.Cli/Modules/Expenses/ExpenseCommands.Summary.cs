using System.CommandLine;
using System.Globalization;

using ExpenseTracker.Application.Feature.Expenses;
using ExpenseTracker.Cli.Formatting;

using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli.Modules.Expenses;

public static partial class ExpenseCommands
{
    #region Summary
    private static Command CreateSummaryCommand(IServiceProvider provider)
    {
        var command = new Command(Constants.Commands.Summary.Name, Constants.Commands.Summary.Description);
        CommandHelpers.AddFilterOptions(command, out var description, out var month,
            out var year, out var day, out var category, out var categoryId, out var budgetId);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            var handler = provider.GetRequiredService<SummarizeExpenses.Handler>();
            var result = await handler.HandleAsync(
                new SummarizeExpenses.Request(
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

            var expenseSummary = result.Value;
            parseResult.InvocationConfiguration.Output.WriteLine(
                $"Total: {MoneyFormatter.Format(expenseSummary.Total)} Count: {expenseSummary.Count} " +
                $"Month: {expenseSummary.Month} Year: {expenseSummary.Year}");
            foreach (var entry in expenseSummary.ByCategory)
            {
                parseResult.InvocationConfiguration.Output.WriteLine($"  {entry.Category}: {MoneyFormatter.Format(entry.Total)} ({entry.Count})");
            }

            if (expenseSummary.Budget is not null)
            {
                parseResult.InvocationConfiguration.Output.WriteLine(
                    $"Budget: {MoneyFormatter.Format(expenseSummary.Budget.Amount)} " +
                    $"Remaining: {(expenseSummary.Remaining is { } remaining ? MoneyFormatter.Format(remaining) : "-")}");
            }

            if (expenseSummary.BudgetExceeded)
            {
                parseResult.InvocationConfiguration.Error.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    Constants.Commands.Summary.Results.Errors.BudgetExceeded,
                    MoneyFormatter.Format(-expenseSummary.Remaining ?? 0),
                    MoneyFormatter.Format(expenseSummary.Budget!.Amount),
                    MoneyFormatter.Format(expenseSummary.Total)));
            }

            return ExitCodes.Success;
        });
        return command;
    }
    #endregion
}