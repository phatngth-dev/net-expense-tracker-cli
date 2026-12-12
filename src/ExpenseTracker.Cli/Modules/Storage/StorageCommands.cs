using System.CommandLine;
using System.Globalization;

using ExpenseTracker.Application.Infrastructure.Storages;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli.Modules.Storage;

public static partial class StorageCommands
{
    #region DataFiles
    private static string[] GetDataFileNames(IServiceProvider provider)
    {
        var mode = StorageModeResolver.Resolve(
            provider.GetRequiredService<IConfiguration>());
        var extension = StorageModeResolver.GetExtension(mode);
        return
        [
            "expenses" + extension,
            "budgets" + extension,
            "categories" + extension
        ];
    }

    #endregion
    #region Commands
    public static Command Create(IServiceProvider provider)
    {
        var command = new Command(Constants.Commands.Storage.Name, Constants.Commands.Storage.Description);
        command.SetAction(parseResult => ShowInfo(
            provider,
            parseResult.InvocationConfiguration.Output,
            parseResult.InvocationConfiguration.Error));

        var info = new Command(Constants.Commands.Info.Name, Constants.Commands.Info.Description);
        info.SetAction(parseResult => ShowInfo(
            provider,
            parseResult.InvocationConfiguration.Output,
            parseResult.InvocationConfiguration.Error));
        command.Add(info);

        var path = new Command(Constants.Commands.Path.Name, Constants.Commands.Path.Description);
        path.SetAction(parseResult => ShowPaths(
            provider,
            parseResult.InvocationConfiguration.Output,
            parseResult.InvocationConfiguration.Error));
        command.Add(path);

        var init = new Command(Constants.Commands.Init.Name, Constants.Commands.Init.Description);
        init.SetAction(parseResult => Init(
            provider,
            parseResult.InvocationConfiguration.Output,
            parseResult.InvocationConfiguration.Error));
        command.Add(init);

        return command;
    }

    #endregion
    #region Methods
    private static int ShowInfo(IServiceProvider provider, TextWriter output, TextWriter error)
    {
        var storage = provider.GetRequiredService<IExpenseTrackerStorage>();
        foreach (var fileName in GetDataFileNames(provider))
        {
            var pathResult = storage.GetDataFilePath(fileName: fileName);
            if (pathResult.IsError)
            {
                return CommandHelpers.PrintErrors(pathResult, error);
            }

            output.WriteLine(FormatStorageFileInfo(pathResult.Value));
        }

        return ExitCodes.Success;
    }

    private static int ShowPaths(IServiceProvider provider, TextWriter output, TextWriter error)
    {
        var storage = provider.GetRequiredService<IExpenseTrackerStorage>();
        foreach (var fileName in GetDataFileNames(provider))
        {
            var pathResult = storage.GetDataFilePath(fileName: fileName);
            if (pathResult.IsError)
            {
                return CommandHelpers.PrintErrors(pathResult, error);
            }

            output.WriteLine(pathResult.Value);
        }

        return ExitCodes.Success;
    }

    private static int Init(IServiceProvider provider, TextWriter output, TextWriter error)
    {
        var storage = provider.GetRequiredService<IExpenseTrackerStorage>();
        var createdAny = false;
        string? directory = null;
        foreach (var fileName in GetDataFileNames(provider))
        {
            var pathResult = storage.GetDataFilePath(fileName: fileName);
            if (pathResult.IsError)
            {
                return CommandHelpers.PrintErrors(pathResult, error);
            }

            var path = pathResult.Value;
            directory = Path.GetDirectoryName(path);
            if (!File.Exists(path))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path, Constants.Commands.Init.Results.EmptyFileContent);
                createdAny = true;
            }
        }

        output.WriteLine(string.Format(
            CultureInfo.InvariantCulture,
            createdAny ? Constants.Commands.Init.Results.SuccessCreated : Constants.Commands.Init.Results.SuccessAlreadyExists,
            directory));
        return ExitCodes.Success;
    }
    #endregion
}