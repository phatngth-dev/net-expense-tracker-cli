namespace ExpenseTracker.Application.Infrastructure.Storages;

public static class ExpenseTrackerStorageConstraint
{
    #region EnvironmentVariableName
    public static class EnvironmentVariableName
    {
        public const int MaxLength = 128;
    }
    #endregion

    #region FileName
    public static class FileName
    {
        public const int MaxLength = 255;
    }
    #endregion
}