using AwesomeAssertions;

using ExpenseTracker.Application.Feature;
using ExpenseTracker.Application.Feature.Budgets;
using ExpenseTracker.Application.Infrastructure;
using ExpenseTracker.Application.Infrastructure.Storages;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Integration.Test.Feature.Budgets;

[Collection("StorageEnvironment")]
public sealed class BudgetWorkflowSpec : IDisposable
{
    private readonly string _dataDirectory =
        Path.Combine(Path.GetTempPath(), $"expense-tracker-integration-{42:N}");
    private readonly string? _originalDataDirectory = Environment.GetEnvironmentVariable(
        ExpenseTrackerStorageDefault.EnvironmentVariable.Default);

    public BudgetWorkflowSpec()
    {
        Environment.SetEnvironmentVariable(
            ExpenseTrackerStorageDefault.EnvironmentVariable.Default,
            _dataDirectory);
    }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable(
            ExpenseTrackerStorageDefault.EnvironmentVariable.Default,
            _originalDataDirectory);
        try
        {
            if (Directory.Exists(_dataDirectory))
            {
                Directory.Delete(_dataDirectory, recursive: true);
            }
        }
        catch (IOException)
        {
            // Best-effort cleanup of the temporary data directory.
        }
    }

    private static ServiceProvider CreateProvider()
    {
        var configuration = new ConfigurationBuilder().Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddInfrastructure(configuration);
        services.AddFeatures(configuration);
        return services.BuildServiceProvider();
    }

    #region Tests
    [Fact]
    public async Task SetListUpdateSummarizeRemove_ShouldWorkAgainstRealStorage()
    {
        await using var provider = CreateProvider();
        var setHandler = provider.GetRequiredService<SetBudget.Handler>();
        var listHandler = provider.GetRequiredService<ListBudgets.Handler>();
        var updateHandler = provider.GetRequiredService<UpdateBudget.Handler>();
        var summarizeHandler = provider.GetRequiredService<SummarizeBudgets.Handler>();
        var removeHandler = provider.GetRequiredService<RemoveBudget.Handler>();

        var set = await setHandler.HandleAsync(
            new SetBudget.Request { Year = 2024, Month = 6, Amount = 500m });
        set.IsError.Should().BeFalse();

        var listed = await listHandler.HandleAsync(new ListBudgets.Request());
        listed.IsError.Should().BeFalse();
        listed.Value.Should().ContainSingle()
            .Which.Amount.Should().Be(500m);

        var updated = await updateHandler.HandleAsync(
            new UpdateBudget.Request { Year = 2024, Month = 6, Amount = 750m });
        updated.IsError.Should().BeFalse();
        updated.Value.Amount.Should().Be(750m);

        var summary = await summarizeHandler.HandleAsync(new SummarizeBudgets.Request(Year: 2024));
        summary.IsError.Should().BeFalse();
        summary.Value.Total.Should().Be(750m);
        summary.Value.Count.Should().Be(1);
        summary.Value.Average.Should().Be(750m);

        var removed = await removeHandler.HandleAsync(
            new RemoveBudget.Request { Year = 2024, Month = 6 });
        removed.IsError.Should().BeFalse();

        var afterRemove = await listHandler.HandleAsync(new ListBudgets.Request());
        afterRemove.Value.Should().BeEmpty();
    }
    #endregion
}