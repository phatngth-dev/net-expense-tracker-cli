using ExpenseTracker.Application.Domain.Categories;

namespace ExpenseTracker.Application.Feature.Categories;

#region CategoryModel
public sealed record CategoryModel(
    int Id,
    string Name,
    DateTime CreatedAt,
    DateTime UpdatedAt)
{
    public static CategoryModel FromDomain(Category category) => new(
        category.Id,
        category.Name,
        category.CreatedAt,
        category.UpdatedAt);
}
#endregion

#region CategoryUsageSummary
public sealed record CategoryUsageSummary(string Category, int Count, decimal Total);
#endregion

#region CategorySummaries
public sealed record CategorySummaries(
    decimal Total,
    int Count,
    IReadOnlyList<CategoryUsageSummary> ByCategory,
    int? Month,
    int? Year);
#endregion