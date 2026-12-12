using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Unit.Test.Domain;

public sealed class ExpenseErrorSpec
{
    #region Cases
    public static TheoryData<Error, string> ValidationErrorCases => new()
    {
        { ExpenseError.Id.Invalid, "Expense.Id.Invalid"},
        { ExpenseError.Description.EmptyError, "Expense.Description.Empty"},
        { ExpenseError.Description.LengthError, "Expense.Description.Length"},
        { ExpenseError.Amount.EmptyError, "Expense.Amount.Empty"},
        { ExpenseError.Amount.OutOfRangeError, "Expense.Amount.Range"},
        { ExpenseError.Amount.DecimalPlacesError, "Expense.Amount.DecimalPlaces"},
        { ExpenseError.Category.LengthError, "Expense.Category.Length"},
        { ExpenseError.Date.EmptyError, "Expense.Date.Empty"},
        { ExpenseError.Date.InvalidMonth, "Expense.Date.Month.Invalid"},
        { ExpenseError.Date.InvalidYear, "Expense.Date.Year.Invalid"},
        { ExpenseError.Date.InvalidDay, "Expense.Date.Day.Invalid"},
        { ExpenseError.Update.NoFieldsError, "Expense.Update.NoFields"}
    };

    public static TheoryData<Error, string> ValidationErrorDescriptionCases => new()
    {
        { ExpenseError.Id.Invalid, "Expense ID is invalid." },
        { ExpenseError.Description.EmptyError, "Expense description cannot be empty." },
        { ExpenseError.Description.LengthError, "Expense description must be at most 100 characters." },
        { ExpenseError.Amount.EmptyError, "Expense amount cannot be empty." },
        { ExpenseError.Amount.OutOfRangeError, "Expense amount must be between 0.0 and 1000000." },
        { ExpenseError.Amount.DecimalPlacesError, "Expense amount must have at most 2 decimal places." },
        { ExpenseError.Category.LengthError, "Expense category must be between 1 and 50 characters." },
        { ExpenseError.Date.EmptyError, "Expense date cannot be empty." },
        { ExpenseError.Date.InvalidMonth, "Expense month must be between 1 and 12." },
        { ExpenseError.Date.InvalidYear, "Expense year must be between 1 and 9999." },
        { ExpenseError.Date.InvalidDay, "Expense day must be between 1 and 31." },
        { ExpenseError.Update.NoFieldsError, "At least one field must be provided." }
    };

    public static TheoryData<Error, ErrorType, string, string> RepositoryErrorCases => new()
    {
        { ExpenseError.Repository.NotFound(7), ErrorType.NotFound, "Expense.Repository.NotFound", "Expense with ID 7 was not found." },
        { ExpenseError.Repository.AlreadyExists(7), ErrorType.Conflict, "Expense.Repository.AlreadyExists", "Expense with ID 7 already exists." },
        { ExpenseError.Repository.NotFound(0), ErrorType.NotFound, "Expense.Repository.NotFound", "Expense with ID 0 was not found." },
        { ExpenseError.Repository.AlreadyExists(-1), ErrorType.Conflict, "Expense.Repository.AlreadyExists", "Expense with ID -1 already exists." }
    };
    #endregion
    #region Tests
    [Theory]
    [MemberData(nameof(ValidationErrorCases))]
    public void ExpenseError_ShouldHaveCorrectCode(
        Error error,
        string expectedCode)
    {
        error.Type.Should().Be(ErrorType.Validation);
        error.Code.Should().Be(expectedCode);
        error.Description.Should().NotBeNullOrWhiteSpace();
    }

    [Theory]
    [MemberData(nameof(ValidationErrorDescriptionCases))]
    public void ExpenseError_ShouldHaveCorrectDescription(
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