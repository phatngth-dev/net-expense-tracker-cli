using ErrorOr;

using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Categories;

public static class DeleteCategory
{
    #region Request
    public sealed class Request
    {
        public int Id { get; set; }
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
        public async Task<ErrorOr<Deleted>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation, then fetch
            // the category and refuse the delete while expenses still use
            // its name. CategoryMethod.Delete is business logic only.
            // Then/ThenAsync short-circuit to errors, and the logging
            // taps run on exactly one track.
            var existingResult = await ValidateRequest(request)
                .ThenAsync(_ => categoryRepository.GetByIdAsync(request.Id, cancellationToken));

            var result = await existingResult
                .ThenAsync(category => ValidateCategoryNotInUseAsync(category, cancellationToken))
                .Then(_ => CategoryMethod.Delete(request.Id))
                .ThenAsync(_ => categoryRepository.DeleteAsync(request.Id, cancellationToken));

            return result
                .ThenDo(_ => logger.LogCategoryDeleteSuccess(request.Id))
                .ElseDo(errors => logger.LogCategoryDeleteFailure(request.Id, errors.FormatErrors()));
        }

        #endregion
        #region InUseCheck
        private async Task<ErrorOr<Category>> ValidateCategoryNotInUseAsync(
            Category category,
            CancellationToken cancellationToken)
        {
            var expensesResult = await expenseRepository.GetAllAsync(
                new ExpenseFilter(Category: category.Name),
                cancellationToken);
            if (expensesResult.IsError)
            {
                return expensesResult.Errors;
            }

            return expensesResult.Value.Count == 0
                ? category
                : CategoryError.Repository.InUse(category.Name);
        }

        #endregion
        #region Validation
        public static ErrorOr<Success> ValidateRequest(Request request) =>
            CategoryValidation.ValidateId(request.Id);
        #endregion
    }
    #endregion
}