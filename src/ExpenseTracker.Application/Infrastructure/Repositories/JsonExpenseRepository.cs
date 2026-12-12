using ErrorOr;

using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Infrastructure.Storages;

namespace ExpenseTracker.Application.Infrastructure.Repositories;

public sealed class JsonExpenseRepository(
    IExpenseTrackerStorage storage,
    StorageMode mode = StorageMode.Json) : IExpenseRepository
{
    public const string FileName = "expenses.json";

    private string FileNameForMode =>
        mode is StorageMode.Csv ? "expenses.csv" :
        mode is StorageMode.Text ? "expenses.txt" :
        FileName;

    private readonly SemaphoreSlim _gate = new(1, 1);

    #region Methods
    public async Task<ErrorOr<List<Expense>>> GetAllAsync(
        ExpenseFilter filter,
        CancellationToken cancellationToken = default)
    {
        var pathResult = storage.GetDataFilePath(fileName: FileNameForMode);
        if (pathResult.IsError)
        {
            return pathResult.Errors;
        }

        await _gate.WaitAsync(cancellationToken);
        try
        {
            var expensesResult = await LoadAsync(
                pathResult.Value,
                cancellationToken);
            if (expensesResult.IsError)
            {
                return expensesResult.Errors;
            }

            var filtered = new List<Expense>();
            foreach (var expense in expensesResult.Value)
            {
                var matchesResult = filter.Matches(expense);
                if (matchesResult.IsError)
                {
                    return matchesResult.Errors;
                }

                if (matchesResult.Value)
                {
                    filtered.Add(expense);
                }
            }

            return filtered;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<ErrorOr<Expense>> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var pathResult = storage.GetDataFilePath(fileName: FileNameForMode);
        if (pathResult.IsError)
        {
            return pathResult.Errors;
        }

        await _gate.WaitAsync(cancellationToken);
        try
        {
            var expensesResult = await LoadAsync(
                pathResult.Value,
                cancellationToken);
            if (expensesResult.IsError)
            {
                return expensesResult.Errors;
            }

            var expense = expensesResult.Value.FirstOrDefault(candidate => candidate.Id == id);
            return expense is null
                ? ExpenseError.Repository.NotFound(id)
                : expense;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<ErrorOr<Expense>> AddAsync(
        Expense expense,
        CancellationToken cancellationToken = default)
    {
        var pathResult = storage.GetDataFilePath(fileName: FileNameForMode);
        if (pathResult.IsError)
        {
            return pathResult.Errors;
        }

        await _gate.WaitAsync(cancellationToken);
        try
        {
            var expensesResult = await LoadAsync(
                pathResult.Value,
                cancellationToken);
            if (expensesResult.IsError)
            {
                return expensesResult.Errors;
            }

            if (expense.Id < 0)
            {
                return ExpenseError.Id.Invalid;
            }

            if (expense.Id == 0)
            {
                expense.Id = expensesResult.Value.Count == 0
                    ? 1
                    : expensesResult.Value.Max(candidate => candidate.Id) + 1;
            }

            if (expensesResult.Value.Any(candidate => candidate.Id == expense.Id))
            {
                return ExpenseError.Repository.AlreadyExists(expense.Id);
            }

            expensesResult.Value.Add(expense);
            var saveResult = await SaveAsync(
                pathResult.Value,
                expensesResult.Value,
                cancellationToken);
            return saveResult.IsError ? saveResult.Errors : expense;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<ErrorOr<Updated>> UpdateAsync(
        Expense expense,
        CancellationToken cancellationToken = default)
    {
        var pathResult = storage.GetDataFilePath(fileName: FileNameForMode);
        if (pathResult.IsError)
        {
            return pathResult.Errors;
        }

        await _gate.WaitAsync(cancellationToken);
        try
        {
            var expensesResult = await LoadAsync(
                pathResult.Value,
                cancellationToken);
            if (expensesResult.IsError)
            {
                return expensesResult.Errors;
            }

            var index = expensesResult.Value.FindIndex(candidate => candidate.Id == expense.Id);
            if (index < 0)
            {
                return ExpenseError.Repository.NotFound(expense.Id);
            }

            expensesResult.Value[index] = expense;
            var saveResult = await SaveAsync(
                pathResult.Value,
                expensesResult.Value,
                cancellationToken);
            return saveResult.IsError ? saveResult.Errors : Result.Updated;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<ErrorOr<Updated>> UpdateCategoryNameAsync(
        string oldName,
        string newName,
        CancellationToken cancellationToken = default)
    {
        var pathResult = storage.GetDataFilePath(fileName: FileNameForMode);
        if (pathResult.IsError)
        {
            return pathResult.Errors;
        }

        await _gate.WaitAsync(cancellationToken);
        try
        {
            var expensesResult = await LoadAsync(
                pathResult.Value,
                cancellationToken);
            if (expensesResult.IsError)
            {
                return expensesResult.Errors;
            }

            foreach (var expense in expensesResult.Value)
            {
                if (string.Equals(
                        expense.Category.Trim(),
                        oldName.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                {
                    expense.Category = newName;
                }
            }

            var saveResult = await SaveAsync(
                pathResult.Value,
                expensesResult.Value,
                cancellationToken);
            return saveResult.IsError ? saveResult.Errors : Result.Updated;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<ErrorOr<Deleted>> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var pathResult = storage.GetDataFilePath(fileName: FileNameForMode);
        if (pathResult.IsError)
        {
            return pathResult.Errors;
        }

        await _gate.WaitAsync(cancellationToken);
        try
        {
            var expensesResult = await LoadAsync(
                pathResult.Value,
                cancellationToken);
            if (expensesResult.IsError)
            {
                return expensesResult.Errors;
            }

            var expense = expensesResult.Value.FirstOrDefault(candidate => candidate.Id == id);
            if (expense is null)
            {
                return ExpenseError.Repository.NotFound(id);
            }

            expensesResult.Value.Remove(expense);
            var saveResult = await SaveAsync(
                pathResult.Value,
                expensesResult.Value,
                cancellationToken);
            return saveResult.IsError ? saveResult.Errors : Result.Deleted;
        }
        finally
        {
            _gate.Release();
        }
    }

    private Task<ErrorOr<List<Expense>>> LoadAsync(
        string path,
        CancellationToken cancellationToken) =>
        mode switch
        {
            StorageMode.Csv => CsvDataStore.LoadAsync<Expense>(path, cancellationToken),
            StorageMode.Text => CsvDataStore.LoadAsync<Expense>(
                path,
                cancellationToken,
                StorageModeResolver.GetDelimiter(mode)),
            _ => JsonDataStore.LoadAsync<Expense>(path, cancellationToken)
        };

    private Task<ErrorOr<Success>> SaveAsync(
        string path,
        IReadOnlyList<Expense> items,
        CancellationToken cancellationToken) =>
        mode switch
        {
            StorageMode.Csv => CsvDataStore.SaveAsync(path, items, cancellationToken),
            StorageMode.Text => CsvDataStore.SaveAsync(
                path,
                items,
                cancellationToken,
                StorageModeResolver.GetDelimiter(mode)),
            _ => JsonDataStore.SaveAsync(path, items, cancellationToken)
        };

    #endregion
}