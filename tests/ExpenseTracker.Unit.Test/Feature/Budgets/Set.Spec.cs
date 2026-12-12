using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Feature.Budgets;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Budgets;

public sealed class SetBudgetSpec
{
    private static SetBudget.Handler CreateHandler(Mock<IBudgetRepository> repository) =>
        new(repository.Object, NullLogger<SetBudget.Handler>.Instance);

    private static Mock<IBudgetRepository> CreateSuccessfulRepository(
        Action<Budget>? onSet = null)
    {
        var repository = new Mock<IBudgetRepository>();
        repository.Setup(r => r.SetBudgetAsync(It.IsAny<Budget>(), It.IsAny<CancellationToken>()))
            .Callback<Budget, CancellationToken>((budget, _) => onSet?.Invoke(budget))
            .Returns((Budget budget, CancellationToken _) =>
                Task.FromResult<ErrorOr<Budget>>(budget));
        return repository;
    }

    private static SetBudget.Request CreateRequest(
        int year = 2024,
        int month = 6,
        decimal amount = 500m) =>
        new() { Year = year, Month = month, Amount = amount };

    #region Tests
    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldSetAndReturnBudget()
    {
        Budget? setBudget = null;
        var repository = CreateSuccessfulRepository(budget => setBudget = budget);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest());

        result.IsError.Should().BeFalse();
        result.Value.Year.Should().Be(2024);
        result.Value.Month.Should().Be(6);
        result.Value.Amount.Should().Be(500m);
        result.Value.Should().Be(BudgetModel.FromDomain(setBudget!));
        repository.Verify(
            r => r.SetBudgetAsync(It.IsAny<Budget>(), It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Theory]
    [InlineData(0, 6, 500, "Calendar.Year.Invalid")]
    [InlineData(2024, 13, 500, "Calendar.Month.Invalid")]
    [InlineData(2024, 6, 10.999, "Budget.Amount.DecimalPlaces")]
    public async Task HandleAsync_InvalidRequest_ShouldReturnExpectedErrorWithoutSetting(
        int year,
        int month,
        decimal amount,
        string expectedCode)
    {
        var repository = new Mock<IBudgetRepository>();
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest(year, month, amount));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(expectedCode);
        repository.Verify(
            r => r.SetBudgetAsync(It.IsAny<Budget>(), It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task HandleAsync_RepositoryFails_ShouldReturnRepositoryError()
    {
        var repositoryError = BudgetError.Repository.NotFound(2024, 6);
        var repository = new Mock<IBudgetRepository>();
        repository.Setup(r => r.SetBudgetAsync(It.IsAny<Budget>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Budget>)repositoryError);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(repositoryError.Code);
        repository.Verify(
            r => r.SetBudgetAsync(It.IsAny<Budget>(), It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldLogSetSuccessOnly()
    {
        var repository = CreateSuccessfulRepository();
        var logger = new CapturingLogger<SetBudget.Handler>();
        var handler = new SetBudget.Handler(repository.Object, logger);

        var result = await handler.HandleAsync(CreateRequest());

        result.IsError.Should().BeFalse();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Budget set successfully");
    }

    [Fact]
    public async Task HandleAsync_InvalidRequest_ShouldLogSetFailureOnly()
    {
        var repository = new Mock<IBudgetRepository>();
        var logger = new CapturingLogger<SetBudget.Handler>();
        var handler = new SetBudget.Handler(repository.Object, logger);

        var result = await handler.HandleAsync(CreateRequest(month: 13));

        result.IsError.Should().BeTrue();
        repository.Verify(
            r => r.SetBudgetAsync(It.IsAny<Budget>(), It.IsAny<CancellationToken>()),
            Times.Never());
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Budget set failed")
            .And.Contain(CalendarError.Month.Invalid.Code);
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
