using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Budgets;
using ExpenseTracker.Application.Feature.Expenses;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Expenses;

public sealed class SummarizeExpensesSpec
{
    private static Expense CreateExpense(string category, decimal amount) => new()
    {
        Id = 42,
        Description = "Expense",
        Amount = amount,
        Date = new DateTime(2024, 6, 15),
        Category = category
    };

    private static Budget CreateBudget(decimal amount = 50m) => new()
    {
        Year = 2024,
        Month = 6,
        Amount = amount
    };

    private static SummarizeExpenses.Handler CreateHandler(
        Mock<IExpenseRepository> repository,
        Mock<IBudgetRepository>? budgetRepository = null,
        Mock<ICategoryRepository>? categoryRepository = null) =>
        new(
            repository.Object,
            (budgetRepository ?? CreateBudgetRepository()).Object,
            (categoryRepository ?? CreateCategoryRepository("Food")).Object,
            NullLogger<SummarizeExpenses.Handler>.Instance);

    private static Mock<ICategoryRepository> CreateCategoryRepository(params string[] names)
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<List<Category>>)names
                .Select(name => new Category { Id = 42, Name = name })
                .ToList());
        return repository;
    }


    private static Mock<IBudgetRepository> CreateBudgetRepository(
        Budget? budget = null,
        Error? error = null)
    {
        var repository = new Mock<IBudgetRepository>();
        ErrorOr<Budget?> result;
        if (error is not null)
        {
            result = (ErrorOr<Budget?>)error;
        }
        else
        {
            result = budget;
        }
        repository.Setup(r => r.FindBudgetAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);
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
    public async Task HandleAsync_ValidRequest_ShouldGroupTotalsByCategory()
    {
        ExpenseFilter? capturedFilter = null;
        var repository = CreateRepositoryWithExpenses(
            [
                CreateExpense("Travel", 5m),
                CreateExpense("Food", 10m),
                CreateExpense("food", 20m)
            ],
            filter => capturedFilter = filter);
        var budget = CreateBudget();
        var budgetRepository = CreateBudgetRepository(budget);
        var handler = CreateHandler(repository, budgetRepository);
        var request = new SummarizeExpenses.Request(Description: "Lunch", Month: 6, Year: 2024);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        result.Value.Total.Should().Be(35m);
        result.Value.Count.Should().Be(3);
        result.Value.ByCategory.Should().HaveCount(2);
        result.Value.ByCategory[0].Category.Should().Be("Food");
        result.Value.ByCategory[0].Total.Should().Be(30m);
        result.Value.ByCategory[0].Count.Should().Be(2);
        result.Value.ByCategory[1].Category.Should().Be("Travel");
        result.Value.ByCategory[1].Total.Should().Be(5m);
        result.Value.ByCategory[1].Count.Should().Be(1);
        result.Value.Month.Should().Be(6);
        result.Value.Year.Should().Be(2024);
        result.Value.Budget.Should().Be(BudgetModel.FromDomain(budget));
        result.Value.Remaining.Should().Be(15m);
        result.Value.BudgetExceeded.Should().BeFalse();
        capturedFilter.Should().NotBeNull();
        capturedFilter!.Description.Should().Be("Lunch");
        capturedFilter.Month.Should().Be(6);
        capturedFilter.Year.Should().Be(2024);
        capturedFilter.Day.Should().BeNull();
        capturedFilter.Category.Should().BeNull();
        VerifyGetAllCalled(repository, Times.Once());
        budgetRepository.Verify(
            r => r.FindBudgetAsync(2024, 6, It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task HandleAsync_NoMatchingExpenses_ShouldReturnEmptySummary()
    {
        var repository = CreateRepositoryWithExpenses([]);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(new SummarizeExpenses.Request());

        result.IsError.Should().BeFalse();
        result.Value.Total.Should().Be(0m);
        result.Value.Count.Should().Be(0);
        result.Value.ByCategory.Should().BeEmpty();
        result.Value.Month.Should().BeNull();
        result.Value.Year.Should().BeNull();
        result.Value.Budget.Should().BeNull();
        result.Value.Remaining.Should().BeNull();
        result.Value.BudgetExceeded.Should().BeFalse();
        VerifyGetAllCalled(repository, Times.Once());
    }

    [Fact]
    public async Task HandleAsync_TotalExceedsBudget_ShouldReportExceededWithNegativeRemaining()
    {
        var repository = CreateRepositoryWithExpenses([CreateExpense("Food", 600m)]);
        var budgetRepository = CreateBudgetRepository(CreateBudget(amount: 500m));
        var handler = CreateHandler(repository, budgetRepository);
        var request = new SummarizeExpenses.Request(Month: 6, Year: 2024);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        result.Value.Total.Should().Be(600m);
        result.Value.Budget!.Amount.Should().Be(500m);
        result.Value.Remaining.Should().Be(-100m);
        result.Value.BudgetExceeded.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_NoBudgetForMonthYear_ShouldReturnNullBudgetAndRemaining()
    {
        var repository = CreateRepositoryWithExpenses([CreateExpense("Food", 10m)]);
        var budgetRepository = CreateBudgetRepository(budget: null);
        var handler = CreateHandler(repository, budgetRepository);
        var request = new SummarizeExpenses.Request(Month: 6, Year: 2024);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        result.Value.Budget.Should().BeNull();
        result.Value.Remaining.Should().BeNull();
        result.Value.BudgetExceeded.Should().BeFalse();
        budgetRepository.Verify(
            r => r.FindBudgetAsync(2024, 6, It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task HandleAsync_BudgetLookupFails_ShouldReturnRepositoryError()
    {
        var repository = CreateRepositoryWithExpenses([CreateExpense("Food", 10m)]);
        var budgetError = BudgetError.Repository.NotFound(2024, 6);
        var budgetRepository = CreateBudgetRepository(error: budgetError);
        var handler = CreateHandler(repository, budgetRepository);
        var request = new SummarizeExpenses.Request(Month: 6, Year: 2024);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(budgetError.Code);
    }

    [Fact]
    public async Task HandleAsync_InvalidMonth_ShouldReturnExpectedErrorWithoutFetching()
    {
        var repository = new Mock<IExpenseRepository>();
        var handler = CreateHandler(repository);
        var request = new SummarizeExpenses.Request(Month: 13);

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
        var request = new SummarizeExpenses.Request(
            Description: new string('a', ExpenseConstraint.Description.Length.Max + 1));

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Description.LengthError.Code);
        VerifyGetAllCalled(repository, Times.Never());
    }

    [Fact]
    public async Task HandleAsync_InvalidCategory_ShouldReturnExpectedErrorWithoutFetching()
    {
        var repository = new Mock<IExpenseRepository>();
        var handler = CreateHandler(repository);
        var request = new SummarizeExpenses.Request(
            Category: new string('a', ExpenseConstraint.Category.Length.Max + 1));

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Category.LengthError.Code);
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

        var result = await handler.HandleAsync(new SummarizeExpenses.Request());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(repositoryError.Code);
        VerifyGetAllCalled(repository, Times.Once());
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldLogSummarySuccessOnly()
    {
        var repository = CreateRepositoryWithExpenses([CreateExpense("Food", 10m)]);
        var budgetRepository = CreateBudgetRepository(CreateBudget());
        var logger = new CapturingLogger<SummarizeExpenses.Handler>();
        var handler = new SummarizeExpenses.Handler(repository.Object, budgetRepository.Object, CreateCategoryRepository("Food").Object, logger);

        var result = await handler.HandleAsync(new SummarizeExpenses.Request(Month: 6, Year: 2024));

        result.IsError.Should().BeFalse();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Expense summary calculated");
    }

    [Fact]
    public async Task HandleAsync_InvalidRequest_ShouldLogSummaryFailureOnly()
    {
        var repository = new Mock<IExpenseRepository>();
        var logger = new CapturingLogger<SummarizeExpenses.Handler>();
        var handler = new SummarizeExpenses.Handler(
            repository.Object,
            CreateBudgetRepository().Object,
            CreateCategoryRepository("Food").Object,
            logger);

        var result = await handler.HandleAsync(new SummarizeExpenses.Request(Month: 13));

        result.IsError.Should().BeTrue();
        VerifyGetAllCalled(repository, Times.Never());
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Expense summary failed")
            .And.Contain(CalendarError.Month.Invalid.Code);
    }

    [Fact]
    public void ValidateRequest_AllNullCriteria_ShouldSucceed()
    {
        var result = SummarizeExpenses.Handler.ValidateRequest(new SummarizeExpenses.Request());

        result.IsError.Should().BeFalse();
    }
    [Fact]
    public async Task HandleAsync_MonthOnly_ShouldUseCurrentYearForFilterAndBudget()
    {
        var currentYear = DateTime.Today.Year;
        ExpenseFilter? capturedFilter = null;
        var repository = CreateRepositoryWithExpenses(
            [CreateExpense("Food", 10m)],
            filter => capturedFilter = filter);
        var budgetRepository = CreateBudgetRepository(CreateBudget(amount: 500m));
        var handler = CreateHandler(repository, budgetRepository);
        var request = new SummarizeExpenses.Request(Month: 6);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        result.Value.Year.Should().Be(currentYear);
        result.Value.Month.Should().Be(6);
        result.Value.Budget.Should().NotBeNull();
        result.Value.Remaining.Should().Be(490m);
        result.Value.BudgetExceeded.Should().BeFalse();
        capturedFilter!.Year.Should().Be(currentYear);
        budgetRepository.Verify(
            r => r.FindBudgetAsync(currentYear, 6, It.IsAny<CancellationToken>()),
            Times.Once());
    }


    [Fact]
    public async Task HandleAsync_CategoryId_ShouldFilterByResolvedCategoryName()
    {
        ExpenseFilter? capturedFilter = null;
        var categoryRepository = new Mock<ICategoryRepository>();
        categoryRepository.Setup(r => r.GetByIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Category>)new Category { Id = 7, Name = "Food" });
        var repository = CreateRepositoryWithExpenses(
            [CreateExpense("Food", 10m)],
            filter => capturedFilter = filter);
        var handler = CreateHandler(repository, categoryRepository: categoryRepository);
        var request = new SummarizeExpenses.Request(CategoryId: 7);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        capturedFilter.Should().NotBeNull();
        capturedFilter!.Category.Should().Be("Food");
    }

    [Fact]
    public async Task HandleAsync_CategoryIdNameMismatch_ShouldReturnNotFoundWithoutFetching()
    {
        var categoryRepository = new Mock<ICategoryRepository>();
        categoryRepository.Setup(r => r.GetByIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Category>)new Category { Id = 7, Name = "Food" });
        var repository = CreateRepositoryWithExpenses([]);
        var handler = CreateHandler(repository, categoryRepository: categoryRepository);
        var request = new SummarizeExpenses.Request(Category: "Travel", CategoryId: 7);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CategoryError.Name.NotFound("Travel").Code);
        VerifyGetAllCalled(repository, Times.Never());
    }

    [Fact]
    public async Task HandleAsync_BudgetId_ShouldUseAssignedBudget()
    {
        ExpenseFilter? capturedFilter = null;
        var budgetRepository = new Mock<IBudgetRepository>();
        budgetRepository.Setup(r => r.GetByIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Budget>)new Budget { Id = 7, Year = 2024, Month = 6, Amount = 500m });
        var repository = CreateRepositoryWithExpenses(
            [CreateExpense("Food", 10m)],
            filter => capturedFilter = filter);
        var handler = CreateHandler(repository, budgetRepository);
        var request = new SummarizeExpenses.Request(BudgetId: 7);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        result.Value.Budget!.Id.Should().Be(7);
        result.Value.Remaining.Should().Be(490m);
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