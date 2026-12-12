using AwesomeAssertions;

using ExpenseTracker.Application.Infrastructure.Storages;

namespace ExpenseTracker.Unit.Test.Infrastructure.Storages;

public sealed class ExpenseTrackerStorageDefaultSpec
{
    #region Tests
    [Fact]
    public void Default_ShouldHaveExpectedValues()
    {
        ExpenseTrackerStorageDefault.EnvironmentVariable.Default.Should().Be("EXPENSE_TRACKER_DATA_DIR");
        ExpenseTrackerStorageDefault.FileName.Default.Should().Be("data.json");
        ExpenseTrackerStorageDefault.FolderName.Default.Should().Be("ExpenseTracker");
    }
    #endregion
}