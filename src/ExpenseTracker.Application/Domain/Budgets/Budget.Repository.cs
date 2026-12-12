using ErrorOr;

namespace ExpenseTracker.Application.Domain.Budgets;

public interface IBudgetRepository
{
    #region Methods
    Task<ErrorOr<List<Budget>>> GetBudgetsAsync(
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Budget>> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Budget?>> FindBudgetAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Budget>> SetBudgetAsync(
        Budget budget,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Deleted>> DeleteBudgetAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default);
    #endregion
}