using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Feature.Budgets;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Budgets;

public sealed class UpdateBudgetSpec
{
    private static readonly DateTime ExistingCreatedAt = new(2024, 6, 1, 9, 0, 0);

    private static Budget CreateExisting() => new()
    {
        Year = 2024,
        Month = 6,
        Amount = 500m,
        CreatedAt = ExistingCreatedAt,
        UpdatedAt = ExistingCreatedAt
    };

    private static UpdateBudget.Handler CreateHandler(Mock<IBudgetRepository> repository) =>
        new(repository.Object, NullLogger<UpdateBudget.Handler>.Instance);

    private static Mock<IBudgetRepository> CreateRepositoryWithExisting(
        Budget existing,
        Action<Budget>? onSet = null)
    {
        var repository = new Mock<IBudgetRepository>();
        repository.Setup(r => r.FindBudgetAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Budget?>)existing);
        repository.Setup(r => r.SetBudgetAsync(It.IsAny<Budget>(), It.IsAny<CancellationToken>()))
            .Callback<Budget, CancellationToken>((budget, _) => onSet?.Invoke(budget))
            .Returns((Budget budget, CancellationToken _) =>
                Task.FromResult<ErrorOr<Budget>>(budget));
        return repository;
    }

    private static UpdateBudget.Request CreateRequest(decimal amount = 750m) => new()
    {
        Year = 2024,
        Month = 6,
        Amount = amount
    };

    #region Tests
    [Fact]
    public async Task HandleAsync_ExistingBudget_ShouldUpdateAmountAndPreserveCreatedAt()
    {
        var existing = CreateExisting();
        Budget? setBudget = null;
        var repository = CreateRepositoryWithExisting(existing, budget => setBudget = budget);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest());

        result.IsError.Should().BeFalse();
        result.Value.Year.Should().Be(2024);
        result.Value.Month.Should().Be(6);
        result.Value.Amount.Should().Be(750m);
        result.Value.CreatedAt.Should().Be(existing.CreatedAt);
        result.Value.Should().Be(BudgetModel.FromDomain(setBudget!));
        repository.Verify(
            r => r.FindBudgetAsync(2024, 6, It.IsAny<CancellationToken>()),
            Times.Once());
        repository.Verify(
            r => r.SetBudgetAsync(It.IsAny<Budget>(), It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task HandleAsync_MissingBudget_ShouldReturnNotFoundWithoutSetting()
    {
        var repository = new Mock<IBudgetRepository>();
        ErrorOr<Budget?> missing = (Budget?)null;
        repository.Setup(r => r.FindBudgetAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(missing);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(BudgetError.Repository.NotFound(2024, 6).Code);
        repository.Verify(
            r => r.SetBudgetAsync(It.IsAny<Budget>(), It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task HandleAsync_InvalidAmount_ShouldReturnExpectedErrorWithoutFinding()
    {
        var repository = new Mock<IBudgetRepository>();
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest(amount: 10.999m));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(BudgetError.Amount.DecimalPlacesError.Code);
        repository.Verify(
            r => r.FindBudgetAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task HandleAsync_RepositorySetFails_ShouldReturnRepositoryError()
    {
        var repository = new Mock<IBudgetRepository>();
        repository.Setup(r => r.FindBudgetAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Budget?>)CreateExisting());
        var repositoryError = BudgetError.Repository.NotFound(2024, 6);
        repository.Setup(r => r.SetBudgetAsync(It.IsAny<Budget>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Budget>)repositoryError);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(repositoryError.Code);
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldLogUpdateSuccessOnly()
    {
        var repository = CreateRepositoryWithExisting(CreateExisting());
        var logger = new CapturingLogger<UpdateBudget.Handler>();
        var handler = new UpdateBudget.Handler(repository.Object, logger);

        var result = await handler.HandleAsync(CreateRequest());

        result.IsError.Should().BeFalse();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Budget updated successfully");
    }

    [Fact]
    public async Task HandleAsync_InvalidRequest_ShouldLogUpdateFailureOnly()
    {
        var repository = new Mock<IBudgetRepository>();
        var logger = new CapturingLogger<UpdateBudget.Handler>();
        var handler = new UpdateBudget.Handler(repository.Object, logger);

        var result = await handler.HandleAsync(CreateRequest(amount: 10.999m));

        result.IsError.Should().BeTrue();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Budget update failed")
            .And.Contain(BudgetError.Amount.DecimalPlacesError.Code);
    }

    [Fact]
    public void ValidateRequest_ValidRequest_ShouldSucceed()
    {
        var result = UpdateBudget.Handler.ValidateRequest(CreateRequest());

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
