using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Expenses;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Expenses;

public sealed class UpdateExpenseSpec
{
    private static readonly Guid ExpenseId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly DateTime ExistingDate = new(2024, 6, 15, 12, 30, 0);
    private static readonly DateTime ExistingCreatedAt = new(2024, 6, 15, 13, 0, 0);

    private static Expense CreateExisting() => new()
    {
        Id = ExpenseId,
        Description = "Lunch",
        Amount = 12.30m,
        Date = ExistingDate,
        Category = "Food",
        CreatedAt = ExistingCreatedAt,
        UpdatedAt = ExistingCreatedAt
    };

    private static UpdateExpense.Handler CreateHandler(Mock<IExpenseRepository> repository) =>
        new(repository.Object, NullLogger<UpdateExpense.Handler>.Instance);

    private static void SetupExisting(
        Mock<IExpenseRepository> repository,
        Expense existing) =>
        repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Expense>)existing);

    private static Mock<IExpenseRepository> CreateRepositoryWithExisting(
        Expense existing,
        Action<Expense>? onUpdate = null)
    {
        var repository = new Mock<IExpenseRepository>();
        SetupExisting(repository, existing);
        repository.Setup(r => r.UpdateAsync(It.IsAny<Expense>(), It.IsAny<CancellationToken>()))
            .Callback<Expense, CancellationToken>((expense, _) => onUpdate?.Invoke(expense))
            .ReturnsAsync((ErrorOr<Updated>)Result.Updated);
        return repository;
    }

    private static void VerifyUpdateCalled(Mock<IExpenseRepository> repository, Times times) =>
        repository.Verify(
            r => r.UpdateAsync(It.IsAny<Expense>(), It.IsAny<CancellationToken>()),
            times);

    #region Tests
    [Fact]
    public async Task HandleAsync_PartialUpdate_ShouldMergeOntoExistingExpense()
    {
        var existing = CreateExisting();
        Expense? updatedExpense = null;
        var repository = CreateRepositoryWithExisting(existing, expense => updatedExpense = expense);
        var handler = CreateHandler(repository);
        var request = new UpdateExpense.Request { Id = ExpenseId, Description = "Dinner" };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        updatedExpense.Should().NotBeNull();
        updatedExpense!.Id.Should().Be(ExpenseId);
        updatedExpense.Description.Should().Be("Dinner");
        updatedExpense.Amount.Should().Be(existing.Amount);
        updatedExpense.Category.Should().Be(existing.Category);
        updatedExpense.Date.Should().Be(existing.Date);
        updatedExpense.CreatedAt.Should().Be(existing.CreatedAt);
        VerifyUpdateCalled(repository, Times.Once());
    }

    [Fact]
    public async Task HandleAsync_FullUpdate_ShouldApplyAllFields()
    {
        var existing = CreateExisting();
        Expense? updatedExpense = null;
        var repository = CreateRepositoryWithExisting(existing, expense => updatedExpense = expense);
        var handler = CreateHandler(repository);
        var request = new UpdateExpense.Request
        {
            Id = ExpenseId,
            Description = "Dinner",
            Amount = 25.50m,
            Date = new DateOnly(2025, 1, 1),
            Category = "Travel"
        };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        updatedExpense!.Description.Should().Be("Dinner");
        updatedExpense.Amount.Should().Be(25.50m);
        updatedExpense.Category.Should().Be("Travel");
        updatedExpense.Date.Should().Be(new DateTime(2025, 1, 1));
        VerifyUpdateCalled(repository, Times.Once());
    }

    [Fact]
    public async Task HandleAsync_NoFieldsProvided_ShouldReturnNoFieldsError()
    {
        var repository = CreateRepositoryWithExisting(CreateExisting());
        var handler = CreateHandler(repository);
        var request = new UpdateExpense.Request { Id = ExpenseId };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Update.NoFieldsError.Code);
        VerifyUpdateCalled(repository, Times.Never());
    }

    [Fact]
    public async Task HandleAsync_EmptyId_ShouldReturnInvalidErrorWithoutFetching()
    {
        var repository = new Mock<IExpenseRepository>();
        var handler = CreateHandler(repository);
        var request = new UpdateExpense.Request { Id = Guid.Empty, Description = "Dinner" };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Id.Invalid.Code);
        repository.Verify(
            r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never());
        VerifyUpdateCalled(repository, Times.Never());
    }

    [Fact]
    public async Task HandleAsync_NotFound_ShouldReturnNotFoundError()
    {
        var repository = new Mock<IExpenseRepository>();
        repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Expense>)ExpenseError.Repository.NotFound(ExpenseId));
        var handler = CreateHandler(repository);
        var request = new UpdateExpense.Request { Id = ExpenseId, Description = "Dinner" };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Repository.NotFound(ExpenseId).Code);
        VerifyUpdateCalled(repository, Times.Never());
    }

    [Fact]
    public async Task HandleAsync_InvalidAmount_ShouldReturnExpectedError()
    {
        var repository = CreateRepositoryWithExisting(CreateExisting());
        var handler = CreateHandler(repository);
        var request = new UpdateExpense.Request { Id = ExpenseId, Amount = 10.999m };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Amount.DecimalPlacesError.Code);
        VerifyUpdateCalled(repository, Times.Never());
    }

    [Fact]
    public async Task HandleAsync_RepositoryUpdateFails_ShouldReturnRepositoryError()
    {
        var repository = new Mock<IExpenseRepository>();
        SetupExisting(repository, CreateExisting());
        ErrorOr<Updated> repositoryError = ExpenseError.Repository.NotFound(ExpenseId);
        repository.Setup(r => r.UpdateAsync(It.IsAny<Expense>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(repositoryError);
        var handler = CreateHandler(repository);
        var request = new UpdateExpense.Request { Id = ExpenseId, Description = "Dinner" };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Repository.NotFound(ExpenseId).Code);
        VerifyUpdateCalled(repository, Times.Once());
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldLogUpdateSuccessOnly()
    {
        var repository = CreateRepositoryWithExisting(CreateExisting());
        var logger = new CapturingLogger<UpdateExpense.Handler>();
        var handler = new UpdateExpense.Handler(repository.Object, logger);
        var request = new UpdateExpense.Request { Id = ExpenseId, Description = "Dinner" };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Expense updated successfully");
    }

    [Fact]
    public async Task HandleAsync_InvalidRequest_ShouldLogUpdateFailureOnly()
    {
        var repository = CreateRepositoryWithExisting(CreateExisting());
        var logger = new CapturingLogger<UpdateExpense.Handler>();
        var handler = new UpdateExpense.Handler(repository.Object, logger);
        var request = new UpdateExpense.Request { Id = ExpenseId, Amount = 10.999m };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        VerifyUpdateCalled(repository, Times.Never());
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Expense update failed")
            .And.Contain(ExpenseError.Amount.DecimalPlacesError.Code);
    }

    [Fact]
    public void ValidateRequest_PartialAmountOnly_ShouldSucceed()
    {
        var request = new UpdateExpense.Request { Id = ExpenseId, Amount = 20m };

        var result = UpdateExpense.Handler.ValidateRequest(request);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void ValidateRequest_NoFields_ShouldReturnNoFieldsError()
    {
        var request = new UpdateExpense.Request { Id = ExpenseId };

        var result = UpdateExpense.Handler.ValidateRequest(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Update.NoFieldsError.Code);
    }

    [Fact]
    public void ValidateRequest_EmptyId_ShouldReturnInvalidError()
    {
        var request = new UpdateExpense.Request { Id = Guid.Empty, Amount = 20m };

        var result = UpdateExpense.Handler.ValidateRequest(request);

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
