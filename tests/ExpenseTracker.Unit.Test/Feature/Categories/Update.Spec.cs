using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Categories;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Categories;

public sealed class UpdateCategorySpec
{
    private static readonly int CategoryId = 22222222;
    private static readonly DateTime ExistingCreatedAt = new(2024, 6, 1, 9, 0, 0);

    private static Category CreateExisting() => new()
    {
        Id = CategoryId,
        Name = "Food",
        CreatedAt = ExistingCreatedAt,
        UpdatedAt = ExistingCreatedAt
    };

    private static UpdateCategory.Handler CreateHandler(
        Mock<ICategoryRepository> repository,
        Mock<IExpenseRepository>? expenseRepository = null) =>
        new(
            repository.Object,
            (expenseRepository ?? CreateExpenseRepository()).Object,
            NullLogger<UpdateCategory.Handler>.Instance);

    private static Mock<IExpenseRepository> CreateExpenseRepository(Error? renameError = null)
    {
        var repository = new Mock<IExpenseRepository>();
        ErrorOr<Updated> renameResult;
        if (renameError is null)
        {
            renameResult = Result.Updated;
        }
        else
        {
            renameResult = (ErrorOr<Updated>)renameError;
        }
        repository.Setup(r => r.UpdateCategoryNameAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(renameResult);
        return repository;
    }


    private static Mock<ICategoryRepository> CreateRepositoryWithExisting(
        Category existing,
        Action<Category>? onUpdate = null)
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Category>)existing);
        repository.Setup(r => r.UpdateAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()))
            .Callback<Category, CancellationToken>((category, _) => onUpdate?.Invoke(category))
            .ReturnsAsync((ErrorOr<Updated>)Result.Updated);
        return repository;
    }

    #region Tests
    [Fact]
    public async Task HandleAsync_ValidName_ShouldUpdateTrimmedNameAndPreserveCreatedAt()
    {
        var existing = CreateExisting();
        Category? updatedCategory = null;
        var repository = CreateRepositoryWithExisting(existing, category => updatedCategory = category);
        var handler = CreateHandler(repository);
        var request = new UpdateCategory.Request { Id = CategoryId, Name = "  Travel  " };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        updatedCategory.Should().NotBeNull();
        updatedCategory!.Id.Should().Be(CategoryId);
        updatedCategory.Name.Should().Be("Travel");
        updatedCategory.CreatedAt.Should().Be(existing.CreatedAt);
        repository.Verify(
            r => r.GetByIdAsync(CategoryId, It.IsAny<CancellationToken>()),
            Times.Once());
        repository.Verify(
            r => r.UpdateAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task HandleAsync_NoFieldsProvided_ShouldReturnNoFieldsError()
    {
        var repository = CreateRepositoryWithExisting(CreateExisting());
        var handler = CreateHandler(repository);
        var request = new UpdateCategory.Request { Id = CategoryId };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CategoryError.Update.NoFieldsError.Code);
        repository.Verify(
            r => r.UpdateAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task HandleAsync_EmptyId_ShouldReturnInvalidErrorWithoutFetching()
    {
        var repository = new Mock<ICategoryRepository>();
        var handler = CreateHandler(repository);
        var request = new UpdateCategory.Request { Id = 0, Name = "Travel" };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CategoryError.Id.Invalid.Code);
        repository.Verify(
            r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task HandleAsync_NotFound_ShouldReturnNotFoundError()
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Category>)CategoryError.Repository.NotFound(CategoryId));
        var handler = CreateHandler(repository);
        var request = new UpdateCategory.Request { Id = CategoryId, Name = "Travel" };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CategoryError.Repository.NotFound(CategoryId).Code);
        repository.Verify(
            r => r.UpdateAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task HandleAsync_InvalidName_ShouldReturnExpectedError()
    {
        var repository = CreateRepositoryWithExisting(CreateExisting());
        var handler = CreateHandler(repository);
        var request = new UpdateCategory.Request { Id = CategoryId, Name = "   " };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CategoryError.Name.LengthError.Code);
        repository.Verify(
            r => r.UpdateAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task HandleAsync_RepositoryUpdateFails_ShouldReturnRepositoryError()
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Category>)CreateExisting());
        var repositoryError = CategoryError.Repository.NotFound(CategoryId);
        repository.Setup(r => r.UpdateAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Updated>)repositoryError);
        var handler = CreateHandler(repository);
        var request = new UpdateCategory.Request { Id = CategoryId, Name = "Travel" };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(repositoryError.Code);
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldLogUpdateSuccessOnly()
    {
        var repository = CreateRepositoryWithExisting(CreateExisting());
        var logger = new CapturingLogger<UpdateCategory.Handler>();
        var handler = new UpdateCategory.Handler(repository.Object, CreateExpenseRepository().Object, logger);
        var request = new UpdateCategory.Request { Id = CategoryId, Name = "Travel" };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Category updated successfully");
    }

    [Fact]
    public async Task HandleAsync_InvalidRequest_ShouldLogUpdateFailureOnly()
    {
        var repository = CreateRepositoryWithExisting(CreateExisting());
        var logger = new CapturingLogger<UpdateCategory.Handler>();
        var handler = new UpdateCategory.Handler(repository.Object, CreateExpenseRepository().Object, logger);
        var request = new UpdateCategory.Request { Id = CategoryId, Name = "   " };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Category update failed")
            .And.Contain(CategoryError.Name.LengthError.Code);
    }

    [Fact]
    public void ValidateRequest_PartialName_ShouldSucceed()
    {
        var request = new UpdateCategory.Request { Id = CategoryId, Name = "Travel" };

        var result = UpdateCategory.Handler.ValidateRequest(request);

        result.IsError.Should().BeFalse();
    }
    [Fact]
    public async Task HandleAsync_Rename_ShouldCascadeNewNameToExpenses()
    {
        var expenseRepository = CreateExpenseRepository();
        var repository = CreateRepositoryWithExisting(CreateExisting());
        var handler = CreateHandler(repository, expenseRepository);
        var request = new UpdateCategory.Request { Id = CategoryId, Name = "Travel" };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        expenseRepository.Verify(
            r => r.UpdateCategoryNameAsync("Food", "Travel", It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task HandleAsync_RenameCascadeFails_ShouldReturnRepositoryError()
    {
        var expenseRepository = CreateExpenseRepository(
            CategoryError.Repository.NotFound(CategoryId));
        var repository = CreateRepositoryWithExisting(CreateExisting());
        var handler = CreateHandler(repository, expenseRepository);
        var request = new UpdateCategory.Request { Id = CategoryId, Name = "Travel" };

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CategoryError.Repository.NotFound(CategoryId).Code);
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