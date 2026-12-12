using System.CommandLine;
using System.Globalization;

using ExpenseTracker.Application.Feature.Categories;

using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli.Modules.Categories;

public static partial class CategoryCommands
{
    #region Update
    private static Command CreateUpdateCommand(IServiceProvider provider)
    {
        var id = CommandHelpers.CreateOption<int>(Constants.Arguments.IdArgument.Name, Constants.Arguments.IdArgument.Description, required: true);
        var name = CommandHelpers.CreateOption<string>(Constants.Arguments.NewNameArgument.Name, Constants.Arguments.NewNameArgument.Description, required: true);
        var command = new Command(Constants.Commands.Update.Name, Constants.Commands.Update.Description);
        command.Add(id);
        command.Add(name);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            var handler = provider.GetRequiredService<UpdateCategory.Handler>();
            var result = await handler.HandleAsync(
                new UpdateCategory.Request
                {
                    Id = parseResult.GetValue(id),
                    Name = parseResult.GetValue(name)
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