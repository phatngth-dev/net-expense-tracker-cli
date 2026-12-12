using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Categories;

namespace ExpenseTracker.Unit.Test.Domain.Categories;

public sealed class CategoryMethodSpec
{
    private static readonly int CategoryId = 99999999;

    #region Tests
    [Fact]
    public void Add_ShouldReturnCategory()
    {
        var result = CategoryMethod.Add(CategoryId, "Food");

        result.IsError.Should().BeFalse();
        result.Value.Id.Should().Be(CategoryId);
        result.Value.Name.Should().Be("Food");
        result.Value.CreatedAt.Should().Be(result.Value.UpdatedAt);
        result.Value.CreatedAt.Should().NotBe(default(DateTime));
    }

    [Fact]
    public void Update_ShouldReturnCategory()
    {
        var result = CategoryMethod.Update(CategoryId, "Travel");

        result.IsError.Should().BeFalse();
        result.Value.Id.Should().Be(CategoryId);
        result.Value.Name.Should().Be("Travel");
        result.Value.CreatedAt.Should().Be(result.Value.UpdatedAt);
        result.Value.CreatedAt.Should().NotBe(default(DateTime));
    }

    [Fact]
    public void Delete_ShouldSucceed()
    {
        var result = CategoryMethod.Delete(CategoryId);

        result.IsError.Should().BeFalse();
    }
    #endregion
}