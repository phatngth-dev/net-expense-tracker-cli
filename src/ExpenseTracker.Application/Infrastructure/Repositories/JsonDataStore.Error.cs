using ErrorOr;

namespace ExpenseTracker.Application.Infrastructure.Repositories;

public static class JsonDataStoreError
{
    #region Data
    public static readonly Error CorruptData = Error.Failure(
        code: "Storage.Data.Corrupt",
        description: "Stored data is corrupt.");

    public static readonly Error IoFailure = Error.Failure(
        code: "Storage.Data.IOFailure",
        description: "Stored data could not be accessed.");
    #endregion
}