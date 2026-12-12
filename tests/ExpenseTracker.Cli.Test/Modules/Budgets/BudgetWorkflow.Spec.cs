using AwesomeAssertions;

namespace ExpenseTracker.Cli.Test.Modules.Budgets;

public sealed class BudgetWorkflowSpec : CliWorkflowTestBase
{
    #region Tests
    [Fact]
    public async Task SetListUpdateSummarizeRemove_ShouldWorkThroughCli()
    {
        var (setExit, setOutput, _) = await RunCliAsync(
            "budget", "set", "--year", "2024", "--month", "6", "--amount", "500");
        setExit.Should().Be(0);
        setOutput.Should().Contain("Set budget 2024-06: 500.00");

        var (listExit, listOutput, _) = await RunCliAsync("budget", "list");
        listExit.Should().Be(0);
        listOutput.Should().Contain("2024-06: 500.00");

        var (updateExit, updateOutput, _) = await RunCliAsync(
            "budget", "update", "--year", "2024", "--month", "6", "--amount", "750");
        updateExit.Should().Be(0);
        updateOutput.Should().Contain("Updated budget 2024-06: 750.00");

        var (summaryExit, summaryOutput, _) = await RunCliAsync(
            "budget", "summarize", "--year", "2024");
        summaryExit.Should().Be(0);
        summaryOutput.Should().Contain("Total: 750.00").And.Contain("2024-06: 750.00");

        var (removeExit, removeOutput, _) = await RunCliAsync(
            "budget", "remove", "--year", "2024", "--month", "6");
        removeExit.Should().Be(0);
        removeOutput.Should().Contain("Removed budget 2024-06.");

        var (finalListExit, finalListOutput, _) = await RunCliAsync("budget", "list");
        finalListExit.Should().Be(0);
        finalListOutput.Should().NotContain("2024-06");
    }

    [Fact]
    public async Task SetInvalidMonth_ShouldFailWithValidationError()
    {
        var (exit, _, error) = await RunCliAsync(
            "budget", "set", "--year", "2024", "--month", "13", "--amount", "500");

        exit.Should().Be(1);
        error.Should().Contain("Calendar.Month.Invalid");
    }

    [Fact]
    public async Task SetWithoutYear_ShouldDefaultToCurrentYear()
    {
        var (exit, output, _) = await RunCliAsync(
            "budget", "set", "--month", "6", "--amount", "10");

        exit.Should().Be(0);
        output.Should().Contain($"Set budget {DateTime.Today.Year}-06: 10.00");
    }

    [Fact]
    public async Task ListInvalidYear_ShouldFailWithValidationError()
    {
        var (exit, _, error) = await RunCliAsync("budget", "list", "--year", "0");

        exit.Should().Be(1);
        error.Should().Contain("Calendar.Year.Invalid");
    }
    #endregion
}