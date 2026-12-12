using System.CommandLine;

using ExpenseTracker.Application.Feature.Categories;

using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli.Modules.Categories;

public static partial class CategoryCommands
{
    #region List
    private static Command CreateListCommand(IServiceProvider provider)
    {
        var command = new Command(Constants.Commands.List.Name, Constants.Commands.List.Description);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            var handler = provider.GetRequiredService<ListCategories.Handler>();
            var result = await handler.HandleAsync(new ListCategories.Request(), cancellationToken);
            if (result.IsError)
            {
                return CommandHelpers.PrintErrors(result, parseResult.InvocationConfiguration.Error);
            }

            if (result.Value.Count == 0)
            {
                parseResult.InvocationConfiguration.Output.WriteLine(Constants.Commands.List.Results.Empty);
                return ExitCodes.Success;
            }

            foreach (var category in result.Value)
            {
                parseResult.InvocationConfiguration.Output.WriteLine(FormatCategory(category));
            }

            return ExitCodes.Success;
        });
        return command;
    }
    #endregion
}