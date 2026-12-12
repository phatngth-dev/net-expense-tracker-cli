using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Expenses;

using Microsoft.Extensions.Logging.Abstractions;

namespace ExpenseTracker.Unit.Test.Domain.Expenses;

public sealed class ExpenseLoggerSpec
{
    private static readonly Guid ExpenseId = Guid.Parse("88888888-8888-8888-8888-888888888888");

    #region Tests
    [Fact]
    public void LogExpenseCreationSuccess_ShouldNotThrow()
    {
        var logger = NullLogger.Instance;

        var act = () => logger.LogExpenseCreationSuccess(ExpenseId, 12.30m);

        act.Should().NotThrow();
    }

    [Fact]
    public void LogExpenseCreationUpdateAndDelete_ShouldNotThrow()
    {
        var logger = NullLogger.Instance;

        var act = () =>
        {
            logger.LogExpenseCreationFailure("invalid");
            logger.LogExpenseUpdateSuccess(ExpenseId);
            logger.LogExpenseUpdateFailure(ExpenseId, "invalid");
            logger.LogExpenseDeleteSuccess(ExpenseId);
            logger.LogExpenseDeleteFailure(ExpenseId, "invalid");
        };

        act.Should().NotThrow();
    }

    [Fact]
    public void LogExpenseListAndSummary_ShouldNotThrow()
    {
        var logger = NullLogger.Instance;

        var act = () =>
        {
            logger.LogExpenseListSuccess(6, 2024, "Food", 3);
            logger.LogExpenseListFailure("invalid");
            logger.LogExpenseSummarySuccess(6, 2024, 100m, 3, false);
            logger.LogExpenseSummaryFailure("invalid");
        };

        act.Should().NotThrow();
    }

    [Fact]
    public void LogExpenseExport_ShouldNotThrow()
    {
        var logger = NullLogger.Instance;

        var act = () =>
        {
            logger.LogExpenseExportSuccess(3);
            logger.LogExpenseExportFailure("invalid");
        };

        act.Should().NotThrow();
    }
    #endregion
}
