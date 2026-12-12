using AwesomeAssertions;

using ExpenseTracker.Application.Feature.Categories;
using ExpenseTracker.Cli.Modules.Categories;

namespace ExpenseTracker.Cli.Test.Modules.Categories;

public sealed class CategoryCommandsFormatterSpec
{
    #region Tests
    [Fact]
    public void FormatCategory_ShouldFormatCategoryLine()
    {
        var category = new CategoryModel(
            22222222,
            "Food",
            new DateTime(2024, 6, 1),
            new DateTime(2024, 6, 1));

        CategoryCommands.FormatCategory(category)
            .Should().Be("22222222 | Food");
    }
    #endregion
}