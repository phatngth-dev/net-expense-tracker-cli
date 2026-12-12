using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Budgets;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Budgets;

public sealed class BudgetsDependencyInjectionSpec
{
    private static IServiceCollection CreateServices()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IExpenseRepository>(new Mock<IExpenseRepository>().Object);
        services.AddSingleton<IBudgetRepository>(new Mock<IBudgetRepository>().Object);
        return services;
    }

    #region Tests
    [Fact]
    public void AddBudgetFeatures_ShouldRegisterBudgetHandlers()
    {
        var services = CreateServices();

        services.AddBudgetFeatures();

        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<ListBudgets.Handler>().Should().NotBeNull();
        provider.GetRequiredService<SetBudget.Handler>().Should().NotBeNull();
        provider.GetRequiredService<UpdateBudget.Handler>().Should().NotBeNull();
        provider.GetRequiredService<RemoveBudget.Handler>().Should().NotBeNull();
        provider.GetRequiredService<SummarizeBudgets.Handler>().Should().NotBeNull();
    }

    [Fact]
    public void AddBudgetFeatures_NullServices_ShouldThrowArgumentNullException()
    {
        var act = () => BudgetsDependencyInjection.AddBudgetFeatures(null!);

        act.Should().Throw<ArgumentNullException>();
    }
    #endregion
}
