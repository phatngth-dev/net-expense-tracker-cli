using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Application.Feature.Budgets;

#region DependencyInjection
public static class BudgetsDependencyInjection
{
    #region Registration
    public static IServiceCollection AddBudgetFeatures(
        this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddTransient<ListBudgets.Handler>();
        services.AddTransient<SetBudget.Handler>();
        services.AddTransient<UpdateBudget.Handler>();
        services.AddTransient<RemoveBudget.Handler>();
        services.AddTransient<SummarizeBudgets.Handler>();

        return services;
    }
    #endregion
}
#endregion