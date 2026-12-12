using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Infrastructure.Storages;

namespace ExpenseTracker.Unit.Test.Infrastructure.Storages;

public sealed class ExpenseTrackerStorageErrorSpec
{
    #region Cases
    public static TheoryData<Error, string> ValidationErrorCases => new()
    {
        { ExpenseTrackerStorageError.Directory.Invalid, "Storage.Path.InvalidDirectory" },
        { ExpenseTrackerStorageError.FileName.Invalid, "Storage.Path.InvalidFileName" }
    };

    public static TheoryData<Error, string> ValidationErrorDescriptionCases => new()
    {
        { ExpenseTrackerStorageError.Directory.Invalid, "Storage directory is invalid." },
        { ExpenseTrackerStorageError.FileName.Invalid, "Storage file name is invalid." }
    };
    #endregion

    #region Tests
    [Theory]
    [MemberData(nameof(ValidationErrorCases))]
    public void ExpenseTrackerStorageError_ShouldHaveCorrectCode(Error error, string expectedCode)
    {
        error.Type.Should().Be(ErrorType.Validation);
        error.Code.Should().Be(expectedCode);
        error.Description.Should().NotBeNullOrWhiteSpace();
    }

    [Theory]
    [MemberData(nameof(ValidationErrorDescriptionCases))]
    public void ExpenseTrackerStorageError_ShouldHaveCorrectDescription(
        Error error,
        string expectedDescription)
    {
        error.Description.Should().Be(expectedDescription);
    }
    #endregion
}