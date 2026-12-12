using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Feature.Budgets;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Budgets;

public sealed class RemoveBudgetSpec
{
    private static RemoveBudget.Handler CreateHandler(Mock<IBudgetRepository> repository) =>
        new(repository.Object, NullLogger<RemoveBudget.Handler>.Instance);

    private static RemoveBudget.Request CreateRequest(int year = 2024, int month = 6) => new()
    {
        Year = year,
        Month = month
    };

    #region Tests
    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldDeleteBudget()
    {
        var repository = new Mock<IBudgetRepository>();
        repository.Setup(r => r.DeleteBudgetAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Deleted>)Result.Deleted);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest());

        result.IsError.Should().BeFalse();
        repository.Verify(
            r => r.DeleteBudgetAsync(2024, 6, It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Theory]
    [InlineData(0, 6, "Calendar.Year.Invalid")]
    [InlineData(2024, 13, "Calendar.Month.Invalid")]
    public async Task HandleAsync_InvalidRequest_ShouldReturnExpectedErrorWithoutDeleting(
        int year,
        int month,
        string expectedCode)
    {
        var repository = new Mock<IBudgetRepository>();
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest(year, month));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(expectedCode);
        repository.Verify(
            r => r.DeleteBudgetAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task HandleAsync_RepositoryFails_ShouldReturnRepositoryError()
    {
        var repositoryError = BudgetError.Repository.NotFound(2024, 6);
        var repository = new Mock<IBudgetRepository>();
        repository.Setup(r => r.DeleteBudgetAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Deleted>)repositoryError);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(repositoryError.Code);
        repository.Verify(
            r => r.DeleteBudgetAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldLogDeleteSuccessOnly()
    {
        var repository = new Mock<IBudgetRepository>();
        repository.Setup(r => r.DeleteBudgetAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Deleted>)Result.Deleted);
        var logger = new CapturingLogger<RemoveBudget.Handler>();
        var handler = new RemoveBudget.Handler(repository.Object, logger);

        var result = await handler.HandleAsync(CreateRequest());

        result.IsError.Should().BeFalse();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Budget deleted successfully");
    }

    [Fact]
    public async Task HandleAsync_InvalidRequest_ShouldLogDeleteFailureOnly()
    {
        var repository = new Mock<IBudgetRepository>();
        var logger = new CapturingLogger<RemoveBudget.Handler>();
        var handler = new RemoveBudget.Handler(repository.Object, logger);

        var result = await handler.HandleAsync(CreateRequest(year: 0));

        result.IsError.Should().BeTrue();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Budget delete failed")
            .And.Contain(CalendarError.Year.Invalid.Code);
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
