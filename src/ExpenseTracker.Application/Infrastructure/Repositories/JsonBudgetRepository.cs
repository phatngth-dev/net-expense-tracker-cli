using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Infrastructure.Storages;

namespace ExpenseTracker.Application.Infrastructure.Repositories;

public sealed class JsonBudgetRepository(
    IExpenseTrackerStorage storage,
    StorageMode mode = StorageMode.Json) : IBudgetRepository
{
    public const string FileName = "budgets.json";

    private string FileNameForMode =>
        mode is StorageMode.Csv ? "budgets.csv" :
        mode is StorageMode.Text ? "budgets.txt" :
        FileName;

    private readonly SemaphoreSlim _gate = new(1, 1);

    #region Methods
    public async Task<ErrorOr<List<Budget>>> GetBudgetsAsync(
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
            return await LoadAsync(pathResult.Value, cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<ErrorOr<Budget>> GetByIdAsync(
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
            var budgetsResult = await LoadAsync(
                pathResult.Value,
                cancellationToken);
            if (budgetsResult.IsError)
            {
                return budgetsResult.Errors;
            }

            var budget = budgetsResult.Value.FirstOrDefault(candidate => candidate.Id == id);
            return budget is null
                ? BudgetError.Repository.NotFoundById(id)
                : budget;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<ErrorOr<Budget?>> FindBudgetAsync(
        int year,
        int month,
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
            var budgetsResult = await LoadAsync(
                pathResult.Value,
                cancellationToken);
            if (budgetsResult.IsError)
            {
                return budgetsResult.Errors;
            }

            Budget? budget = budgetsResult.Value.FirstOrDefault(
                candidate => candidate.Year == year && candidate.Month == month);
            return budget;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<ErrorOr<Budget>> SetBudgetAsync(
        Budget budget,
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
            var budgetsResult = await LoadAsync(
                pathResult.Value,
                cancellationToken);
            if (budgetsResult.IsError)
            {
                return budgetsResult.Errors;
            }

            if (budget.Id < 0)
            {
                return BudgetError.Id.Invalid;
            }

            var index = budgetsResult.Value.FindIndex(
                candidate => candidate.Year == budget.Year && candidate.Month == budget.Month);
            var existingByPeriod = index >= 0 ? budgetsResult.Value[index] : null;
            if (budget.Id == 0)
            {
                budget.Id = existingByPeriod?.Id ??
                    (budgetsResult.Value.Count == 0
                        ? 1
                        : budgetsResult.Value.Max(candidate => candidate.Id) + 1);
            }
            else if (existingByPeriod is not null && existingByPeriod.Id != budget.Id)
            {
                return BudgetError.Repository.AlreadyExists(existingByPeriod.Id);
            }
            else if (existingByPeriod is null &&
                     budgetsResult.Value.Any(candidate => candidate.Id == budget.Id))
            {
                return BudgetError.Repository.AlreadyExists(budget.Id);
            }
            if (index >= 0)
            {
                budgetsResult.Value[index] = budget;
            }
            else
            {
                budgetsResult.Value.Add(budget);
            }

            var saveResult = await SaveAsync(
                pathResult.Value,
                budgetsResult.Value,
                cancellationToken);
            return saveResult.IsError ? saveResult.Errors : budget;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<ErrorOr<Deleted>> DeleteBudgetAsync(
        int year,
        int month,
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
            var budgetsResult = await LoadAsync(
                pathResult.Value,
                cancellationToken);
            if (budgetsResult.IsError)
            {
                return budgetsResult.Errors;
            }

            var budget = budgetsResult.Value.FirstOrDefault(
                candidate => candidate.Year == year && candidate.Month == month);
            if (budget is null)
            {
                return BudgetError.Repository.NotFound(year, month);
            }

            budgetsResult.Value.Remove(budget);
            var saveResult = await SaveAsync(
                pathResult.Value,
                budgetsResult.Value,
                cancellationToken);
            return saveResult.IsError ? saveResult.Errors : Result.Deleted;
        }
        finally
        {
            _gate.Release();
        }
    }

    private Task<ErrorOr<List<Budget>>> LoadAsync(
        string path,
        CancellationToken cancellationToken) =>
        mode switch
        {
            StorageMode.Csv => CsvDataStore.LoadAsync<Budget>(path, cancellationToken),
            StorageMode.Text => CsvDataStore.LoadAsync<Budget>(
                path,
                cancellationToken,
                StorageModeResolver.GetDelimiter(mode)),
            _ => JsonDataStore.LoadAsync<Budget>(path, cancellationToken)
        };

    private Task<ErrorOr<Success>> SaveAsync(
        string path,
        IReadOnlyList<Budget> items,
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