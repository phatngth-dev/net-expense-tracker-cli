using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Categories;

namespace ExpenseTracker.Unit.Test.Domain.Categories;

public sealed class CategorySpec
{
    private static readonly int Id = 11111111;
    private static readonly DateTime CreatedAt = new(2024, 6, 1, 9, 0, 0);
    private static readonly DateTime UpdatedAt = new(2024, 6, 2, 10, 0, 0);

    #region Tests
    [Fact]
    public void Category_Properties_ShouldHoldAssignedValues()
    {
        var category = new Category
        {
            Id = Id,
            Name = "Food",
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt
        };

        category.Id.Should().Be(Id);
        category.Name.Should().Be("Food");
        category.CreatedAt.Should().Be(CreatedAt);
        category.UpdatedAt.Should().Be(UpdatedAt);
    }

    [Fact]
    public void Category_DefaultInstance_ShouldHaveDefaultValues()
    {
        var category = new Category();

        category.Id.Should().Be(0);
        category.Name.Should().Be(string.Empty);
        category.CreatedAt.Should().Be(default(DateTime));
        category.UpdatedAt.Should().Be(default(DateTime));
    }

    [Fact]
    public void Category_Properties_ShouldBeSettable()
    {
        var category = new Category { Id = Id, Name = "Food", CreatedAt = CreatedAt, UpdatedAt = UpdatedAt };
        var newId = 22222222;
        var newUpdatedAt = new DateTime(2025, 1, 2, 10, 0, 0);

        category.Id = newId;
        category.Name = "Travel";
        category.UpdatedAt = newUpdatedAt;

        category.Id.Should().Be(newId);
        category.Name.Should().Be("Travel");
        category.CreatedAt.Should().Be(CreatedAt);
        category.UpdatedAt.Should().Be(newUpdatedAt);
    }
    #endregion
}