using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Feature.Categories;

namespace ExpenseTracker.Unit.Test.Feature.Categories;

public sealed class CategoryModelsSpec
{
    #region Tests
    [Fact]
    public void CategoryModel_FromDomain_ShouldMapAllFields()
    {
        var id = 44444444;
        var createdAt = new DateTime(2024, 6, 1, 9, 0, 0);
        var updatedAt = new DateTime(2024, 6, 2, 10, 0, 0);
        var category = new Category
        {
            Id = id,
            Name = "Food",
            CreatedAt = createdAt,
            UpdatedAt = updatedAt
        };

        var model = CategoryModel.FromDomain(category);

        model.Id.Should().Be(id);
        model.Name.Should().Be("Food");
        model.CreatedAt.Should().Be(createdAt);
        model.UpdatedAt.Should().Be(updatedAt);
    }
    #endregion
}