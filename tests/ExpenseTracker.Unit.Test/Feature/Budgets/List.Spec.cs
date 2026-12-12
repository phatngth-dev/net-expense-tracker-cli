using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Feature.Budgets;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Budgets;

public sealed class ListBudgetsSpec
{
    private static ListBudgets.Handler CreateHandler(Mock<IBudgetRepository> repository) =>
        new(repository.Object, NullLogger<ListBudgets.Handler>.Instance);

    private static Mock<IBudgetRepository> CreateRepositoryWithBudgets(List<Budget> budgets)
    {
        var repository = new Mock<IBudgetRepository>();
        repository.Setup(r => r.GetBudgetsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<List<Budget>>)budgets);
        return repository;
    }

    #region Tests
    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldReturnBudgets()
    {
        var budgets = new List<Budget>
        {
            new() { Year = 2024, Month = 6, Amount = 500m },
            new() { Year = 2024, Month = 7, Amount = 300m }
        };
        var repository = CreateRepositoryWithBudgets(budgets);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(new ListBudgets.Request());

        result.IsError.Should().BeFalse();
        result.Value.Should().BeEquivalentTo(budgets.Select(BudgetModel.FromDomain).ToList());
        repository.Verify(r => r.GetBudgetsAsync(It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task HandleAsync_RepositoryFails_ShouldReturnRepositoryError()
    {
        var repository = new Mock<IBudgetRepository>();
        var repositoryError = BudgetError.Repository.NotFound(2024, 6);
        repository.Setup(r => r.GetBudgetsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<List<Budget>>)repositoryError);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(new ListBudgets.Request());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(repositoryError.Code);
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldLogListSuccessOnly()
    {
        var repository = CreateRepositoryWithBudgets([]);
        var logger = new CapturingLogger<ListBudgets.Handler>();
        var handler = new ListBudgets.Handler(repository.Object, logger);

        var result = await handler.HandleAsync(new ListBudgets.Request());

        result.IsError.Should().BeFalse();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Budget list retrieved successfully");
    }

    [Fact]
    public async Task HandleAsync_RepositoryFails_ShouldLogListFailureOnly()
    {
        var repository = new Mock<IBudgetRepository>();
        var repositoryError = BudgetError.Repository.NotFound(2024, 6);
        repository.Setup(r => r.GetBudgetsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<List<Budget>>)repositoryError);
        var logger = new CapturingLogger<ListBudgets.Handler>();
        var handler = new ListBudgets.Handler(repository.Object, logger);

        var result = await handler.HandleAsync(new ListBudgets.Request());

        result.IsError.Should().BeTrue();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Budget list retrieval failed")
            .And.Contain(repositoryError.Code);
    }

    [Fact]
    public void ValidateRequest_EmptyRequest_ShouldSucceed()
    {
        var result = ListBudgets.Handler.ValidateRequest(new ListBudgets.Request());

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
