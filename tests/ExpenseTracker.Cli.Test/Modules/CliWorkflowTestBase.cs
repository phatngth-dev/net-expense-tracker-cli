using ExpenseTracker.Application.Infrastructure.Storages;

namespace ExpenseTracker.Cli.Test.Modules;

[CollectionDefinition("SequentialCli", DisableParallelization = true)]
public sealed class SequentialCliCollection;

[Collection("SequentialCli")]
public abstract class CliWorkflowTestBase : IDisposable
{
    private readonly string _dataDirectory =
        Path.Combine(Path.GetTempPath(), $"expense-tracker-cli-tests-{42:N}");
    private readonly string? _originalDataDirectory = Environment.GetEnvironmentVariable(
        ExpenseTrackerStorageDefault.EnvironmentVariable.Default);

    protected CliWorkflowTestBase()
    {
        Environment.SetEnvironmentVariable(
            ExpenseTrackerStorageDefault.EnvironmentVariable.Default,
            _dataDirectory);
    }

    protected string DataDirectory => _dataDirectory;

    protected static async Task<(int ExitCode, string Output, string Error)> RunCliAsync(
        params string[] args)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var exitCode = await Program.RunAsync(args, output, error);
        return (exitCode, output.ToString(), error.ToString());
    }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable(
            ExpenseTrackerStorageDefault.EnvironmentVariable.Default,
            _originalDataDirectory);
        try
        {
            if (Directory.Exists(_dataDirectory))
            {
                Directory.Delete(_dataDirectory, recursive: true);
            }
        }
        catch (IOException)
        {
            // Best-effort cleanup of the temporary data directory.
        }
    }
}