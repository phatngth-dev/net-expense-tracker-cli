using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Categories;

namespace ExpenseTracker.Unit.Test.Domain.Categories;

public sealed class CategoryConstantsSpec
{
    #region Tests
    [Fact]
    public void Constraint_ShouldHaveExpectedValues()
    {
        CategoryConstraint.Name.Length.Min.Should().Be(1);
        CategoryConstraint.Name.Length.Max.Should().Be(50);
    }

    [Fact]
    public void Message_ShouldHaveExpectedTemplates()
    {
        CategoryMessage.Added.Should().Be("Category added successfully (ID : {0}).");
        CategoryMessage.Updated.Should().Be("Category updated successfully (ID : {0}).");
        CategoryMessage.Deleted.Should().Be("Category deleted successfully (ID : {0}).");
    }

    [Theory]
    [InlineData("Category added successfully (ID : 7).")]
    public void Message_Added_ShouldFormatId(string expected)
    {
        string.Format(CategoryMessage.Added, 7).Should().Be(expected);
    }

    [Fact]
    public void Message_Updated_ShouldFormatId()
    {
        string.Format(CategoryMessage.Updated, 7)
            .Should().Be("Category updated successfully (ID : 7).");
    }

    [Fact]
    public void Message_Deleted_ShouldFormatId()
    {
        string.Format(CategoryMessage.Deleted, 7)
            .Should().Be("Category deleted successfully (ID : 7).");
    }
    #endregion
}