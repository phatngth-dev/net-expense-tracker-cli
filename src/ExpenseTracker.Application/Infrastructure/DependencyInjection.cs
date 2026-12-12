using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Infrastructure.Repositories;
using ExpenseTracker.Application.Infrastructure.Storages;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Application.Infrastructure;

#region DependencyInjection
public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var storageMode = StorageModeResolver.Resolve(configuration);
        services.AddSingleton<IConfiguration>(configuration);
        services.AddSingleton<IExpenseTrackerStorage, ExpenseTrackerStorageService>();
        services.AddSingleton<IExpenseRepository>(provider =>
            new JsonExpenseRepository(
                provider.GetRequiredService<IExpenseTrackerStorage>(),
                storageMode));
        services.AddSingleton<IBudgetRepository>(provider =>
            new JsonBudgetRepository(
                provider.GetRequiredService<IExpenseTrackerStorage>(),
                storageMode));
        services.AddSingleton<ICategoryRepository>(provider =>
            new JsonCategoryRepository(
                provider.GetRequiredService<IExpenseTrackerStorage>(),
                storageMode));

        return services;
    }
}
#endregion