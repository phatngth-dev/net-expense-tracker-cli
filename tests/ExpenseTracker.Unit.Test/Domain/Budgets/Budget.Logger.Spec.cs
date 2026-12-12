using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Budgets;

using Microsoft.Extensions.Logging.Abstractions;

namespace ExpenseTracker.Unit.Test.Domain.Budgets;

public sealed class BudgetLoggerSpec
{
    #region Tests
    [Fact]
    public void LogBudgetSet_ShouldNotThrow()
    {
        var logger = NullLogger.Instance;

        var act = () =>
        {
            logger.LogBudgetSetSuccess(2024, 6, 500m);
            logger.LogBudgetSetFailure(2024, 6, "invalid");
        };

        act.Should().NotThrow();
    }

    [Fact]
    public void LogBudgetDeleteAndList_ShouldNotThrow()
    {
        var logger = NullLogger.Instance;

        var act = () =>
        {
            logger.LogBudgetDeleteSuccess(2024, 6);
            logger.LogBudgetDeleteFailure(2024, 6, "invalid");
            logger.LogBudgetListSuccess(2);
            logger.LogBudgetListFailure("invalid");
        };

        act.Should().NotThrow();
    }

    [Fact]
    public void LogBudgetStatus_ShouldNotThrow()
    {
        var logger = NullLogger.Instance;

        var act = () =>
        {
            logger.LogBudgetStatusSuccess(2024, 6, 500m, 200m, 300m, false);
            logger.LogBudgetStatusFailure(2024, 6, "invalid");
        };

        act.Should().NotThrow();
    }

    [Fact]
    public void LogBudgetUpdate_ShouldNotThrow()
    {
        var logger = NullLogger.Instance;

        var act = () =>
        {
            logger.LogBudgetUpdateSuccess(2024, 6, 750m);
            logger.LogBudgetUpdateFailure(2024, 6, "invalid");
        };

        act.Should().NotThrow();
    }

    [Fact]
    public void LogBudgetSummary_ShouldNotThrow()
    {
        var logger = NullLogger.Instance;

        var act = () =>
        {
            logger.LogBudgetSummarySuccess(2024, 800m, 2);
            logger.LogBudgetSummaryFailure("invalid");
        };

        act.Should().NotThrow();
    }
    #endregion
}
