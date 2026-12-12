using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Feature.Categories;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Categories;

public sealed class AddCategorySpec
{
    private static AddCategory.Handler CreateHandler(Mock<ICategoryRepository> repository) =>
        new(repository.Object, NullLogger<AddCategory.Handler>.Instance);

    private static Mock<ICategoryRepository> CreateSuccessfulRepository(
        Action<Category>? onAdd = null)
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.AddAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()))
            .Callback<Category, CancellationToken>((category, _) => onAdd?.Invoke(category))
            .Returns((Category category, CancellationToken _) =>
            {
                category.Id = 42;
                return Task.FromResult<ErrorOr<Category>>(category);
            });
        return repository;
    }

    private static AddCategory.Request CreateRequest(string name = "Food") => new() { Name = name };

    #region Tests
    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldAddTrimmedNameAndReturnModel()
    {
        Category? addedCategory = null;
        var repository = CreateSuccessfulRepository(category => addedCategory = category);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest("  Food  "));

        result.IsError.Should().BeFalse();
        result.Value.Id.Should().NotBe(0);
        result.Value.Name.Should().Be("Food");
        addedCategory.Should().NotBeNull();
        addedCategory!.Name.Should().Be("Food");
        repository.Verify(
            r => r.AddAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Theory]
    [InlineData("", "Category.Name.Empty")]
    [InlineData("   ", "Category.Name.Length")]
    public async Task HandleAsync_InvalidName_ShouldReturnExpectedErrorWithoutAdding(
        string name,
        string expectedCode)
    {
        var repository = new Mock<ICategoryRepository>();
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest(name));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(expectedCode);
        repository.Verify(
            r => r.AddAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task HandleAsync_RepositoryFails_ShouldReturnRepositoryError()
    {
        var existingId = 11111111;
        var repositoryError = CategoryError.Repository.AlreadyExists(existingId);
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.AddAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Category>)repositoryError);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(repositoryError.Code);
        repository.Verify(
            r => r.AddAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldLogCreationSuccessOnly()
    {
        var repository = CreateSuccessfulRepository();
        var logger = new CapturingLogger<AddCategory.Handler>();
        var handler = new AddCategory.Handler(repository.Object, logger);

        var result = await handler.HandleAsync(CreateRequest());

        result.IsError.Should().BeFalse();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Category created successfully");
    }

    [Fact]
    public async Task HandleAsync_InvalidRequest_ShouldLogCreationFailureOnly()
    {
        var repository = new Mock<ICategoryRepository>();
        var logger = new CapturingLogger<AddCategory.Handler>();
        var handler = new AddCategory.Handler(repository.Object, logger);

        var result = await handler.HandleAsync(CreateRequest(name: ""));

        result.IsError.Should().BeTrue();
        repository.Verify(
            r => r.AddAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()),
            Times.Never());
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Category creation failed")
            .And.Contain(CategoryError.Name.EmptyError.Code);
    }

    [Fact]
    public void ValidateRequest_ValidName_ShouldSucceed()
    {
        var result = AddCategory.Handler.ValidateRequest(CreateRequest());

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