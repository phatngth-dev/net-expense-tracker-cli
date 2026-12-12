using AwesomeAssertions;

using ExpenseTracker.Application.Feature.Budgets;
using ExpenseTracker.Application.Feature.Expenses;
using ExpenseTracker.Application.Feature.Exports;
using ExpenseTracker.Cli.Modules.Root;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Cli.Test.Modules;

public sealed class RootWorkflowSpec : CliWorkflowTestBase
{
    #region Tests
    [Fact]
    public async Task BareAndHelp_ShouldShowUsage()
    {
        var (bareExit, bareOutput, _) = await RunCliAsync();
        var (helpExit, helpOutput, _) = await RunCliAsync("help");

        bareExit.Should().Be(0);
        bareOutput.Should().Contain("Usage:");
        helpExit.Should().Be(0);
        helpOutput.Should().Contain("Usage:");
    }

    [Fact]
    public async Task Version_ShouldPrintVersionAndSucceed()
    {
        var (exit, output, _) = await RunCliAsync("--version");

        exit.Should().Be(0);
        output.Should().StartWith("expense-cli ");
    }

    [Fact]
    public async Task UnknownCommand_ShouldReturnUsageExitCode()
    {
        var (exit, _, error) = await RunCliAsync("bogus");

        exit.Should().Be(2);
        error.Should().Contain("[USAGE]");
    }

    [Fact]
    public async Task AddCli_ShouldRegisterHandlers()
    {
        var services = new ServiceCollection();
        services.AddCliLogging(new StringWriter());
        services.AddCli(new ConfigurationBuilder().Build());

        await using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<AddExpense.Handler>().Should().NotBeNull();
        provider.GetRequiredService<SetBudget.Handler>().Should().NotBeNull();
        provider.GetRequiredService<ExportExpenses.Handler>().Should().NotBeNull();
    }

    [Fact]
    public async Task UseCli_ShouldRunHelpThroughInjectedWriters()
    {
        var services = new ServiceCollection();
        services.AddCliLogging(new StringWriter());
        services.AddCli(new ConfigurationBuilder().Build());
        await using var provider = services.BuildServiceProvider();
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exit = await provider.UseCli(["help"], output, error);

        exit.Should().Be(0);
        output.ToString().Should().Contain("Usage:");
        error.ToString().Should().BeEmpty();
    }
    #endregion
}