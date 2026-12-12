using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Expenses;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Expenses;

public sealed class DeleteExpenseSpec
{
    private static readonly Guid ExpenseId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    private static DeleteExpense.Handler CreateHandler(Mock<IExpenseRepository> repository) =>
        new(repository.Object, NullLogger<DeleteExpense.Handler>.Instance);

    private static Mock<IExpenseRepository> CreateSuccessfulRepository()
    {
        var repository = new Mock<IExpenseRepository>();
        repository.Setup(r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Deleted>)Result.Deleted);
        return repository;
    }

    private static void VerifyDeleteCalled(Mock<IExpenseRepository> repository, Times times) =>
        repository.Verify(
            r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            times);

    #region Tests
    [Fact]
    public async Task HandleAsync_ValidId_ShouldDeleteAndSucceed()
    {
        var repository = CreateSuccessfulRepository();
        var handler = CreateHandler(repository);
        var request = new DeleteExpense.Request { Id = ExpenseId };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        VerifyDeleteCalled(repository, Times.Once());
        repository.Verify(r => r.DeleteAsync(ExpenseId, It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task HandleAsync_EmptyId_ShouldReturnInvalidErrorWithoutDeleting()
    {
        var repository = new Mock<IExpenseRepository>();
        var handler = CreateHandler(repository);
        var request = new DeleteExpense.Request { Id = Guid.Empty };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Id.Invalid.Code);
        VerifyDeleteCalled(repository, Times.Never());
    }

    [Fact]
    public async Task HandleAsync_RepositoryFails_ShouldReturnRepositoryError()
    {
        var repository = new Mock<IExpenseRepository>();
        ErrorOr<Deleted> repositoryError = ExpenseError.Repository.NotFound(ExpenseId);
        repository.Setup(r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(repositoryError);
        var handler = CreateHandler(repository);
        var request = new DeleteExpense.Request { Id = ExpenseId };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Repository.NotFound(ExpenseId).Code);
        VerifyDeleteCalled(repository, Times.Once());
    }

    [Fact]
    public async Task HandleAsync_ValidId_ShouldLogDeleteSuccessOnly()
    {
        var repository = CreateSuccessfulRepository();
        var logger = new CapturingLogger<DeleteExpense.Handler>();
        var handler = new DeleteExpense.Handler(repository.Object, logger);
        var request = new DeleteExpense.Request { Id = ExpenseId };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Expense deleted successfully");
    }

    [Fact]
    public async Task HandleAsync_InvalidId_ShouldLogDeleteFailureOnly()
    {
        var repository = new Mock<IExpenseRepository>();
        var logger = new CapturingLogger<DeleteExpense.Handler>();
        var handler = new DeleteExpense.Handler(repository.Object, logger);
        var request = new DeleteExpense.Request { Id = Guid.Empty };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        VerifyDeleteCalled(repository, Times.Never());
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Expense delete failed")
            .And.Contain(ExpenseError.Id.Invalid.Code);
    }

    [Fact]
    public void ValidateRequest_ValidId_ShouldSucceed()
    {
        var request = new DeleteExpense.Request { Id = ExpenseId };

        var result = DeleteExpense.Handler.ValidateRequest(request);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void ValidateRequest_EmptyId_ShouldReturnInvalidError()
    {
        var request = new DeleteExpense.Request { Id = Guid.Empty };

        var result = DeleteExpense.Handler.ValidateRequest(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Id.Invalid.Code);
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
