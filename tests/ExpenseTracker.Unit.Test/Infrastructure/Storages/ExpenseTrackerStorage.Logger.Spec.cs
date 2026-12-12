using AwesomeAssertions;

using ExpenseTracker.Application.Infrastructure.Storages;

using Microsoft.Extensions.Logging.Abstractions;

namespace ExpenseTracker.Unit.Test.Infrastructure.Storages;

public sealed class ExpenseTrackerStorageLoggerSpec
{
    #region Tests
    [Fact]
    public void LogStoragePathResolution_ShouldNotThrow()
    {
        var logger = NullLogger.Instance;

        var act = () =>
        {
            logger.LogStoragePathResolvedSuccess("/data/ExpenseTracker/data.json");
            logger.LogStoragePathResolutionFailure("invalid");
        };

        act.Should().NotThrow();
    }
    #endregion
}