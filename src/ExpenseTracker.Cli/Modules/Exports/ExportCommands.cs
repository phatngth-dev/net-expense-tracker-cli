using System.CommandLine;
using System.Globalization;

using ExpenseTracker.Application.Feature.Exports;

using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli.Modules.Exports;

public static partial class ExportCommands
{
    #region Export
    public static Command CreateExportCommand(IServiceProvider provider)
    {
        var command = new Command(
            Constants.Commands.Export.Name,
            Constants.Commands.Export.Description);
        CommandHelpers.AddFilterOptions(command, out var description, out var month,
            out var year, out var day, out var category, out var categoryId, out var budgetId);
        var format = CommandHelpers.CreateOption<string?>(
            Constants.Arguments.FormatArgument.Name,
            Constants.Arguments.FormatArgument.Description);
        var mode = CommandHelpers.CreateOption<string?>(
            Constants.Arguments.ModeArgument.Name,
            Constants.Arguments.ModeArgument.Description);
        var output = CommandHelpers.CreateOption<string?>(
            Constants.Arguments.OutputArgument.Name,
            Constants.Arguments.OutputArgument.Description);
        command.Add(format);
        command.Add(mode);
        command.Add(output);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            var outputWriter = parseResult.InvocationConfiguration.Output;
            var errorWriter = parseResult.InvocationConfiguration.Error;

            var exportFormat = ExportFormat.Csv;
            var formatValue = parseResult.GetValue(format);
            if (formatValue is not null &&
                !Enum.TryParse<ExportFormat>(formatValue, ignoreCase: true, out exportFormat))
            {
                errorWriter.WriteLine($"[USAGE] {string.Format(
                    CultureInfo.InvariantCulture,
                    Constants.Commands.Export.Results.Errors.InvalidFormat,
                    formatValue)}");
                return ExitCodes.Usage;
            }

            var exportMode = ExportMode.Single;
            var modeValue = parseResult.GetValue(mode);
            if (modeValue is not null &&
                !Enum.TryParse<ExportMode>(modeValue, ignoreCase: true, out exportMode))
            {
                errorWriter.WriteLine($"[USAGE] {string.Format(
                    CultureInfo.InvariantCulture,
                    Constants.Commands.Export.Results.Errors.InvalidMode,
                    modeValue)}");
                return ExitCodes.Usage;
            }

            var handler = provider.GetRequiredService<ExportExpenses.Handler>();
            var result = await handler.HandleAsync(
                new ExportExpenses.Request(
                    parseResult.GetValue(description),
                    parseResult.GetValue(month),
                    parseResult.GetValue(year),
                    parseResult.GetValue(day),
                    parseResult.GetValue(category),
                    parseResult.GetValue(categoryId),
                    parseResult.GetValue(budgetId),
                    exportFormat,
                    exportMode,
                    parseResult.GetValue(output)),
                cancellationToken);
            if (result.IsError)
            {
                return CommandHelpers.PrintErrors(result, errorWriter);
            }

            foreach (var file in result.Value.Files)
            {
                outputWriter.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    Constants.Commands.Export.Results.Exported,
                    file.Count,
                    file.Path));
            }

            return ExitCodes.Success;
        });
        return command;
    }
    #endregion
}