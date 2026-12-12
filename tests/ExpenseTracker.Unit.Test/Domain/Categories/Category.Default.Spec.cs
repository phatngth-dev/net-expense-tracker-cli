using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Categories;

namespace ExpenseTracker.Unit.Test.Domain.Categories;

public sealed class CategoryDefaultSpec
{
    #region Values
    [Fact]
    public void Default_ShouldHaveExpectedValues()
    {
        CategoryDefault.Name.Default.Should().Be("Uncategorized");
        CategoryDefault.Name.Default.Length
            .Should().BeGreaterThanOrEqualTo(CategoryConstraint.Name.Length.Min)
            .And.BeLessThanOrEqualTo(CategoryConstraint.Name.Length.Max);
    }
    #endregion

    #region Validation
    [Fact]
    public void DefaultName_ShouldPassValidation()
    {
        var result = CategoryValidation.ValidateName(CategoryDefault.Name.Default);

        result.IsError.Should().BeFalse();
    }
    #endregion

    #region Creation
    [Fact]
    public void CategoryCreatedFromDefaults_ShouldHaveDefaultValues()
    {
        var id = 66666666;

        var category = new Category
        {
            Id = id,
            Name = CategoryDefault.Name.Default
        };

        category.Name.Should().Be(CategoryDefault.Name.Default);
    }

    [Fact]
    public void CategoryCreatedFromDefaults_ShouldPassValidation()
    {
        var category = new Category
        {
            Id = 66666666,
            Name = CategoryDefault.Name.Default
        };

        CategoryValidation.ValidateId(category.Id).IsError.Should().BeFalse();
        CategoryValidation.ValidateName(category.Name).IsError.Should().BeFalse();
    }
    #endregion
}