using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Categories;

namespace ExpenseTracker.Unit.Test.Domain.Categories;

public sealed class CategoryValidationSpec
{
    #region Cases
    public static TheoryData<int> ValidIdCases => new()
    {
        { 11111111 },
        { 44444444 }
    };

    public static TheoryData<string?> InvalidNameCases => new()
    {
        { (string?)null },
        { "" },
        { "   " },
        { new string('a', CategoryConstraint.Name.Length.Max + 1) },
        { " " + new string('a', CategoryConstraint.Name.Length.Max + 1) + " " }
    };

    public static TheoryData<string> ValidNameCases => new()
    {
        { "F" },
        { "Food" },
        { "  Food  " },
        { new string('a', CategoryConstraint.Name.Length.Max) },
        { " " + new string('a', CategoryConstraint.Name.Length.Max) + " " }
    };
    #endregion

    #region Tests
    [Fact]
    public void ValidateId_EmptyId_ShouldReturnInvalidError()
    {
        var result = CategoryValidation.ValidateId(0);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CategoryError.Id.Invalid.Code);
        result.FirstError.Type.Should().Be(ErrorType.Validation);
    }

    [Theory]
    [MemberData(nameof(ValidIdCases))]
    public void ValidateId_NonEmptyId_ShouldSucceed(int id)
    {
        var result = CategoryValidation.ValidateId(id);

        result.IsError.Should().BeFalse();
    }

    [Theory]
    [MemberData(nameof(InvalidNameCases))]
    public void ValidateName_InvalidName_ShouldFail(string? name)
    {
        var result = CategoryValidation.ValidateName(name);

        result.IsError.Should().BeTrue();
        result.Errors.Should().ContainSingle();
    }

    [Fact]
    public void ValidateName_NullOrEmpty_ShouldReturnEmptyError()
    {
        CategoryValidation.ValidateName(null).FirstError
            .Code.Should().Be(CategoryError.Name.EmptyError.Code);
        CategoryValidation.ValidateName("").FirstError
            .Code.Should().Be(CategoryError.Name.EmptyError.Code);
    }

    [Fact]
    public void ValidateName_TooLong_ShouldReturnLengthError()
    {
        var name = new string('a', CategoryConstraint.Name.Length.Max + 1);

        var result = CategoryValidation.ValidateName(name);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CategoryError.Name.LengthError.Code);
    }

    [Theory]
    [MemberData(nameof(ValidNameCases))]
    public void ValidateName_WithinLengthLimit_ShouldSucceed(string name)
    {
        var result = CategoryValidation.ValidateName(name);

        result.IsError.Should().BeFalse();
    }
    #endregion
}