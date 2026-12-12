using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Expenses;
using ExpenseTracker.Application.Feature.Exports;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

namespace ExpenseTracker.Unit.Test.Feature.Exports;

public sealed class ExportExpensesSpec : IDisposable
{
    private readonly string _tempDirectory =
        Path.Combine(Path.GetTempPath(), $"expense-tracker-export-{42:N}");

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_tempDirectory))
            {
                Directory.Delete(_tempDirectory, recursive: true);
            }
        }
        catch (IOException)
        {
            // Best-effort cleanup of the temporary export directory.
        }
    }

    private static Expense CreateExpense(
        string description = "Lunch",
        decimal amount = 12.30m,
        string category = "Food") => new()
        {
            Id = 42,
            Description = description,
            Amount = amount,
            Date = new DateTime(2024, 6, 15),
            Category = category,
            CreatedAt = new DateTime(2024, 6, 15, 13, 0, 0),
            UpdatedAt = new DateTime(2024, 6, 16, 9, 30, 0)
        };

    private static ExportExpenses.Handler CreateHandler(
        Mock<IExpenseRepository> repository,
        Mock<ICategoryRepository>? categoryRepository = null,
        Mock<IBudgetRepository>? budgetRepository = null) =>
        new(
            repository.Object,
            (categoryRepository ?? CreateCategoryRepository("Food")).Object,
            (budgetRepository ?? CreateBudgetRepository()).Object,
            NullLogger<ExportExpenses.Handler>.Instance);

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

    private string OutputPath(string fileName) => Path.Combine(_tempDirectory, fileName);

    private static string Sha256Hex(string content) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(content))).ToLowerInvariant();

    #region Tests
    [Fact]
    public async Task HandleAsync_SingleCsv_ShouldWriteFileWithAudit()
    {
        var expenses = new List<Expense> { CreateExpense() };
        var repository = CreateRepositoryWithExpenses(expenses);
        var handler = CreateHandler(repository);
        var output = OutputPath("expenses.csv");
        var request = new ExportExpenses.Request(Output: output);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        result.Value.Count.Should().Be(1);
        result.Value.Format.Should().Be(ExportFormat.Csv);
        result.Value.Mode.Should().Be(ExportMode.Single);
        result.Value.Files.Should().ContainSingle();
        var file = result.Value.Files[0];
        file.Path.Should().Be(Path.GetFullPath(output));
        file.Category.Should().BeNull();
        file.Count.Should().Be(1);
        var content = await File.ReadAllTextAsync(output);
        content.Should().Contain("Id,Description,Amount,Date,Category,CreatedAt,UpdatedAt");
        content.Should().Contain("Lunch,12.30,2024-06-15,Food");
        file.SizeBytes.Should().Be(new FileInfo(output).Length);
        file.Sha256.Should().Be(Sha256Hex(content));
    }

    [Fact]
    public async Task HandleAsync_SingleCsvEmpty_ShouldWriteHeaderOnlyFile()
    {
        var repository = CreateRepositoryWithExpenses([]);
        var handler = CreateHandler(repository);
        var output = OutputPath("expenses.csv");

        var result = await handler.HandleAsync(new ExportExpenses.Request(Output: output));

        result.IsError.Should().BeFalse();
        result.Value.Count.Should().Be(0);
        (await File.ReadAllTextAsync(output))
            .Should().Be("Id,Description,Amount,Date,Category,CreatedAt,UpdatedAt");
    }

    [Fact]
    public async Task HandleAsync_SingleCsvEscaping_ShouldQuoteCommaAndQuoteFields()
    {
        var repository = CreateRepositoryWithExpenses(
            [CreateExpense(description: "Lunch, \"special\"")]);
        var handler = CreateHandler(repository);
        var output = OutputPath("expenses.csv");

        var result = await handler.HandleAsync(new ExportExpenses.Request(Output: output));

        result.IsError.Should().BeFalse();
        (await File.ReadAllTextAsync(output)).Should().Contain("\"Lunch, \"\"special\"\"\"");
    }

    [Fact]
    public async Task HandleAsync_SingleJson_ShouldWriteJsonModels()
    {
        var expense = CreateExpense();
        var repository = CreateRepositoryWithExpenses([expense]);
        var handler = CreateHandler(repository);
        var output = OutputPath("expenses.json");
        var request = new ExportExpenses.Request(Format: ExportFormat.Json, Output: output);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        result.Value.Format.Should().Be(ExportFormat.Json);
        var models = JsonSerializer.Deserialize<List<ExpenseModel>>(
            await File.ReadAllTextAsync(output));
        models.Should().ContainSingle()
            .Which.Description.Should().Be(expense.Description);
        result.Value.Files[0].Sha256.Should().Be(
            Sha256Hex(await File.ReadAllTextAsync(output)));
    }

    [Fact]
    public async Task HandleAsync_SingleText_ShouldWritePipeDelimitedFile()
    {
        var repository = CreateRepositoryWithExpenses([CreateExpense()]);
        var handler = CreateHandler(repository);
        var output = OutputPath("expenses.txt");
        var request = new ExportExpenses.Request(Format: ExportFormat.Text, Output: output);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        result.Value.Format.Should().Be(ExportFormat.Text);
        var content = await File.ReadAllTextAsync(output);
        content.Should().Contain("Id|Description|Amount|Date|Category|CreatedAt|UpdatedAt");
        content.Should().Contain("|Lunch|12.30|");
    }

    [Fact]
    public async Task HandleAsync_MultipleCsv_ShouldWriteOneAuditedFilePerCategory()
    {
        var repository = CreateRepositoryWithExpenses(
        [
            CreateExpense(category: "Food"),
            CreateExpense(description: "Taxi", amount: 20m, category: "Travel"),
            CreateExpense(description: "Coffee", amount: 3m, category: "food")
        ]);
        var handler = CreateHandler(repository);
        var outputDirectory = OutputPath("by-category");
        var request = new ExportExpenses.Request(Mode: ExportMode.Multiple, Output: outputDirectory);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeFalse();
        result.Value.Count.Should().Be(3);
        result.Value.Mode.Should().Be(ExportMode.Multiple);
        result.Value.Files.Should().HaveCount(2);
        result.Value.Files.Select(file => file.Category).Should().Equal("Food", "Travel");
        result.Value.Files[0].Count.Should().Be(2);
        result.Value.Files[1].Count.Should().Be(1);
        File.Exists(Path.Combine(outputDirectory, "Food.csv")).Should().BeTrue();
        File.Exists(Path.Combine(outputDirectory, "Travel.csv")).Should().BeTrue();
        foreach (var file in result.Value.Files)
        {
            file.Sha256.Should().Be(Sha256Hex(await File.ReadAllTextAsync(file.Path)));
            file.SizeBytes.Should().Be(new FileInfo(file.Path).Length);
        }
    }

    [Fact]
    public async Task HandleAsync_InvalidMonth_ShouldReturnExpectedErrorWithoutWritingFiles()
    {
        var repository = new Mock<IExpenseRepository>();
        var handler = CreateHandler(repository);
        var output = OutputPath("expenses.csv");
        var request = new ExportExpenses.Request(Month: 13, Output: output);

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Month.Invalid.Code);
        File.Exists(output).Should().BeFalse();
        repository.Verify(
            r => r.GetAllAsync(It.IsAny<ExpenseFilter>(), It.IsAny<CancellationToken>()),
            Times.Never());
    }

    [Fact]
    public async Task HandleAsync_RepositoryFails_ShouldReturnRepositoryError()
    {
        var repository = new Mock<IExpenseRepository>();
        var repositoryError = ExpenseError.Repository.NotFound(0);
        repository.Setup(r => r.GetAllAsync(It.IsAny<ExpenseFilter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ErrorOr<List<Expense>>)repositoryError);
        var handler = CreateHandler(repository);

        var result = await handler.HandleAsync(new ExportExpenses.Request(Output: OutputPath("expenses.csv")));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(repositoryError.Code);
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldLogExportSuccessOnly()
    {
        var repository = CreateRepositoryWithExpenses([CreateExpense()]);
        var logger = new CapturingLogger<ExportExpenses.Handler>();
        var handler = new ExportExpenses.Handler(repository.Object, CreateCategoryRepository("Food").Object, CreateBudgetRepository().Object, logger);

        var result = await handler.HandleAsync(new ExportExpenses.Request(Output: OutputPath("expenses.csv")));

        result.IsError.Should().BeFalse();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Expense export completed");
    }

    [Fact]
    public async Task HandleAsync_InvalidRequest_ShouldLogExportFailureOnly()
    {
        var repository = new Mock<IExpenseRepository>();
        var logger = new CapturingLogger<ExportExpenses.Handler>();
        var handler = new ExportExpenses.Handler(repository.Object, CreateCategoryRepository("Food").Object, CreateBudgetRepository().Object, logger);
        var request = new ExportExpenses.Request(Month: 13, Output: OutputPath("expenses.csv"));

        var result = await handler.HandleAsync(request);

        result.IsError.Should().BeTrue();
        logger.Messages.Should().ContainSingle()
            .Which.Should().Contain("Expense export failed")
            .And.Contain(CalendarError.Month.Invalid.Code);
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
        var output = OutputPath("expenses.csv");
        var request = new ExportExpenses.Request(CategoryId: 7, Output: output);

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
        var output = OutputPath("expenses.csv");
        var request = new ExportExpenses.Request(BudgetId: 7, Output: output);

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