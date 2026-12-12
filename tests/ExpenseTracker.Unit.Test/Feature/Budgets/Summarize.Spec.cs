using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Feature.Budgets;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Budgets;

public sealed class SummarizeBudgetsSpec
{
    private static Budget CreateBudget(int year, int month, decimal amount) => new()
    {
        Year = year,
        Month = month,
        Amount = amount
    };

    private static List<Budget> CreateBudgets() =>
    [
        CreateBudget(2025, 1, 100m),
        CreateBudget(2024, 7, 300m),
        CreateBudget(2024, 6, 500m)
    ];

    private static SummarizeBudgets.Handler CreateHandler(Mock<IBudgetRepository> repository) =>
        new(repository.Object, NullLogger<SummarizeBudgets.Handler>.Instance);

    private static Mock<IBudgetRepository> CreateRepositoryWithBudgets(List<Budget> budgets)
    {
        var repository = new Mock<IBudgetRepository>();
        repository.Setup(r => r.GetBudgetsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<List<Budget>>)budgets);
        return repository;
    }

    #region Tests
    [Fact]
    public async Task HandleAsync_NoYear_ShouldSummarizeAllBudgets()
    {
        var repository = CreateRepositoryWithBudgets(CreateBudgets());
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(new SummarizeBudgets.Request());

        result.IsError.Should().BeFalse();
        result.Value.Total.Should().Be(900m);
        result.Value.Count.Should().Be(3);
        result.Value.Year.Should().BeNull();
        result.Value.Average.Should().Be(300m);
        result.Value.ByMonth.Should().HaveCount(3);
        result.Value.ByMonth[0].Should().Be(new MonthlyBudgetSummary(0, 2024, 6, 500m));
        result.Value.ByMonth[1].Should().Be(new MonthlyBudgetSummary(0, 2024, 7, 300m));
        result.Value.ByMonth[2].Should().Be(new MonthlyBudgetSummary(0, 2025, 1, 100m));
        repository.Verify(r => r.GetBudgetsAsync(It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task HandleAsync_YearGiven_ShouldSummarizeOnlyThatYear()
    {
        var repository = CreateRepositoryWithBudgets(CreateBudgets());
        var handler = CreateHandler(repository);
        var request = new SummarizeBudgets.Request(Year: 2024);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        result.Value.Total.Should().Be(800m);
        result.Value.Count.Should().Be(2);
        result.Value.Year.Should().Be(2024);
        result.Value.Average.Should().Be(400m);
        result.Value.ByMonth.Should().HaveCount(2);
    }

    [Fact]
    public async Task HandleAsync_NoBudgets_ShouldReturnZeroSummary()
    {
        var repository = CreateRepositoryWithBudgets([]);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(new SummarizeBudgets.Request(Year: 2024));

        result.IsError.Should().BeFalse();
        result.Value.Total.Should().Be(0m);
        result.Value.Count.Should().Be(0);
        result.Value.ByMonth.Should().BeEmpty();
        result.Value.Average.Should().BeNull();
    }

    [Fact]
    public async Task HandleAsync_InvalidYear_ShouldReturnExpectedErrorWithoutFetching()
    {
        var repository = new Mock<IBudgetRepository>();
        var handler = CreateHandler(repository);
        var request = new SummarizeBudgets.Request(Year: 0);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Year.Invalid.Code);
        repository.Verify(r => r.GetBudgetsAsync(It.IsAny<CancellationToken>()), Times.Never());
    }

    [Fact]
    public async Task HandleAsync_RepositoryFails_ShouldReturnRepositoryError()
    {
        var repository = new Mock<IBudgetRepository>();
        var repositoryError = BudgetError.Repository.NotFound(2024, 6);
        repository.Setup(r => r.GetBudgetsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<List<Budget>>)repositoryError);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(new SummarizeBudgets.Request());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(repositoryError.Code);
        repository.Verify(r => r.GetBudgetsAsync(It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldLogSummarySuccessOnly()
    {
        var repository = CreateRepositoryWithBudgets(CreateBudgets());
        var logger = new CapturingLogger<SummarizeBudgets.Handler>();
        var handler = new SummarizeBudgets.Handler(repository.Object, logger);

        var result = await handler.HandleAsync(new SummarizeBudgets.Request(Year: 2024));

        result.IsError.Should().BeFalse();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Budget summary calculated");
    }

    [Fact]
    public async Task HandleAsync_InvalidRequest_ShouldLogSummaryFailureOnly()
    {
        var repository = new Mock<IBudgetRepository>();
        var logger = new CapturingLogger<SummarizeBudgets.Handler>();
        var handler = new SummarizeBudgets.Handler(repository.Object, logger);

        var result = await handler.HandleAsync(new SummarizeBudgets.Request(Year: 0));

        result.IsError.Should().BeTrue();
        repository.Verify(r => r.GetBudgetsAsync(It.IsAny<CancellationToken>()), Times.Never());
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Budget summary failed")
            .And.Contain(CalendarError.Year.Invalid.Code);
    }

    [Fact]
    public void ValidateRequest_ValidYear_ShouldSucceed()
    {
        var result = SummarizeBudgets.Handler.ValidateRequest(new SummarizeBudgets.Request(Year: 2024));

        result.IsError.Should().BeFalse();
    }
    #endregion

    private sealed class CapturingLogger<T> : ILogger<T>
    {
        public List<string> Messages { get; } = [];

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Messages.Add(formatter(state, exception));
    }
}