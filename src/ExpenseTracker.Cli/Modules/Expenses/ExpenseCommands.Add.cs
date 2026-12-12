using System.CommandLine;
using System.Globalization;

using ExpenseTracker.Application.Feature.Expenses;
using ExpenseTracker.Cli.Formatting;

using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli.Modules.Expenses;

public static partial class ExpenseCommands
{
    #region Add
    private static Command CreateAddCommand(IServiceProvider provider)
    {
        var description = CommandHelpers.CreateOption<string>(Constants.Arguments.DescriptionArgument.Name, Constants.Arguments.DescriptionArgument.Description, required: true);
        var amount = CommandHelpers.CreateOption<decimal>(Constants.Arguments.AmountArgument.Name, Constants.Arguments.AmountArgument.Description, required: true);
        var category = CommandHelpers.CreateOption<string?>(Constants.Arguments.CategoryArgument.Name, Constants.Arguments.CategoryArgument.Description);
        var categoryId = CommandHelpers.CreateOption<int?>(Constants.Arguments.CategoryIdArgument.Name, Constants.Arguments.CategoryIdArgument.Description);
        var budgetId = CommandHelpers.CreateOption<int?>(Constants.Arguments.BudgetIdArgument.Name, Constants.Arguments.BudgetIdArgument.Description);
        var date = CommandHelpers.CreateOption<string?>(Constants.Arguments.DateArgument.Name, Constants.Arguments.DateArgument.Description);
        var command = new Command(Constants.Commands.Add.Name, Constants.Commands.Add.Description)
        {
            description,
            amount,
            category,
            categoryId,
            budgetId,
            date
        };
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            if (!CommandHelpers.TryParseDate(parseResult.GetValue(date), out var parsedDate))
            {
                return CommandHelpers.InvalidDate(parseResult.InvocationConfiguration.Error, Constants.Commands.Add.Results.Errors.InvalidDate);
            }

            var handler = provider.GetRequiredService<AddExpense.Handler>();
            var result = await handler.HandleAsync(
                new AddExpense.Request
                {
                    Description = parseResult.GetValue(description)!,
                    Amount = parseResult.GetValue(amount),
                    Category = parseResult.GetValue(category),
                    CategoryId = parseResult.GetValue(categoryId),
                    BudgetId = parseResult.GetValue(budgetId),
                    Date = parsedDate
                },
                cancellationToken);
            if (result.IsError)
            {
                return CommandHelpers.PrintErrors(result, parseResult.InvocationConfiguration.Error);
            }

            parseResult.InvocationConfiguration.Output.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                Constants.Commands.Add.Results.Success,
                result.Value.Id,
                result.Value.Description,
                MoneyFormatter.Format(result.Value.Amount),
                result.Value.Category,
                result.Value.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
            return ExitCodes.Success;
        });
        return command;
    }
    #endregion
}