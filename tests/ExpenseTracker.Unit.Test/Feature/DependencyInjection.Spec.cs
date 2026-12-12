using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature;
using ExpenseTracker.Application.Feature.Budgets;
using ExpenseTracker.Application.Feature.Categories;
using ExpenseTracker.Application.Feature.Expenses;
using ExpenseTracker.Application.Feature.Exports;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature;

public sealed class FeaturesDependencyInjectionSpec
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

    private static IConfiguration CreateConfiguration() =>
        new ConfigurationBuilder().Build();

    #region Tests
    [Fact]
    public void AddFeatures_ShouldRegisterExpenseAndBudgetHandlers()
    {
        var services = CreateServices();

        services.AddFeatures(CreateConfiguration());

        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<AddExpense.Handler>().Should().NotBeNull();
        provider.GetRequiredService<UpdateExpense.Handler>().Should().NotBeNull();
        provider.GetRequiredService<DeleteExpense.Handler>().Should().NotBeNull();
        provider.GetRequiredService<ListExpenses.Handler>().Should().NotBeNull();
        provider.GetRequiredService<SummarizeExpenses.Handler>().Should().NotBeNull();
        provider.GetRequiredService<ExportExpenses.Handler>().Should().NotBeNull();
        provider.GetRequiredService<ListBudgets.Handler>().Should().NotBeNull();
        provider.GetRequiredService<SetBudget.Handler>().Should().NotBeNull();
        provider.GetRequiredService<UpdateBudget.Handler>().Should().NotBeNull();
        provider.GetRequiredService<RemoveBudget.Handler>().Should().NotBeNull();
        provider.GetRequiredService<SummarizeBudgets.Handler>().Should().NotBeNull();
        provider.GetRequiredService<AddCategory.Handler>().Should().NotBeNull();
        provider.GetRequiredService<ListCategories.Handler>().Should().NotBeNull();
        provider.GetRequiredService<UpdateCategory.Handler>().Should().NotBeNull();
        provider.GetRequiredService<DeleteCategory.Handler>().Should().NotBeNull();
        provider.GetRequiredService<SummarizeCategories.Handler>().Should().NotBeNull();
    }

    [Fact]
    public void AddFeatures_NullArguments_ShouldThrowArgumentNullException()
    {
        var nullServicesAct = () =>
            FeaturesDependencyInjection.AddFeatures(null!, CreateConfiguration());
        var nullConfigurationAct = () => CreateServices().AddFeatures(null!);

        nullServicesAct.Should().Throw<ArgumentNullException>();
        nullConfigurationAct.Should().Throw<ArgumentNullException>();
    }
    #endregion
}