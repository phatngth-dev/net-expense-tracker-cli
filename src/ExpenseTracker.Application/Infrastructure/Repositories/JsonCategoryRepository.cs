using ErrorOr;

using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Infrastructure.Storages;

namespace ExpenseTracker.Application.Infrastructure.Repositories;

public sealed class JsonCategoryRepository(
    IExpenseTrackerStorage storage,
    StorageMode mode = StorageMode.Json) : ICategoryRepository
{
    public const string FileName = "categories.json";

    private string FileNameForMode =>
        mode is StorageMode.Csv ? "categories.csv" :
        mode is StorageMode.Text ? "categories.txt" :
        FileName;

    private readonly SemaphoreSlim _gate = new(1, 1);

    #region Methods
    public async Task<ErrorOr<List<Category>>> GetAllAsync(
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

    public async Task<ErrorOr<Category>> GetByIdAsync(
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
            var categoriesResult = await LoadAsync(
                pathResult.Value,
                cancellationToken);
            if (categoriesResult.IsError)
            {
                return categoriesResult.Errors;
            }

            var category = categoriesResult.Value.FirstOrDefault(candidate => candidate.Id == id);
            return category is null
                ? CategoryError.Repository.NotFound(id)
                : category;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<ErrorOr<Category>> AddAsync(
        Category category,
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
            var categoriesResult = await LoadAsync(
                pathResult.Value,
                cancellationToken);
            if (categoriesResult.IsError)
            {
                return categoriesResult.Errors;
            }

            if (category.Id < 0)
            {
                return CategoryError.Id.Invalid;
            }

            if (category.Id == 0)
            {
                category.Id = categoriesResult.Value.Count == 0
                    ? 1
                    : categoriesResult.Value.Max(candidate => candidate.Id) + 1;
            }

            var duplicate = categoriesResult.Value.FirstOrDefault(candidate =>
                candidate.Id == category.Id || NamesEqual(candidate.Name, category.Name));
            if (duplicate is not null)
            {
                return CategoryError.Repository.AlreadyExists(duplicate.Id);
            }

            categoriesResult.Value.Add(category);
            var saveResult = await SaveAsync(
                pathResult.Value,
                categoriesResult.Value,
                cancellationToken);
            return saveResult.IsError ? saveResult.Errors : category;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<ErrorOr<Updated>> UpdateAsync(
        Category category,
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
            var categoriesResult = await LoadAsync(
                pathResult.Value,
                cancellationToken);
            if (categoriesResult.IsError)
            {
                return categoriesResult.Errors;
            }

            var index = categoriesResult.Value.FindIndex(candidate => candidate.Id == category.Id);
            if (index < 0)
            {
                return CategoryError.Repository.NotFound(category.Id);
            }

            var duplicate = categoriesResult.Value.FirstOrDefault(candidate =>
                candidate.Id != category.Id && NamesEqual(candidate.Name, category.Name));
            if (duplicate is not null)
            {
                return CategoryError.Repository.AlreadyExists(duplicate.Id);
            }

            categoriesResult.Value[index] = category;
            var saveResult = await SaveAsync(
                pathResult.Value,
                categoriesResult.Value,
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
            var categoriesResult = await LoadAsync(
                pathResult.Value,
                cancellationToken);
            if (categoriesResult.IsError)
            {
                return categoriesResult.Errors;
            }

            var category = categoriesResult.Value.FirstOrDefault(candidate => candidate.Id == id);
            if (category is null)
            {
                return CategoryError.Repository.NotFound(id);
            }

            categoriesResult.Value.Remove(category);
            var saveResult = await SaveAsync(
                pathResult.Value,
                categoriesResult.Value,
                cancellationToken);
            return saveResult.IsError ? saveResult.Errors : Result.Deleted;
        }
        finally
        {
            _gate.Release();
        }
    }

    private static bool NamesEqual(string left, string right) =>
        string.Equals(left.Trim(), right.Trim(), StringComparison.OrdinalIgnoreCase);

    private Task<ErrorOr<List<Category>>> LoadAsync(
        string path,
        CancellationToken cancellationToken) =>
        mode switch
        {
            StorageMode.Csv => CsvDataStore.LoadAsync<Category>(path, cancellationToken),
            StorageMode.Text => CsvDataStore.LoadAsync<Category>(
                path,
                cancellationToken,
                StorageModeResolver.GetDelimiter(mode)),
            _ => JsonDataStore.LoadAsync<Category>(path, cancellationToken)
        };

    private Task<ErrorOr<Success>> SaveAsync(
        string path,
        IReadOnlyList<Category> items,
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