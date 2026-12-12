namespace ExpenseTracker.Application.Infrastructure.Storages;

public static class ExpenseTrackerStorageDefault
{
    #region EnvironmentVariable
    public static class EnvironmentVariable
    {
        public const string Default = "EXPENSE_TRACKER_DATA_DIR";
    }
    #endregion

    #region FileName
    public static class FileName
    {
        public const string Default = "data.json";
    }
    #endregion

    #region FolderName
    public static class FolderName
    {
        public const string Default = "ExpenseTracker";
    }
    #endregion
}