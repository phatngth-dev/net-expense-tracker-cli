using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Categories;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Categories;

public sealed class SummarizeCategoriesSpec
{
    private static Category CreateCategory(string name) => new()
    {
        Id = 42,
        Name = name,
        CreatedAt = new DateTime(2024, 6, 1),
        UpdatedAt = new DateTime(2024, 6, 1)
    };

    private static Expense CreateExpense(string category, decimal amount) => new()
    {
        Id = 42,
        Description = "Expense",
        Amount = amount,
        Date = new DateTime(2024, 6, 15),
        Category = category
    };

    private static SummarizeCategories.Handler CreateHandler(
        Mock<ICategoryRepository> categoryRepository,
        Mock<IExpenseRepository> expenseRepository) =>
        new(
            categoryRepository.Object,
            expenseRepository.Object,
            NullLogger<SummarizeCategories.Handler>.Instance);

    private static Mock<ICategoryRepository> CreateCategoryRepository(List<Category> categories)
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<List<Category>>)categories);
        return repository;
    }

    private static Mock<IExpenseRepository> CreateExpenseRepository(
        List<Expense> expenses,
        Action<ExpenseFilter>? onGetAll = null)
    {
        var repository = new Mock<IExpenseRepository>();
        repository.Setup(r => r.GetAllAsync(It.IsAny<ExpenseFilter>(), It.IsAny<CancellationToken>()))
            .Callback<ExpenseFilter, CancellationToken>((filter, _) => onGetAll?.Invoke(filter))
            .ReturnsAsync((ErrorOr<List<Expense>>)expenses);
        return repository;
    }

    #region Tests
    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldSummarizeUsageByCategory()
    {
        var categoryRepository = CreateCategoryRepository([CreateCategory("Food"), CreateCategory("Travel")]);
        var expenseRepository = CreateExpenseRepository(
        [
            CreateExpense("Food", 10m),
            CreateExpense("food", 20m),
            CreateExpense("Other", 5m)
        ]);
        var handler = CreateHandler(categoryRepository, expenseRepository);

        var result = await handler.HandleAsync(new SummarizeCategories.Request());

        result.IsError.Should().BeFalse();
        result.Value.Total.Should().Be(35m);
        result.Value.Count.Should().Be(3);
        result.Value.Month.Should().BeNull();
        result.Value.Year.Should().BeNull();
        result.Value.ByCategory.Should().HaveCount(3);
        result.Value.ByCategory[0].Category.Should().Be("Food");
        result.Value.ByCategory[0].Count.Should().Be(2);
        result.Value.ByCategory[0].Total.Should().Be(30m);
        result.Value.ByCategory[1].Category.Should().Be("Other");
        result.Value.ByCategory[1].Count.Should().Be(1);
        result.Value.ByCategory[2].Category.Should().Be("Travel");
        result.Value.ByCategory[2].Count.Should().Be(0);
        result.Value.ByCategory[2].Total.Should().Be(0m);
    }

    [Fact]
    public async Task HandleAsync_MonthOnly_ShouldFilterByCurrentYear()
    {
        ExpenseFilter? capturedFilter = null;
        var categoryRepository = CreateCategoryRepository([CreateCategory("Food")]);
        var expenseRepository = CreateExpenseRepository(
            [CreateExpense("Food", 10m)],
            filter => capturedFilter = filter);
        var handler = CreateHandler(categoryRepository, expenseRepository);
        var currentYear = DateTime.Today.Year;

        var result = await handler.HandleAsync(new SummarizeCategories.Request(Month: 6));

        result.IsError.Should().BeFalse();
        result.Value.Year.Should().Be(currentYear);
        capturedFilter!.Year.Should().Be(currentYear);
        capturedFilter.Month.Should().Be(6);
    }

    [Fact]
    public async Task HandleAsync_InvalidYear_ShouldReturnExpectedErrorWithoutFetching()
    {
        var categoryRepository = new Mock<ICategoryRepository>();
        var expenseRepository = new Mock<IExpenseRepository>();
        var handler = CreateHandler(categoryRepository, expenseRepository);

        var result = await handler.HandleAsync(new SummarizeCategories.Request(Year: 0));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Year.Invalid.Code);
        categoryRepository.Verify(
            r => r.GetAllAsync(It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task HandleAsync_CategoryRepositoryFails_ShouldReturnRepositoryError()
    {
        var categoryRepository = new Mock<ICategoryRepository>();
        var repositoryError = CategoryError.Repository.NotFound(0);
        categoryRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<List<Category>>)repositoryError);
        var expenseRepository = new Mock<IExpenseRepository>();
        var handler = CreateHandler(categoryRepository, expenseRepository);

        var result = await handler.HandleAsync(new SummarizeCategories.Request());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(repositoryError.Code);
        expenseRepository.Verify(
            r => r.GetAllAsync(It.IsAny<ExpenseFilter>(), It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldLogSummarySuccessOnly()
    {
        var categoryRepository = CreateCategoryRepository([CreateCategory("Food")]);
        var expenseRepository = CreateExpenseRepository([CreateExpense("Food", 10m)]);
        var logger = new CapturingLogger<SummarizeCategories.Handler>();
        var handler = new SummarizeCategories.Handler(
            categoryRepository.Object,
            expenseRepository.Object,
            logger);

        var result = await handler.HandleAsync(new SummarizeCategories.Request());

        result.IsError.Should().BeFalse();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Category summary calculated");
    }

    [Fact]
    public async Task HandleAsync_InvalidRequest_ShouldLogSummaryFailureOnly()
    {
        var categoryRepository = new Mock<ICategoryRepository>();
        var expenseRepository = new Mock<IExpenseRepository>();
        var logger = new CapturingLogger<SummarizeCategories.Handler>();
        var handler = new SummarizeCategories.Handler(
            categoryRepository.Object,
            expenseRepository.Object,
            logger);

        var result = await handler.HandleAsync(new SummarizeCategories.Request(Year: 0));

        result.IsError.Should().BeTrue();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Category summary failed")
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