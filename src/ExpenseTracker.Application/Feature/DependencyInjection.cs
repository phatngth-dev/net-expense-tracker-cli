using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using ExpenseTracker.Application.Feature.Budgets;
using ExpenseTracker.Application.Feature.Expenses;

namespace ExpenseTracker.Application.Feature;

#region DependencyInjection
public static class FeaturesDependencyInjection
{
    public static IServiceCollection AddFeatures(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddExpenseFeatures();
        services.AddBudgetFeatures();

        return services;
    }
}
#endregion
