using AwesomeAssertions;

namespace ExpenseTracker.Cli.Test.Modules.Expenses;

public sealed class ExpenseWorkflowSpec : CliWorkflowTestBase
{
    private static string ExtractId(string output) =>
        output.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .First(token => int.TryParse(token.Trim(':'), out _))
            .Trim(':');

    #region Tests
    [Fact]
    public async Task AddListUpdateDelete_ShouldWorkThroughCli()
    {
        var today = DateOnly.FromDateTime(DateTime.Today).ToString("yyyy-MM-dd");
        var (categoryExit, _, _) = await RunCliAsync("category", "add", "--name", "Food");
        categoryExit.Should().Be(0);

        var (addExit, addOutput, _) = await RunCliAsync(
            "expense", "add", "--description", "Lunch", "--amount", "12.30",
            "--category", "Food", "--date", today);
        addExit.Should().Be(0);
        addOutput.Should().Contain("Added expense");
        var expenseId = ExtractId(addOutput);

        var (listExit, listOutput, _) = await RunCliAsync("expense", "list");
        listExit.Should().Be(0);
        listOutput.Should().Contain(expenseId).And.Contain("Lunch").And.Contain("12.30");

        var (updateExit, _, _) = await RunCliAsync(
            "expense", "update", "--id", expenseId, "--description", "Dinner", "--amount", "20");
        updateExit.Should().Be(0);

        var (listAfterUpdateExit, listAfterUpdateOutput, _) = await RunCliAsync("expense", "list");
        listAfterUpdateExit.Should().Be(0);
        listAfterUpdateOutput.Should().Contain("Dinner").And.Contain("20.00");

        var (deleteExit, _, _) = await RunCliAsync("expense", "delete", "--id", expenseId);
        deleteExit.Should().Be(0);

        var (finalListExit, finalListOutput, _) = await RunCliAsync("expense", "list");
        finalListExit.Should().Be(0);
        finalListOutput.Should().NotContain(expenseId);
    }

    [Fact]
    public async Task SummaryCurrentMonth_ShouldWarnWhenBudgetExceeded()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var (categoryExit, _, _) = await RunCliAsync("category", "add", "--name", "Food");
        categoryExit.Should().Be(0);
        var (budgetExit, _, _) = await RunCliAsync(
            "budget", "set", "--year", today.Year.ToString(), "--month", today.Month.ToString(),
            "--amount", "5");
        budgetExit.Should().Be(0);
        var (addExit, _, _) = await RunCliAsync(
            "expense", "add", "--description", "Lunch", "--amount", "12.30",
            "--category", "Food", "--date", today.ToString("yyyy-MM-dd"));
        addExit.Should().Be(0);

        var (exit, output, error) = await RunCliAsync(
            "expense", "summary", "--month", today.Month.ToString());

        exit.Should().Be(0);
        output.Should().Contain("Total: 12.30").And.Contain("Year: " + today.Year);
        error.Should().Contain("Warning: budget exceeded by 7.30");
    }

    [Fact]
    public async Task Export_ShouldWriteCsvFile()
    {
        var outputPath = Path.Combine(DataDirectory, "export.csv");
        var (addExit, _, _) = await RunCliAsync(
            "expense", "add", "--description", "Lunch", "--amount", "12.30",
            "--date", "2024-06-15");
        addExit.Should().Be(0);

        var (exit, output, _) = await RunCliAsync(
            "expense", "export", "--output", outputPath);

        exit.Should().Be(0);
        output.Should().Contain("Exported 1 expense(s)");
        File.Exists(outputPath).Should().BeTrue();
        (await File.ReadAllTextAsync(outputPath))
            .Should().Contain("Id,Description,Amount,Date,Category,CreatedAt,UpdatedAt")
            .And.Contain("Lunch,12.30");
    }

    [Fact]
    public async Task AddAndListAtRoot_ShouldWorkWithoutExpensePrefix()
    {
        var (addExit, addOutput, _) = await RunCliAsync(
            "add", "--description", "RootDebit", "--amount", "3", "--date", "2024-06-15");
        addExit.Should().Be(0);
        addOutput.Should().Contain("Added expense");

        var (listExit, listOutput, _) = await RunCliAsync("list");
        listExit.Should().Be(0);
        listOutput.Should().Contain("RootDebit");
    }

    [Fact]
    public async Task ExportJsonMultiple_ShouldWriteOneFilePerCategory()
    {
        var (categoryExit, _, _) = await RunCliAsync("category", "add", "--name", "Food");
        categoryExit.Should().Be(0);
        var (addExit, _, _) = await RunCliAsync(
            "expense", "add", "--description", "Lunch", "--amount", "12.30",
            "--category", "Food", "--date", "2024-06-15");
        addExit.Should().Be(0);
        var (addDefaultExit, _, _) = await RunCliAsync(
            "expense", "add", "--description", "Taxi", "--amount", "20",
            "--date", "2024-06-15");
        addDefaultExit.Should().Be(0);

        var outputDirectory = Path.Combine(DataDirectory, "exports");
        var (exit, output, _) = await RunCliAsync(
            "export", "--format", "json", "--mode", "multiple", "--output", outputDirectory);

        exit.Should().Be(0);
        output.Should().Contain("Exported 1 expense(s) to ");
        File.Exists(Path.Combine(outputDirectory, "Food.json")).Should().BeTrue();
        File.Exists(Path.Combine(outputDirectory, "Uncategorized.json")).Should().BeTrue();
        (await File.ReadAllTextAsync(Path.Combine(outputDirectory, "Food.json")))
            .Should().Contain("Lunch");
    }

    [Fact]
    public async Task AddExpenseByCategoryId_ShouldResolveCategoryName()
    {
        var (categoryExit, categoryOutput, _) = await RunCliAsync("category", "add", "--name", "Food");
        categoryExit.Should().Be(0);
        var categoryId = ExtractId(categoryOutput);

        var (addExit, addOutput, _) = await RunCliAsync(
            "add", "--description", "Lunch", "--amount", "12.30",
            "--category-id", categoryId, "--date", "2024-06-15");
        addExit.Should().Be(0);
        addOutput.Should().Contain("[Food]");

        var (unknownExit, _, unknownError) = await RunCliAsync(
            "add", "--description", "Lunch", "--amount", "12.30",
            "--category-id", "999", "--date", "2024-06-15");
        unknownExit.Should().Be(1);
        unknownError.Should().Contain("Category.Repository.NotFound");
    }

    [Fact]
    public async Task ExportInvalidFormatAndMode_ShouldReturnUsageExitCode()
    {
        var (formatExit, _, formatError) = await RunCliAsync("export", "--format", "yaml");
        formatExit.Should().Be(2);
        formatError.Should().Contain("[USAGE] Invalid --format 'yaml'");

        var (modeExit, _, modeError) = await RunCliAsync("export", "--mode", "many");
        modeExit.Should().Be(2);
        modeError.Should().Contain("[USAGE] Invalid --mode 'many'");
    }
    #endregion
}