using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;

namespace ExpenseTracker.Unit.Test.Domain.Budgets;

public sealed class BudgetErrorSpec
{
    #region Cases
    public static TheoryData<Error, string> ValidationErrorCases => new()
    {
        { BudgetError.Amount.EmptyError, "Budget.Amount.Empty" },
        { BudgetError.Amount.OutOfRangeError, "Budget.Amount.Range" },
        { BudgetError.Amount.DecimalPlacesError, "Budget.Amount.DecimalPlaces" }
    };

    public static TheoryData<Error, string> ValidationErrorDescriptionCases => new()
    {
        { BudgetError.Amount.EmptyError, "Budget amount cannot be empty." },
        { BudgetError.Amount.OutOfRangeError, "Budget amount must be between 0.0 and 1000000." },
        { BudgetError.Amount.DecimalPlacesError, "Budget amount must have at most 2 decimal places." }
    };

    public static TheoryData<Error, ErrorType, string, string> RepositoryErrorCases => new()
    {
        { BudgetError.Repository.NotFound(2024, 6), ErrorType.NotFound, "Budget.Repository.NotFound", "Budget for year 2024, month 6 was not found." },
        { BudgetError.Repository.NotFound(1, 1), ErrorType.NotFound, "Budget.Repository.NotFound", "Budget for year 1, month 1 was not found." },
    };
    #endregion

    #region Tests
    [Theory]
    [MemberData(nameof(ValidationErrorCases))]
    public void BudgetError_ShouldHaveCorrectCode(Error error, string expectedCode)
    {
        error.Type.Should().Be(ErrorType.Validation);
        error.Code.Should().Be(expectedCode);
        error.Description.Should().NotBeNullOrWhiteSpace();
    }

    [Theory]
    [MemberData(nameof(ValidationErrorDescriptionCases))]
    public void BudgetError_ShouldHaveCorrectDescription(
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
