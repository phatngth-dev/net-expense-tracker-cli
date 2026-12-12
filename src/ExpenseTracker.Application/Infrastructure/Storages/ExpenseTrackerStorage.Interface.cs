using ErrorOr;

namespace ExpenseTracker.Application.Infrastructure.Storages;

public interface IExpenseTrackerStorage
{
    ErrorOr<string> GetDataFilePath(string? pathEnv = null, string? fileName = null);
}