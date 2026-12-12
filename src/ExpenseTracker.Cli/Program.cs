using ExpenseTracker.Cli.Modules.Root;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli;

public static class Program
{
    #region Main
    public static async Task<int> Main(string[] args) =>
        await RunAsync(args, Console.Out, Console.Error);

    #endregion
    #region RunAsync
    public static async Task<int> RunAsync(
        string[] args,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);

        var configuration = new ConfigurationBuilder().Build();
        var services = new ServiceCollection();
        services.AddCliLogging(error);
        services.AddCli(configuration);
        await using var provider = services.BuildServiceProvider();

        return await provider.UseCli(args, output, error, cancellationToken);
    }
    #endregion
}