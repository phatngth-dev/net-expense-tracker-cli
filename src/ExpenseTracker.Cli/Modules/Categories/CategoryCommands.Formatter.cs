using ExpenseTracker.Application.Feature.Categories;

namespace ExpenseTracker.Cli.Modules.Categories;

public static partial class CategoryCommands
{
    #region Formatting
    public static string FormatCategory(CategoryModel category) =>
        $"{category.Id} | {category.Name}";
    #endregion
}