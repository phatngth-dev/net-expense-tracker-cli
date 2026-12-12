using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Categories;

using Microsoft.Extensions.Logging.Abstractions;

namespace ExpenseTracker.Unit.Test.Domain.Categories;

public sealed class CategoryLoggerSpec
{
    private static readonly int CategoryId = 88888888;

    #region Tests
    [Fact]
    public void LogCategoryCreation_ShouldNotThrow()
    {
        var logger = NullLogger.Instance;

        var act = () =>
        {
            logger.LogCategoryCreationSuccess(CategoryId, "Food");
            logger.LogCategoryCreationFailure("invalid");
        };

        act.Should().NotThrow();
    }

    [Fact]
    public void LogCategoryUpdateAndDelete_ShouldNotThrow()
    {
        var logger = NullLogger.Instance;

        var act = () =>
        {
            logger.LogCategoryUpdateSuccess(CategoryId);
            logger.LogCategoryUpdateFailure(CategoryId, "invalid");
            logger.LogCategoryDeleteSuccess(CategoryId);
            logger.LogCategoryDeleteFailure(CategoryId, "invalid");
        };

        act.Should().NotThrow();
    }

    [Fact]
    public void LogCategoryList_ShouldNotThrow()
    {
        var logger = NullLogger.Instance;

        var act = () =>
        {
            logger.LogCategoryListSuccess(2);
            logger.LogCategoryListFailure("invalid");
        };

        act.Should().NotThrow();
    }

    [Fact]
    public void LogCategorySummary_ShouldNotThrow()
    {
        var logger = NullLogger.Instance;

        var act = () =>
        {
            logger.LogCategorySummarySuccess(3, 35m);
            logger.LogCategorySummaryFailure("invalid");
        };

        act.Should().NotThrow();
    }
    #endregion
}