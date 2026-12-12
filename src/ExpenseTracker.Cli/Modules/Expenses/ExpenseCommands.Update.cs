using System.CommandLine;
using System.Globalization;

using ExpenseTracker.Application.Feature.Expenses;

using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli.Modules.Expenses;

public static partial class ExpenseCommands
{
    #region Update
    private static Command CreateUpdateCommand(IServiceProvider provider)
    {
        var id = CommandHelpers.CreateOption<int>(Constants.Arguments.IdArgument.Name, Constants.Arguments.IdArgument.Description, required: true);
        var description = CommandHelpers.CreateOption<string?>(Constants.Arguments.NewDescriptionArgument.Name, Constants.Arguments.NewDescriptionArgument.Description);
        var amount = CommandHelpers.CreateOption<decimal?>(Constants.Arguments.NewAmountArgument.Name, Constants.Arguments.NewAmountArgument.Description);
        var category = CommandHelpers.CreateOption<string?>(Constants.Arguments.NewCategoryArgument.Name, Constants.Arguments.NewCategoryArgument.Description);
        var categoryId = CommandHelpers.CreateOption<int?>(Constants.Arguments.NewCategoryIdArgument.Name, Constants.Arguments.NewCategoryIdArgument.Description);
        var budgetId = CommandHelpers.CreateOption<int?>(Constants.Arguments.NewBudgetIdArgument.Name, Constants.Arguments.NewBudgetIdArgument.Description);
        var date = CommandHelpers.CreateOption<string?>(Constants.Arguments.NewDateArgument.Name, Constants.Arguments.NewDateArgument.Description);
        var command = new Command(Constants.Commands.Update.Name, Constants.Commands.Update.Description);
        command.Add(id);
        command.Add(description);
        command.Add(amount);
        command.Add(category);
        command.Add(categoryId);
        command.Add(budgetId);
        command.Add(date);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            if (!CommandHelpers.TryParseDate(parseResult.GetValue(date), out var parsedDate))
            {
                return CommandHelpers.InvalidDate(parseResult.InvocationConfiguration.Error, Constants.Commands.Update.Results.Errors.InvalidDate);
            }

            var handler = provider.GetRequiredService<UpdateExpense.Handler>();
            var result = await handler.HandleAsync(
                new UpdateExpense.Request
                {
                    Id = parseResult.GetValue(id),
                    Description = parseResult.GetValue(description),
                    Amount = parseResult.GetValue(amount),
                    Date = parsedDate,
                    Category = parseResult.GetValue(category),
                    CategoryId = parseResult.GetValue(categoryId),
                    BudgetId = parseResult.GetValue(budgetId)
                },
                cancellationToken);
            if (result.IsError)
            {
                return CommandHelpers.PrintErrors(result, parseResult.InvocationConfiguration.Error);
            }

            parseResult.InvocationConfiguration.Output.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                Constants.Commands.Update.Results.Success,
                parseResult.GetValue(id)));
            return ExitCodes.Success;
        });
        return command;
    }
    #endregion
}