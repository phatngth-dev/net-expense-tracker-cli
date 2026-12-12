using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Expenses;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Expenses;

public sealed class AddExpenseSpec
{
    private static readonly DateOnly ExpenseDate = new(2024, 6, 15);

    private static AddExpense.Handler CreateHandler(Mock<IExpenseRepository> repository) =>
        new(repository.Object, NullLogger<AddExpense.Handler>.Instance);

    private static Mock<IExpenseRepository> CreateSuccessfulRepository(
        Action<Expense>? onAdd = null)
    {
        var repository = new Mock<IExpenseRepository>();
        repository.Setup(r => r.AddAsync(It.IsAny<Expense>(), It.IsAny<CancellationToken>()))
            .Callback<Expense, CancellationToken>(
                (expense, _) => onAdd?.Invoke(expense))
            .Returns((Expense expense, CancellationToken _) =>
                Task.FromResult<ErrorOr<Expense>>(expense));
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
        result.Value.Id.Should().NotBe(Guid.Empty);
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
        var existingId = Guid.Parse("11111111-1111-1111-1111-111111111111");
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
        var handler = new AddExpense.Handler(repository.Object, logger);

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
        var handler = new AddExpense.Handler(repository.Object, logger);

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
