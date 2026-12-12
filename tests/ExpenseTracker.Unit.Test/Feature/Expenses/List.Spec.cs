using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Expenses;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Expenses;

public sealed class ListExpensesSpec
{
    private static Expense CreateExpense(string category = "Food") => new()
    {
        Id = 42,
        Description = "Lunch",
        Amount = 12.30m,
        Date = new DateTime(2024, 6, 15),
        Category = category
    };

    private static ListExpenses.Handler CreateHandler(
        Mock<IExpenseRepository> repository,
        Mock<ICategoryRepository>? categoryRepository = null,
        Mock<IBudgetRepository>? budgetRepository = null) =>
        new(
            repository.Object,
            (categoryRepository ?? CreateCategoryRepository("Food", "Travel")).Object,
            (budgetRepository ?? CreateBudgetRepository()).Object,
            NullLogger<ListExpenses.Handler>.Instance);

    private static Mock<IBudgetRepository> CreateBudgetRepository()
    {
        var repository = new Mock<IBudgetRepository>();
        ErrorOr<Budget?> missing = (Budget?)null;
        repository.Setup(r => r.FindBudgetAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(missing);
        repository.Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Budget>)BudgetError.Repository.NotFoundById(99));
        return repository;
    }


    private static Mock<ICategoryRepository> CreateCategoryRepository(params string[] names)
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<List<Category>>)names
                .Select(name => new Category { Id = 42, Name = name })
                .ToList());
        return repository;
    }


    private static Mock<IExpenseRepository> CreateRepositoryWithExpenses(
        List<Expense> expenses,
        Action<ExpenseFilter>? onGetAll = null)
    {
        var repository = new Mock<IExpenseRepository>();
        repository.Setup(r => r.GetAllAsync(It.IsAny<ExpenseFilter>(), It.IsAny<CancellationToken>()))
            .Callback<ExpenseFilter, CancellationToken>((filter, _) => onGetAll?.Invoke(filter))
            .ReturnsAsync((ErrorOr<List<Expense>>)expenses);
        return repository;
    }

    private static void VerifyGetAllCalled(Mock<IExpenseRepository> repository, Times times) =>
        repository.Verify(
            r => r.GetAllAsync(It.IsAny<ExpenseFilter>(), It.IsAny<CancellationToken>()),
            times);

    #region Tests
    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldReturnExpenses()
    {
        var expenses = new List<Expense> { CreateExpense(), CreateExpense("Travel") };
        ExpenseFilter? capturedFilter = null;
        var repository = CreateRepositoryWithExpenses(expenses, filter => capturedFilter = filter);
        var handler = CreateHandler(repository);
        var request = new ListExpenses.Request(
            Description: "Lunch", Month: 6, Year: 2024, Day: 15, Category: "Food");

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        result.Value.Should().BeEquivalentTo(expenses.Select(ExpenseModel.FromDomain).ToList());
        capturedFilter.Should().NotBeNull();
        capturedFilter!.Description.Should().Be("Lunch");
        capturedFilter.Month.Should().Be(6);
        capturedFilter.Year.Should().Be(2024);
        capturedFilter.Day.Should().Be(15);
        capturedFilter.Category.Should().Be("Food");
        VerifyGetAllCalled(repository, Times.Once());
    }

    [Fact]
    public async Task HandleAsync_NoFilters_ShouldReturnAllExpenses()
    {
        var repository = CreateRepositoryWithExpenses([]);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(new ListExpenses.Request());

        result.IsError.Should().BeFalse();
        result.Value.Should().BeEmpty();
        VerifyGetAllCalled(repository, Times.Once());
    }

    [Fact]
    public async Task HandleAsync_InvalidMonth_ShouldReturnExpectedErrorWithoutFetching()
    {
        var repository = new Mock<IExpenseRepository>();
        var handler = CreateHandler(repository);
        var request = new ListExpenses.Request(Month: 13);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Month.Invalid.Code);
        VerifyGetAllCalled(repository, Times.Never());
    }

    [Fact]
    public async Task HandleAsync_InvalidDescription_ShouldReturnExpectedErrorWithoutFetching()
    {
        var repository = new Mock<IExpenseRepository>();
        var handler = CreateHandler(repository);
        var request = new ListExpenses.Request(
            Description: new string('a', ExpenseConstraint.Description.Length.Max + 1));

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Description.LengthError.Code);
        VerifyGetAllCalled(repository, Times.Never());
    }

    [Fact]
    public async Task HandleAsync_RepositoryFails_ShouldReturnRepositoryError()
    {
        var repository = new Mock<IExpenseRepository>();
        var repositoryError = ExpenseError.Repository.NotFound(0);
        repository.Setup(r => r.GetAllAsync(It.IsAny<ExpenseFilter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<List<Expense>>)repositoryError);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(new ListExpenses.Request());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(repositoryError.Code);
        VerifyGetAllCalled(repository, Times.Once());
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldLogListSuccessOnly()
    {
        var repository = CreateRepositoryWithExpenses([CreateExpense()]);
        var logger = new CapturingLogger<ListExpenses.Handler>();
        var handler = new ListExpenses.Handler(repository.Object, CreateCategoryRepository("Food", "Travel").Object, CreateBudgetRepository().Object, logger);

        var result = await handler.HandleAsync(new ListExpenses.Request(Month: 6, Year: 2024));

        result.IsError.Should().BeFalse();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Expense list retrieved successfully");
    }

    [Fact]
    public async Task HandleAsync_InvalidRequest_ShouldLogListFailureOnly()
    {
        var repository = new Mock<IExpenseRepository>();
        var logger = new CapturingLogger<ListExpenses.Handler>();
        var handler = new ListExpenses.Handler(repository.Object, CreateCategoryRepository("Food", "Travel").Object, CreateBudgetRepository().Object, logger);

        var result = await handler.HandleAsync(new ListExpenses.Request(Month: 13));

        result.IsError.Should().BeTrue();
        VerifyGetAllCalled(repository, Times.Never());
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Expense list retrieval failed")
            .And.Contain(CalendarError.Month.Invalid.Code);
    }

    [Fact]
    public void ValidateRequest_AllNullCriteria_ShouldSucceed()
    {
        var result = ListExpenses.Handler.ValidateRequest(new ListExpenses.Request());

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public async Task HandleAsync_CategoryId_ShouldFilterByResolvedCategoryName()
    {
        ExpenseFilter? capturedFilter = null;
        var categoryRepository = new Mock<ICategoryRepository>();
        categoryRepository.Setup(r => r.GetByIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Category>)new Category { Id = 7, Name = "Food" });
        var repository = CreateRepositoryWithExpenses(
            [CreateExpense()],
            filter => capturedFilter = filter);
        var handler = CreateHandler(repository, categoryRepository);
        var request = new ListExpenses.Request(CategoryId: 7);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        capturedFilter.Should().NotBeNull();
        capturedFilter!.Category.Should().Be("Food");
    }

    [Fact]
    public async Task HandleAsync_BudgetId_ShouldFilterByAssignedBudget()
    {
        ExpenseFilter? capturedFilter = null;
        var budgetRepository = new Mock<IBudgetRepository>();
        budgetRepository.Setup(r => r.GetByIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Budget>)new Budget { Id = 7, Year = 2024, Month = 6, Amount = 500m });
        var repository = CreateRepositoryWithExpenses(
            [CreateExpense()],
            filter => capturedFilter = filter);
        var handler = CreateHandler(repository, budgetRepository: budgetRepository);
        var request = new ListExpenses.Request(BudgetId: 7);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        capturedFilter!.BudgetId.Should().Be(7);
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