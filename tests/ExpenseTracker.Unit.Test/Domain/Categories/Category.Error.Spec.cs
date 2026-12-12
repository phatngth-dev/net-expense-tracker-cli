using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Categories;

namespace ExpenseTracker.Unit.Test.Domain.Categories;

public sealed class CategoryErrorSpec
{
    private static readonly int RepositoryCategoryId = 77777777;

    #region Cases
    public static TheoryData<Error, string> ValidationErrorCases => new()
    {
        { CategoryError.Id.Invalid, "Category.Id.Invalid" },
        { CategoryError.Name.EmptyError, "Category.Name.Empty" },
        { CategoryError.Name.LengthError, "Category.Name.Length" },
        { CategoryError.Update.NoFieldsError, "Category.Update.NoFields" },
        { CategoryError.Name.NotFound("Food"), "Category.Name.NotFound" }
    };

    public static TheoryData<Error, string> ValidationErrorDescriptionCases => new()
    {
        { CategoryError.Id.Invalid, "Category ID is invalid." },
        { CategoryError.Name.EmptyError, "Category name cannot be empty." },
        { CategoryError.Name.LengthError, "Category name must be between 1 and 50 characters." },
        { CategoryError.Update.NoFieldsError, "At least one field must be provided." },
        { CategoryError.Name.NotFound("Food"), "Category 'Food' was not found." }
    };

    public static TheoryData<Error, ErrorType, string, string> RepositoryErrorCases => new()
    {
        { CategoryError.Repository.NotFound(RepositoryCategoryId), ErrorType.NotFound, "Category.Repository.NotFound", $"Category with ID {RepositoryCategoryId} was not found." },
        { CategoryError.Repository.AlreadyExists(RepositoryCategoryId), ErrorType.Conflict, "Category.Repository.AlreadyExists", $"Category with ID {RepositoryCategoryId} already exists." },
        { CategoryError.Repository.NotFound(0), ErrorType.NotFound, "Category.Repository.NotFound", $"Category with ID {0} was not found." },
        { CategoryError.Repository.AlreadyExists(0), ErrorType.Conflict, "Category.Repository.AlreadyExists", $"Category with ID {0} already exists." },
        { CategoryError.Repository.InUse("Food"), ErrorType.Conflict, "Category.Repository.InUse", "Category 'Food' is in use by expenses." }
    };
    #endregion

    #region Tests
    [Theory]
    [MemberData(nameof(ValidationErrorCases))]
    public void CategoryError_ShouldHaveCorrectCode(Error error, string expectedCode)
    {
        error.Type.Should().Be(ErrorType.Validation);
        error.Code.Should().Be(expectedCode);
        error.Description.Should().NotBeNullOrWhiteSpace();
    }

    [Theory]
    [MemberData(nameof(ValidationErrorDescriptionCases))]
    public void CategoryError_ShouldHaveCorrectDescription(
        Error error,
        string expectedDescription)
    {
        error.Description.Should().Be(expectedDescription);
    }

    [Theory]
    [MemberData(nameof(RepositoryErrorCases))]
    public void RepositoryError_ShouldHaveCorrectTypeAndDescription(
        Error error,
        ErrorType expectedType,
        string expectedCode,
        string expectedDescription)
    {
        error.Type.Should().Be(expectedType);
        error.Code.Should().Be(expectedCode);
        error.Description.Should().Contain(expectedDescription);
    }
    #endregion
}