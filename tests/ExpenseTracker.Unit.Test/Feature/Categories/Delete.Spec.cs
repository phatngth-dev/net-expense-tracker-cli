using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Categories;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Categories;

public sealed class DeleteCategorySpec
{
    private static readonly int CategoryId = 33333333;

    private static Category CreateExisting() => new()
    {
        Id = CategoryId,
        Name = "Food",
        CreatedAt = new DateTime(2024, 6, 1, 9, 0, 0),
        UpdatedAt = new DateTime(2024, 6, 1, 9, 0, 0)
    };

    private static DeleteCategory.Handler CreateHandler(
        Mock<ICategoryRepository> repository,
        Mock<IExpenseRepository>? expenseRepository = null) =>
        new(
            repository.Object,
            (expenseRepository ?? CreateExpenseRepository()).Object,
            NullLogger<DeleteCategory.Handler>.Instance);

    private static Mock<IExpenseRepository> CreateExpenseRepository(
        List<Expense>? expenses = null)
    {
        var repository = new Mock<IExpenseRepository>();
        repository.Setup(r => r.GetAllAsync(It.IsAny<ExpenseFilter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<List<Expense>>)(expenses ?? []));
        return repository;
    }

    private static Mock<ICategoryRepository> CreateSuccessfulRepository()
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Category>)CreateExisting());
        repository.Setup(r => r.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Deleted>)Result.Deleted);
        return repository;
    }

    #region Tests
    [Fact]
    public async Task HandleAsync_ValidId_ShouldDeleteCategory()
    {
        var repository = CreateSuccessfulRepository();
        var handler = CreateHandler(repository);
        var request = new DeleteCategory.Request { Id = CategoryId };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        repository.Verify(
            r => r.DeleteAsync(CategoryId, It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task HandleAsync_EmptyId_ShouldReturnInvalidErrorWithoutDeleting()
    {
        var repository = new Mock<ICategoryRepository>();
        var handler = CreateHandler(repository);
        var request = new DeleteCategory.Request { Id = 0 };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CategoryError.Id.Invalid.Code);
        repository.Verify(
            r => r.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task HandleAsync_RepositoryFails_ShouldReturnRepositoryError()
    {
        var repositoryError = CategoryError.Repository.NotFound(CategoryId);
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Category>)CreateExisting());
        repository.Setup(r => r.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Deleted>)repositoryError);
        var handler = CreateHandler(repository);
        var request = new DeleteCategory.Request { Id = CategoryId };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(repositoryError.Code);
        repository.Verify(
            r => r.DeleteAsync(CategoryId, It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldLogDeleteSuccessOnly()
    {
        var repository = CreateSuccessfulRepository();
        var logger = new CapturingLogger<DeleteCategory.Handler>();
        var handler = new DeleteCategory.Handler(repository.Object, CreateExpenseRepository().Object, logger);
        var request = new DeleteCategory.Request { Id = CategoryId };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Category deleted successfully");
    }

    [Fact]
    public async Task HandleAsync_InvalidRequest_ShouldLogDeleteFailureOnly()
    {
        var repository = new Mock<ICategoryRepository>();
        var logger = new CapturingLogger<DeleteCategory.Handler>();
        var handler = new DeleteCategory.Handler(repository.Object, CreateExpenseRepository().Object, logger);
        var request = new DeleteCategory.Request { Id = 0 };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        repository.Verify(
            r => r.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Never());
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Category delete failed")
            .And.Contain(CategoryError.Id.Invalid.Code);
    }

    [Fact]
    public void ValidateRequest_ValidId_ShouldSucceed()
    {
        var request = new DeleteCategory.Request { Id = CategoryId };

        var result = DeleteCategory.Handler.ValidateRequest(request);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void ValidateRequest_EmptyId_ShouldReturnInvalidError()
    {
        var request = new DeleteCategory.Request { Id = 0 };

        var result = DeleteCategory.Handler.ValidateRequest(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CategoryError.Id.Invalid.Code);
    }
    [Fact]
    public async Task HandleAsync_CategoryInUse_ShouldReturnInUseErrorWithoutDeleting()
    {
        var repository = CreateSuccessfulRepository();
        var expenseRepository = CreateExpenseRepository([
            new Expense { Id = 42, Description = "Lunch", Amount = 10m, Date = new DateTime(2024, 6, 15), Category = "Food" }
        ]);
        var handler = CreateHandler(repository, expenseRepository);
        var request = new DeleteCategory.Request { Id = CategoryId };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CategoryError.Repository.InUse("Food").Code);
        repository.Verify(
            r => r.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Never());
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