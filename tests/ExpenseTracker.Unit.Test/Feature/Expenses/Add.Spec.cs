using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Expenses;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Expenses;

public sealed class AddExpenseSpec
{
    private static readonly DateOnly ExpenseDate = new(2024, 6, 15);

    private static AddExpense.Handler CreateHandler(
        Mock<IExpenseRepository> repository,
        Mock<ICategoryRepository>? categoryRepository = null,
        Mock<IBudgetRepository>? budgetRepository = null) =>
        new(
            repository.Object,
            (categoryRepository ?? CreateCategoryRepository("Food", "Travel")).Object,
            (budgetRepository ?? CreateBudgetRepository()).Object,
            NullLogger<AddExpense.Handler>.Instance);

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


    private static Mock<IExpenseRepository> CreateSuccessfulRepository(
        Action<Expense>? onAdd = null)
    {
        var repository = new Mock<IExpenseRepository>();
        repository.Setup(r => r.AddAsync(It.IsAny<Expense>(), It.IsAny<CancellationToken>()))
            .Callback<Expense, CancellationToken>(
                (expense, _) => onAdd?.Invoke(expense))
            .Returns((Expense expense, CancellationToken _) =>
            {
                expense.Id = 42;
                return Task.FromResult<ErrorOr<Expense>>(expense);
            });
        return repository;
    }

    private static void VerifyAddCalled(Mock<IExpenseRepository> repository, Times times) =>
        repository.Verify(
            r => r.AddAsync(It.IsAny<Expense>(), It.IsAny<CancellationToken>()),
            times);

    private static AddExpense.Request CreateRequest(
        string description = "Lunch",
        decimal amount = 12.30m,
        string? category = "Food") =>
        new()
        {
            Description = description,
            Amount = amount,
            Category = category,
            Date = ExpenseDate
        };

    #region Cases
    public static TheoryData<string, decimal, string, string> InvalidRequestCases => new()
    {
        { "", 12.30m, "Food", ExpenseError.Description.EmptyError.Code },
        { "Lunch", -1m, "Food", ExpenseError.Amount.OutOfRangeError.Code },
        { "Lunch", 10.999m, "Food", ExpenseError.Amount.DecimalPlacesError.Code },
        { "Lunch", 12.30m, "   ", ExpenseError.Category.LengthError.Code }
    };

    [Fact]
    public async Task HandleAsync_CategoryId_ShouldStoreResolvedCategoryName()
    {
        var categoryRepository = new Mock<ICategoryRepository>();
        categoryRepository.Setup(r => r.GetByIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Category>)new Category { Id = 7, Name = "Food" });
        var repository = CreateSuccessfulRepository();
        var handler = CreateHandler(repository, categoryRepository);
        var request = CreateRequest(category: null);
        request.CategoryId = 7;

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        result.Value.Category.Should().Be("Food");
        VerifyAddCalled(repository, Times.Once());
    }

    [Fact]
    public async Task HandleAsync_UnknownCategoryId_ShouldReturnNotFoundWithoutAdding()
    {
        var categoryRepository = new Mock<ICategoryRepository>();
        categoryRepository.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Category>)CategoryError.Repository.NotFound(99));
        var repository = CreateSuccessfulRepository();
        var handler = CreateHandler(repository, categoryRepository);
        var request = CreateRequest(category: null);
        request.CategoryId = 99;

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CategoryError.Repository.NotFound(99).Code);
        VerifyAddCalled(repository, Times.Never());
    }
    #endregion

    #region Tests
    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldAddAndReturnExpense()
    {
        Expense? addedExpense = null;
        var repository = CreateSuccessfulRepository(expense => addedExpense = expense);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest());

        result.IsError.Should().BeFalse();
        result.Value.Id.Should().NotBe(0);
        result.Value.Description.Should().Be("Lunch");
        result.Value.Amount.Should().Be(12.30m);
        result.Value.Category.Should().Be("Food");
        result.Value.Date.Should().Be(ExpenseDate.ToDateTime(TimeOnly.MinValue));
        VerifyAddCalled(repository, Times.Once());
        result.Value.Should().Be(ExpenseModel.FromDomain(addedExpense!));
    }

    [Fact]
    public async Task HandleAsync_NullCategory_ShouldUseDefaultCategory()
    {
        var repository = CreateSuccessfulRepository();
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest(category: null));

        result.IsError.Should().BeFalse();
        result.Value.Category.Should().Be(ExpenseDefault.Category.Default);
        VerifyAddCalled(repository, Times.Once());
    }

    [Fact]
    public async Task HandleAsync_NullDate_ShouldUseToday()
    {
        var repository = CreateSuccessfulRepository();
        var handler = CreateHandler(repository);
        var request = CreateRequest();
        request.Date = null;
        var today = DateTime.Today;

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        result.Value.Date.Should().Be(today);
        VerifyAddCalled(repository, Times.Once());
    }

    [Theory]
    [MemberData(nameof(InvalidRequestCases))]
    public async Task HandleAsync_InvalidRequest_ShouldReturnExpectedError(
        string description,
        decimal amount,
        string category,
        string expectedCode)
    {
        var repository = new Mock<IExpenseRepository>();
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest(description, amount, category));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(expectedCode);
        VerifyAddCalled(repository, Times.Never());
    }

    [Fact]
    public async Task HandleAsync_RepositoryFails_ShouldReturnRepositoryError()
    {
        var existingId = 11111111;
        ErrorOr<Expense> repositoryError = ExpenseError.Repository.AlreadyExists(existingId);
        var repository = new Mock<IExpenseRepository>();
        repository.Setup(r => r.AddAsync(It.IsAny<Expense>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(repositoryError);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Repository.AlreadyExists(existingId).Code);
        VerifyAddCalled(repository, Times.Once());
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldLogCreationSuccessOnly()
    {
        var repository = CreateSuccessfulRepository();
        var logger = new CapturingLogger<AddExpense.Handler>();
        var handler = new AddExpense.Handler(repository.Object, CreateCategoryRepository("Food", "Travel").Object, CreateBudgetRepository().Object, logger);

        var result = await handler.HandleAsync(CreateRequest());

        result.IsError.Should().BeFalse();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Expense created successfully");
    }

    [Fact]
    public async Task HandleAsync_InvalidRequest_ShouldLogCreationFailureOnly()
    {
        var repository = new Mock<IExpenseRepository>();
        var logger = new CapturingLogger<AddExpense.Handler>();
        var handler = new AddExpense.Handler(repository.Object, CreateCategoryRepository("Food", "Travel").Object, CreateBudgetRepository().Object, logger);

        var result = await handler.HandleAsync(CreateRequest(description: ""));

        result.IsError.Should().BeTrue();
        VerifyAddCalled(repository, Times.Never());
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Expense creation failed")
            .And.Contain(ExpenseError.Description.EmptyError.Code);
    }

    [Fact]
    public void ValidateRequest_ValidRequest_ShouldSucceed()
    {
        var result = AddExpense.Handler.ValidateRequest(CreateRequest());

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void ValidateRequest_NullCategoryAndDate_ShouldSucceed()
    {
        var request = CreateRequest(category: null);
        request.Date = null;

        var result = AddExpense.Handler.ValidateRequest(request);

        result.IsError.Should().BeFalse();
    }
    [Fact]
    public async Task HandleAsync_UnknownCategory_ShouldReturnNotFoundWithoutAdding()
    {
        var repository = CreateSuccessfulRepository();
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(CreateRequest(category: "Unknown"));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CategoryError.Name.NotFound("Unknown").Code);
        VerifyAddCalled(repository, Times.Never());
    }


    [Fact]
    public async Task HandleAsync_ExplicitBudgetId_ShouldAssignMatchingBudget()
    {
        var budgetRepository = new Mock<IBudgetRepository>();
        budgetRepository.Setup(r => r.GetByIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Budget>)new Budget { Id = 7, Year = 2024, Month = 6, Amount = 500m });
        Expense? addedExpense = null;
        var repository = CreateSuccessfulRepository(expense => addedExpense = expense);
        var handler = CreateHandler(repository, budgetRepository: budgetRepository);
        var request = CreateRequest();
        request.BudgetId = 7;

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        result.Value.BudgetId.Should().Be(7);
        addedExpense!.BudgetId.Should().Be(7);
        VerifyAddCalled(repository, Times.Once());
    }

    [Fact]
    public async Task HandleAsync_ExplicitBudgetIdPeriodMismatch_ShouldReturnMismatchWithoutAdding()
    {
        var budgetRepository = new Mock<IBudgetRepository>();
        budgetRepository.Setup(r => r.GetByIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<Budget>)new Budget { Id = 7, Year = 2024, Month = 7, Amount = 500m });
        var repository = CreateSuccessfulRepository();
        var handler = CreateHandler(repository, budgetRepository: budgetRepository);
        var request = CreateRequest();
        request.BudgetId = 7;

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(BudgetError.Period.Mismatch.Code);
        VerifyAddCalled(repository, Times.Never());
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