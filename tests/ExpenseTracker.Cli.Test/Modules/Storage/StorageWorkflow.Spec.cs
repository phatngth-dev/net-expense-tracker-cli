using AwesomeAssertions;

namespace ExpenseTracker.Cli.Test.Modules.Storage;

public sealed class StorageWorkflowSpec : CliWorkflowTestBase
{
    #region Tests
    [Fact]
    public async Task StoragePath_ShouldPrintResolvedDataFilePaths()
    {
        var (exit, output, _) = await RunCliAsync("storage", "path");

        exit.Should().Be(0);
        output.Should().Contain(Path.Combine(DataDirectory, "expenses.json"));
        output.Should().Contain(Path.Combine(DataDirectory, "budgets.json"));
        output.Should().Contain(Path.Combine(DataDirectory, "categories.json"));
    }

    [Fact]
    public async Task StorageInitAndInfo_ShouldCreateFilesAndReportThem()
    {
        var (initExit, initOutput, _) = await RunCliAsync("storage", "init");
        initExit.Should().Be(0);
        initOutput.Should().Contain("Storage initialized at " + DataDirectory);
        File.Exists(Path.Combine(DataDirectory, "expenses.json")).Should().BeTrue();
        File.Exists(Path.Combine(DataDirectory, "budgets.json")).Should().BeTrue();
        File.Exists(Path.Combine(DataDirectory, "categories.json")).Should().BeTrue();

        var (infoExit, infoOutput, _) = await RunCliAsync("storage", "info");
        infoExit.Should().Be(0);
        infoOutput.Should().Contain("Exists: yes");
    }
    #endregion
}