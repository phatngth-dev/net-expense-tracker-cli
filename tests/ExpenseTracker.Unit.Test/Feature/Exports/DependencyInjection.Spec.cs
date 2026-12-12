using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Exports;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Exports;

public sealed class ExportsDependencyInjectionSpec
{
    private static IServiceCollection CreateServices()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IExpenseRepository>(new Mock<IExpenseRepository>().Object);
        services.AddSingleton<ICategoryRepository>(new Mock<ICategoryRepository>().Object);
        services.AddSingleton<IBudgetRepository>(new Mock<IBudgetRepository>().Object);
        return services;
    }

    #region Tests
    [Fact]
    public void AddExportFeatures_ShouldRegisterExportHandler()
    {
        var services = CreateServices();

        services.AddExportFeatures();

        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<ExportExpenses.Handler>().Should().NotBeNull();
    }

    [Fact]
    public void AddExportFeatures_NullServices_ShouldThrowArgumentNullException()
    {
        var act = () => ExportsDependencyInjection.AddExportFeatures(null!);

        act.Should().Throw<ArgumentNullException>();
    }
    #endregion
}