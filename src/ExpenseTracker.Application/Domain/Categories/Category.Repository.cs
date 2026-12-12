using ErrorOr;

namespace ExpenseTracker.Application.Domain.Categories;

public interface ICategoryRepository
{
    #region Methods
    Task<ErrorOr<List<Category>>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Category>> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Category>> AddAsync(
        Category category,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Updated>> UpdateAsync(
        Category category,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Deleted>> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
    #endregion
}