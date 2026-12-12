using ErrorOr;

using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Categories;

public static class UpdateCategory
{
    #region Request
    public sealed class Request
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
    #endregion

    #region Handler
    public sealed class Handler(
        ICategoryRepository categoryRepository,
        IExpenseRepository expenseRepository,
        ILogger<Handler> logger
        )
    {
        #region HandleAsync
        public async Task<ErrorOr<Updated>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation, then fetch
            // the category, merge the provided name onto it, persist it,
            // and cascade the rename to expenses still carrying the old
            // category name. Each step short-circuits to errors, and the
            // logging taps run on exactly one track.
            var existingResult = await ValidateRequest(request)
                .ThenAsync(_ => categoryRepository.GetByIdAsync(request.Id, cancellationToken));

            var existingName = string.Empty;
            var result = await existingResult
                .ThenDo(category => existingName = category.Name)
                .Then(category => ApplyUpdate(category, request))
                .ThenAsync(category => categoryRepository.UpdateAsync(category, cancellationToken))
                .ThenAsync(_ => RenameExpensesAsync(existingName, request.Name, cancellationToken));

            return result
                .ThenDo(_ => logger.LogCategoryUpdateSuccess(request.Id))
                .ElseDo(errors => logger.LogCategoryUpdateFailure(request.Id, errors.FormatErrors()));
        }

        private async Task<ErrorOr<Updated>> RenameExpensesAsync(
            string oldName,
            string? newName,
            CancellationToken cancellationToken)
        {
            if (newName is null ||
                string.Equals(oldName.Trim(), newName.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return Result.Updated;
            }

            return await expenseRepository.UpdateCategoryNameAsync(
                oldName.Trim(),
                newName.Trim(),
                cancellationToken);
        }

        #endregion
        #region Validation
        public static ErrorOr<Success> ValidateRequest(Request request)
        {
            return CategoryValidation.ValidateId(request.Id)
                .Then(_ => request.Name is null
                    ? CategoryError.Update.NoFieldsError
                    : CategoryValidation.ValidateName(request.Name));
        }

        #endregion
        #region ApplyUpdate
        private static ErrorOr<Category> ApplyUpdate(Category existing, Request request)
        {
            var updated = CategoryMethod.Update(
                existing.Id,
                (request.Name ?? existing.Name).Trim());

            updated.Value.CreatedAt = existing.CreatedAt;
            return updated;
        }
        #endregion
    }
    #endregion
}