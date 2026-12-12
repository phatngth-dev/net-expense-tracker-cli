using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Infrastructure.Repositories;

namespace ExpenseTracker.Unit.Test.Infrastructure.Repositories;

public sealed class JsonDataStoreErrorSpec
{
    #region Cases
    public static TheoryData<Error, string> ErrorCases => new()
    {
        { JsonDataStoreError.CorruptData, "Storage.Data.Corrupt" },
        { JsonDataStoreError.IoFailure, "Storage.Data.IOFailure" }
    };

    public static TheoryData<Error, string> ErrorDescriptionCases => new()
    {
        { JsonDataStoreError.CorruptData, "Stored data is corrupt." },
        { JsonDataStoreError.IoFailure, "Stored data could not be accessed." }
    };
    #endregion

    #region Tests
    [Theory]
    [MemberData(nameof(ErrorCases))]
    public void JsonDataStoreError_ShouldHaveCorrectCode(Error error, string expectedCode)
    {
        error.Type.Should().Be(ErrorType.Failure);
        error.Code.Should().Be(expectedCode);
        error.Description.Should().NotBeNullOrWhiteSpace();
    }

    [Theory]
    [MemberData(nameof(ErrorDescriptionCases))]
    public void JsonDataStoreError_ShouldHaveCorrectDescription(
        Error error,
        string expectedDescription)
    {
        error.Description.Should().Be(expectedDescription);
    }
    #endregion
}