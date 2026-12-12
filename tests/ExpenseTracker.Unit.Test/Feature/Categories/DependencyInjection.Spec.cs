using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Categories;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Categories;

public sealed class CategoriesDependencyInjectionSpec
{
    private static IServiceCollection CreateServices()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IExpenseRepository>(new Mock<IExpenseRepository>().Object);
        services.AddSingleton<IBudgetRepository>(new Mock<IBudgetRepository>().Object);
        services.AddSingleton<ICategoryRepository>(new Mock<ICategoryRepository>().Object);
        return services;
    }

    #region Tests
    [Fact]
    public void AddCategoryFeatures_ShouldRegisterCategoryHandlers()
    {
        var services = CreateServices();

        services.AddCategoryFeatures();

        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<AddCategory.Handler>().Should().NotBeNull();
        provider.GetRequiredService<ListCategories.Handler>().Should().NotBeNull();
        provider.GetRequiredService<UpdateCategory.Handler>().Should().NotBeNull();
        provider.GetRequiredService<DeleteCategory.Handler>().Should().NotBeNull();
        provider.GetRequiredService<SummarizeCategories.Handler>().Should().NotBeNull();
    }

    [Fact]
    public void AddCategoryFeatures_NullServices_ShouldThrowArgumentNullException()
    {
        var act = () => CategoriesDependencyInjection.AddCategoryFeatures(null!);

        act.Should().Throw<ArgumentNullException>();
    }
    #endregion
}