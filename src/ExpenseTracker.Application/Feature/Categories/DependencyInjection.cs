using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Application.Feature.Categories;

#region DependencyInjection
public static class CategoriesDependencyInjection
{
    #region Registration
    public static IServiceCollection AddCategoryFeatures(
        this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddTransient<AddCategory.Handler>();
        services.AddTransient<ListCategories.Handler>();
        services.AddTransient<UpdateCategory.Handler>();
        services.AddTransient<DeleteCategory.Handler>();
        services.AddTransient<SummarizeCategories.Handler>();

        return services;
    }
    #endregion
}
#endregion