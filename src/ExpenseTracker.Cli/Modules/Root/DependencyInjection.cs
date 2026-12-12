using ExpenseTracker.Application.Feature;
using ExpenseTracker.Application.Infrastructure;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Cli.Modules.Root;

public static class CliDependencyInjection
{
    #region Registration
    public static IServiceCollection AddCli(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddInfrastructure(configuration);
        services.AddFeatures(configuration);

        return services;
    }

    public static IServiceCollection AddCliLogging(
        this IServiceCollection services,
        TextWriter error)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(error);

        services.AddLogging(logging => logging
            .AddProvider(new TextWriterLoggerProvider(error))
            .SetMinimumLevel(LogLevel.Warning));

        return services;
    }
    #endregion
}