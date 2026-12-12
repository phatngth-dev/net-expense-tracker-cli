using System.CommandLine;

using ExpenseTracker.Application.Feature.Categories;
using ExpenseTracker.Cli.Formatting;

using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli.Modules.Categories;

public static partial class CategoryCommands
{
    #region Summarize
    private static Command CreateSummarizeCommand(IServiceProvider provider)
    {
        var month = CommandHelpers.CreateOption<int?>(
            Constants.Arguments.MonthArgument.Name,
            Constants.Arguments.MonthArgument.Description);
        var year = CommandHelpers.CreateOption<int?>(
            Constants.Arguments.YearArgument.Name,
            Constants.Arguments.YearArgument.Description);
        var command = new Command(Constants.Commands.Summarize.Name, Constants.Commands.Summarize.Description);
        command.Add(month);
        command.Add(year);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            var handler = provider.GetRequiredService<SummarizeCategories.Handler>();
            var result = await handler.HandleAsync(
                new SummarizeCategories.Request(
                    parseResult.GetValue(month),
                    parseResult.GetValue(year)),
                cancellationToken);
            if (result.IsError)
            {
                return CommandHelpers.PrintErrors(result, parseResult.InvocationConfiguration.Error);
            }

            var summary = result.Value;
            parseResult.InvocationConfiguration.Output.WriteLine(
                $"Total: {MoneyFormatter.Format(summary.Total)} Count: {summary.Count} " +
                $"Month: {summary.Month} Year: {summary.Year}");
            foreach (var usage in summary.ByCategory)
            {
                parseResult.InvocationConfiguration.Output.WriteLine(
                    $"  {usage.Category}: {MoneyFormatter.Format(usage.Total)} ({usage.Count})");
            }

            return ExitCodes.Success;
        });
        return command;
    }
    #endregion
}