using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Expenses;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Expenses;

public sealed class ExportExpensesSpec
{
    private static readonly Guid ExpenseId = Guid.Parse("55555555-5555-5555-5555-555555555555");

    private static Expense CreateExpense(
        string description = "Lunch",
        decimal amount = 12.30m,
        string category = "Food") => new()
        {
            Id = ExpenseId,
            Description = description,
            Amount = amount,
            Date = new DateTime(2024, 6, 15),
            Category = category,
            CreatedAt = new DateTime(2024, 6, 15, 13, 0, 0),
            UpdatedAt = new DateTime(2024, 6, 16, 9, 30, 0)
        };

    private static ExportExpenses.Handler CreateHandler(Mock<IExpenseRepository> repository) =>
        new(repository.Object, NullLogger<ExportExpenses.Handler>.Instance);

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

    #region Tests
    [Fact]
    public async Task HandleAsync_ValidFilter_ShouldExportCsvContent()
    {
        ExpenseFilter? capturedFilter = null;
        var repository = CreateRepositoryWithExpenses(
            [CreateExpense(), CreateExpense(description: "Taxi", amount: 20m, category: "Travel")],
            filter => capturedFilter = filter);
        var handler = CreateHandler(repository);
        var request = new ExportExpenses.Request(Description: "Lunch", Month: 6, Year: 2024);

        var result = await handler.HandleAsync(request);

        var expected = string.Join(
            Environment.NewLine,
            "Id,Description,Amount,Date,Category,CreatedAt,UpdatedAt",
            $"{ExpenseId},Lunch,12.30,2024-06-15,Food,2024-06-15T13:00:00,2024-06-16T09:30:00",
            $"{ExpenseId},Taxi,20.00,2024-06-15,Travel,2024-06-15T13:00:00,2024-06-16T09:30:00");
        result.IsError.Should().BeFalse();
        result.Value.Content.Should().Be(expected);
        result.Value.Count.Should().Be(2);
        capturedFilter.Should().Be(new ExpenseFilter(Description: "Lunch", Month: 6, Year: 2024));
        repository.Verify(
            r => r.GetAllAsync(It.IsAny<ExpenseFilter>(), It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task HandleAsync_NoExpenses_ShouldExportHeaderOnly()
    {
        var repository = CreateRepositoryWithExpenses([]);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(new ExportExpenses.Request());

        result.IsError.Should().BeFalse();
        result.Value.Content.Should().Be("Id,Description,Amount,Date,Category,CreatedAt,UpdatedAt");
        result.Value.Count.Should().Be(0);
    }

    [Fact]
    public async Task HandleAsync_FieldWithCommaAndQuote_ShouldEscapeCsvField()
    {
        var repository = CreateRepositoryWithExpenses(
            [CreateExpense(description: "Lunch, \"special\"")]);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(new ExportExpenses.Request());

        result.IsError.Should().BeFalse();
        result.Value.Content.Should().Contain("\"Lunch, \"\"special\"\"\"");
    }

    [Fact]
    public async Task HandleAsync_InvalidFilterMonth_ShouldReturnExpectedErrorWithoutFetching()
    {
        var repository = new Mock<IExpenseRepository>();
        var handler = CreateHandler(repository);
        var request = new ExportExpenses.Request(Month: 13);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Month.Invalid.Code);
        repository.Verify(
            r => r.GetAllAsync(It.IsAny<ExpenseFilter>(), It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task HandleAsync_RepositoryFails_ShouldReturnRepositoryError()
    {
        var repository = new Mock<IExpenseRepository>();
        var repositoryError = ExpenseError.Repository.NotFound(Guid.Empty);
        repository.Setup(r => r.GetAllAsync(It.IsAny<ExpenseFilter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<List<Expense>>)repositoryError);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(new ExportExpenses.Request());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(repositoryError.Code);
        repository.Verify(
            r => r.GetAllAsync(It.IsAny<ExpenseFilter>(), It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task HandleAsync_ValidFilter_ShouldLogExportSuccessOnly()
    {
        var repository = CreateRepositoryWithExpenses([CreateExpense()]);
        var logger = new CapturingLogger<ExportExpenses.Handler>();
        var handler = new ExportExpenses.Handler(repository.Object, logger);

        var result = await handler.HandleAsync(new ExportExpenses.Request());

        result.IsError.Should().BeFalse();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Expense export completed");
    }

    [Fact]
    public async Task HandleAsync_InvalidFilter_ShouldLogExportFailureOnly()
    {
        var repository = new Mock<IExpenseRepository>();
        var logger = new CapturingLogger<ExportExpenses.Handler>();
        var handler = new ExportExpenses.Handler(repository.Object, logger);
        var request = new ExportExpenses.Request(Month: 13);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        repository.Verify(
            r => r.GetAllAsync(It.IsAny<ExpenseFilter>(), It.IsAny<CancellationToken>()),
            Times.Never());
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Expense export failed")
            .And.Contain(CalendarError.Month.Invalid.Code);
    }

    [Fact]
    public void ValidateRequest_AllNullCriteria_ShouldSucceed()
    {
        var result = ExportExpenses.Handler.ValidateRequest(
            new ExportExpenses.Request());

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
