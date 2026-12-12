using AwesomeAssertions;

using ExpenseTracker.Cli.Modules.Categories;

namespace ExpenseTracker.Cli.Test.Modules.Categories;

public sealed class CategoryCommandsConstantSpec
{
    #region Tests
    [Fact]
    public void CategoryConstants_ShouldFormatTemplates()
    {
        string.Format(CategoryCommands.Constants.Commands.Add.Results.Success, "id-1", "Food")
            .Should().Be("Added category id-1: Food");
        CategoryCommands.Constants.Arguments.NameArgument.Name.Should().Be("--name");
        CategoryCommands.Constants.Arguments.NameArgument.Description.Should().Be("Category name");
        CategoryCommands.Constants.Commands.Add.Examples.Workflow.Should().Contain("expense-cli category add");
        CategoryCommands.Constants.Commands.Delete.Name.Should().Be("delete");
        CategoryCommands.Constants.Commands.Delete.Description.Should().Be("Delete a category");
    }
    #endregion
}