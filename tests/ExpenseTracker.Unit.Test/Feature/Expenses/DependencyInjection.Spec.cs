using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Expenses;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Expenses;

public sealed class ExpensesDependencyInjectionSpec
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
    public void AddExpenseFeatures_ShouldRegisterExpenseHandlers()
    {
        var services = CreateServices();

        services.AddExpenseFeatures();

        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<AddExpense.Handler>().Should().NotBeNull();
        provider.GetRequiredService<UpdateExpense.Handler>().Should().NotBeNull();
        provider.GetRequiredService<DeleteExpense.Handler>().Should().NotBeNull();
        provider.GetRequiredService<ListExpenses.Handler>().Should().NotBeNull();
        provider.GetRequiredService<SummarizeExpenses.Handler>().Should().NotBeNull();
    }

    [Fact]
    public void AddExpenseFeatures_NullServices_ShouldThrowArgumentNullException()
    {
        var act = () => ExpensesDependencyInjection.AddExpenseFeatures(null!);

        act.Should().Throw<ArgumentNullException>();
    }
    #endregion
}