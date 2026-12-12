using ErrorOr;

namespace ExpenseTracker.Application.Domain.Expenses;

public interface IExpenseRepository
{
    #region Methods
    Task<ErrorOr<List<Expense>>> GetAllAsync(
        ExpenseFilter filter,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Expense>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Expense>> AddAsync(
        Expense expense,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Updated>> UpdateAsync(
        Expense expense,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Deleted>> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
    #endregion
}
