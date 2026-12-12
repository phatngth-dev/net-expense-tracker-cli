using ErrorOr;

namespace ExpenseTracker.Application.Domain.Expenses;

public interface IExpenseRepository
{
    #region Methods
    Task<ErrorOr<List<Expense>>> GetAllAsync(
        ExpenseFilter filter,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Expense>> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Expense>> AddAsync(
        Expense expense,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Updated>> UpdateAsync(
        Expense expense,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Updated>> UpdateCategoryNameAsync(
        string oldName,
        string newName,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Deleted>> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
    #endregion
}