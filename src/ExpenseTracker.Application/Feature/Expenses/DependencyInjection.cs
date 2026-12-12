using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Application.Feature.Expenses;

#region DependencyInjection
public static class ExpensesDependencyInjection
{
    #region Registration
    public static IServiceCollection AddExpenseFeatures(
        this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddTransient<AddExpense.Handler>();
        services.AddTransient<UpdateExpense.Handler>();
        services.AddTransient<DeleteExpense.Handler>();
        services.AddTransient<ListExpenses.Handler>();
        services.AddTransient<SummarizeExpenses.Handler>();

        return services;
    }
    #endregion
}
#endregion