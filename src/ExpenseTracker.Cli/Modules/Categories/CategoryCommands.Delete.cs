using System.CommandLine;
using System.Globalization;

using ExpenseTracker.Application.Feature.Categories;

using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli.Modules.Categories;

public static partial class CategoryCommands
{
    #region Delete
    private static Command CreateDeleteCommand(IServiceProvider provider)
    {
        var id = CommandHelpers.CreateOption<int>(Constants.Arguments.IdArgument.Name, Constants.Arguments.IdArgument.Description, required: true);
        var command = new Command(Constants.Commands.Delete.Name, Constants.Commands.Delete.Description);
        command.Add(id);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            var handler = provider.GetRequiredService<DeleteCategory.Handler>();
            var result = await handler.HandleAsync(
                new DeleteCategory.Request { Id = parseResult.GetValue(id) },
                cancellationToken);
            if (result.IsError)
            {
                return CommandHelpers.PrintErrors(result, parseResult.InvocationConfiguration.Error);
            }

            parseResult.InvocationConfiguration.Output.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                Constants.Commands.Delete.Results.Success,
                parseResult.GetValue(id)));
            return ExitCodes.Success;
        });
        return command;
    }
    #endregion
}