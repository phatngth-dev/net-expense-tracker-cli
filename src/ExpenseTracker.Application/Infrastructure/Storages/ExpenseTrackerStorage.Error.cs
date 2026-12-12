using ErrorOr;

namespace ExpenseTracker.Application.Infrastructure.Storages;

public static class ExpenseTrackerStorageError
{
    #region Directory
    public static class Directory
    {
        public static readonly Error Invalid = Error.Validation(
            code: "Storage.Path.InvalidDirectory",
            description: "Storage directory is invalid.");
    }
    #endregion

    #region FileName
    public static class FileName
    {
        public static readonly Error Invalid = Error.Validation(
            code: "Storage.Path.InvalidFileName",
            description: "Storage file name is invalid.");
    }
    #endregion
}