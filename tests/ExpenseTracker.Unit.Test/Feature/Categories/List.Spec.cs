using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Feature.Categories;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Categories;

public sealed class ListCategoriesSpec
{
    private static Category CreateCategory(string name) => new()
    {
        Id = 42,
        Name = name,
        CreatedAt = new DateTime(2024, 6, 1, 9, 0, 0),
        UpdatedAt = new DateTime(2024, 6, 1, 9, 0, 0)
    };

    private static ListCategories.Handler CreateHandler(Mock<ICategoryRepository> repository) =>
        new(repository.Object, NullLogger<ListCategories.Handler>.Instance);

    private static Mock<ICategoryRepository> CreateRepositoryWithCategories(
        List<Category> categories)
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<List<Category>>)categories);
        return repository;
    }

    #region Tests
    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldReturnCategoryModels()
    {
        var categories = new List<Category> { CreateCategory("Food"), CreateCategory("Travel") };
        var repository = CreateRepositoryWithCategories(categories);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(new ListCategories.Request());

        result.IsError.Should().BeFalse();
        result.Value.Should().BeEquivalentTo(categories.Select(CategoryModel.FromDomain).ToList());
        repository.Verify(r => r.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task HandleAsync_RepositoryFails_ShouldReturnRepositoryError()
    {
        var repository = new Mock<ICategoryRepository>();
        var repositoryError = CategoryError.Repository.NotFound(0);
        repository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<List<Category>>)repositoryError);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(new ListCategories.Request());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(repositoryError.Code);
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldLogListSuccessOnly()
    {
        var repository = CreateRepositoryWithCategories([CreateCategory("Food")]);
        var logger = new CapturingLogger<ListCategories.Handler>();
        var handler = new ListCategories.Handler(repository.Object, logger);

        var result = await handler.HandleAsync(new ListCategories.Request());

        result.IsError.Should().BeFalse();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Category list retrieved successfully");
    }

    [Fact]
    public async Task HandleAsync_RepositoryFails_ShouldLogListFailureOnly()
    {
        var repository = new Mock<ICategoryRepository>();
        var repositoryError = CategoryError.Repository.NotFound(0);
        repository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<List<Category>>)repositoryError);
        var logger = new CapturingLogger<ListCategories.Handler>();
        var handler = new ListCategories.Handler(repository.Object, logger);

        var result = await handler.HandleAsync(new ListCategories.Request());

        result.IsError.Should().BeTrue();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Category list retrieval failed")
            .And.Contain(repositoryError.Code);
    }

    [Fact]
    public void ValidateRequest_EmptyRequest_ShouldSucceed()
    {
        var result = ListCategories.Handler.ValidateRequest(new ListCategories.Request());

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