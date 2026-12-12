using AwesomeAssertions;

namespace ExpenseTracker.Cli.Test.Modules.Categories;

public sealed class CategoryWorkflowSpec : CliWorkflowTestBase
{
    private static string ExtractId(string output) =>
        output.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .First(token => int.TryParse(token.Trim(':'), out _))
            .Trim(':');

    #region Tests
    [Fact]
    public async Task AddListUpdate_ShouldCascadeRenameToExpenses()
    {
        var (addExit, addOutput, _) = await RunCliAsync("category", "add", "--name", "Food");
        addExit.Should().Be(0);
        var categoryId = ExtractId(addOutput);

        var (listExit, listOutput, _) = await RunCliAsync("category", "list");
        listExit.Should().Be(0);
        listOutput.Should().Contain(categoryId).And.Contain("Food");

        var (expenseExit, expenseOutput, _) = await RunCliAsync(
            "expense", "add", "--description", "Lunch", "--amount", "12.30",
            "--category", "Food", "--date", "2024-06-15");
        expenseExit.Should().Be(0);
        var expenseId = ExtractId(expenseOutput);

        var (updateExit, _, _) = await RunCliAsync(
            "category", "update", "--id", categoryId, "--name", "Travel");
        updateExit.Should().Be(0);

        var (_, expenseListOutput, _) = await RunCliAsync("expense", "list");
        expenseListOutput.Should().Contain(expenseId).And.Contain("Travel");
    }

    [Fact]
    public async Task DeleteInUseCategory_ShouldFailUntilExpenseIsDeleted()
    {
        var (_, addOutput, _) = await RunCliAsync("category", "add", "--name", "Food");
        var categoryId = ExtractId(addOutput);
        var (_, expenseOutput, _) = await RunCliAsync(
            "expense", "add", "--description", "Lunch", "--amount", "12.30",
            "--category", "Food", "--date", "2024-06-15");
        var expenseId = ExtractId(expenseOutput);

        var (blockedExit, _, blockedError) = await RunCliAsync(
            "category", "delete", "--id", categoryId);
        blockedExit.Should().Be(1);
        blockedError.Should().Contain("Category.Repository.InUse");

        var (deleteExpenseExit, _, _) = await RunCliAsync("expense", "delete", "--id", expenseId);
        deleteExpenseExit.Should().Be(0);

        var (deleteExit, deleteOutput, _) = await RunCliAsync(
            "category", "delete", "--id", categoryId);
        deleteExit.Should().Be(0);
        deleteOutput.Should().Contain("Deleted category " + categoryId);
    }

    [Fact]
    public async Task Summarize_ShouldReportUsagePerCategory()
    {
        var (categoryExit, _, _) = await RunCliAsync("category", "add", "--name", "Food");
        categoryExit.Should().Be(0);
        var (travelExit, _, _) = await RunCliAsync("category", "add", "--name", "Travel");
        travelExit.Should().Be(0);
        var (expenseExit, _, _) = await RunCliAsync(
            "expense", "add", "--description", "Lunch", "--amount", "12.30",
            "--category", "Food", "--date", "2024-06-15");
        expenseExit.Should().Be(0);

        var (exit, output, _) = await RunCliAsync("category", "summarize");

        exit.Should().Be(0);
        output.Should().Contain("Total: 12.30 Count: 1");
        output.Should().Contain("Food: 12.30 (1)");
        output.Should().Contain("Travel: 0.00 (0)");
    }

    [Fact]
    public async Task ListEmpty_ShouldReportNoCategoriesFound()
    {
        var (exit, output, _) = await RunCliAsync("category", "list");

        exit.Should().Be(0);
        output.Should().Contain("No categories found.");
    }
    #endregion
}