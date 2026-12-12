using ExpenseTracker.Application.Feature.Budgets;
using ExpenseTracker.Application.Feature.Categories;
using ExpenseTracker.Application.Feature.Expenses;
using ExpenseTracker.Application.Feature.Exports;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Application.Feature;

#region DependencyInjection
public static class FeaturesDependencyInjection
{
    #region Registration
    public static IServiceCollection AddFeatures(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddExpenseFeatures();
        services.AddBudgetFeatures();
        services.AddCategoryFeatures();
        services.AddExportFeatures();

        return services;
    }
    #endregion
}
#endregion