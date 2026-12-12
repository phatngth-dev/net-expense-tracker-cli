using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Application.Feature.Exports;

#region DependencyInjection
public static class ExportsDependencyInjection
{
    #region Registration
    public static IServiceCollection AddExportFeatures(
        this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddTransient<ExportExpenses.Handler>();

        return services;
    }
    #endregion
}
#endregion