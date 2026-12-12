using System.CommandLine;
using System.Globalization;

using ExpenseTracker.Application.Feature.Categories;

using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli.Modules.Categories;

public static partial class CategoryCommands
{
    #region Add
    private static Command CreateAddCommand(IServiceProvider provider)
    {
        var name = CommandHelpers.CreateOption<string>(Constants.Arguments.NameArgument.Name, Constants.Arguments.NameArgument.Description, required: true);
        var command = new Command(Constants.Commands.Add.Name, Constants.Commands.Add.Description);
        command.Add(name);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            var handler = provider.GetRequiredService<AddCategory.Handler>();
            var result = await handler.HandleAsync(
                new AddCategory.Request { Name = parseResult.GetValue(name)! },
                cancellationToken);
            if (result.IsError)
            {
                return CommandHelpers.PrintErrors(result, parseResult.InvocationConfiguration.Error);
            }

            parseResult.InvocationConfiguration.Output.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                Constants.Commands.Add.Results.Success,
                result.Value.Id,
                result.Value.Name));
            return ExitCodes.Success;
        });
        return command;
    }
    #endregion
}