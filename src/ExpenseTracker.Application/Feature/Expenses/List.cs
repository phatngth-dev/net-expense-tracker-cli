using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Expenses;

public static class ListExpenses
{
    #region Request
    public sealed record Request(
        string? Description = null,
        int? Month = null,
        int? Year = null,
        int? Day = null,
        string? Category = null,
        int? CategoryId = null,
        int? BudgetId = null);
    #endregion

    #region Handler
    public sealed class Handler(
        IExpenseRepository expenseRepository,
        ICategoryRepository categoryRepository,
        IBudgetRepository budgetRepository,
        ILogger<Handler> logger
        )
    {
        #region HandleAsync
        public async Task<ErrorOr<List<ExpenseModel>>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation, then fetch
            // the filtered expenses and map them to response models. Each
            // step short-circuits to errors, and the logging taps run on
            // exactly one track.
            string? resolvedCategory = null;
            var categoryResult = await ValidateRequest(request)
                .ThenAsync<Success>(async _ =>
                {
                    var resolvedResult = await ResolveCategoryAsync(
                        request.CategoryId,
                        request.Category,
                        cancellationToken);
                    if (!resolvedResult.IsError)
                    {
                        resolvedCategory = resolvedResult.Value;
                    }

                    if (resolvedResult.IsError)
                    {
                        return resolvedResult.Errors;
                    }

                    return Result.Success;
                });

            var budgetResult = await categoryResult
                .ThenAsync<Success>(async _ =>
                {
                    if (request.BudgetId is null)
                    {
                        return Result.Success;
                    }

                    var budgetExistsResult = await budgetRepository.GetByIdAsync(
                        request.BudgetId.Value,
                        cancellationToken);
                    if (budgetExistsResult.IsError)
                    {
                        return budgetExistsResult.Errors;
                    }

                    return Result.Success;
                });

            var result = await budgetResult
                .ThenAsync(_ => expenseRepository.GetAllAsync(
                    new ExpenseFilter(
                        request.Description,
                        request.Month,
                        request.Year,
                        request.Day,
                        resolvedCategory ?? request.Category,
                        request.BudgetId),
                    cancellationToken));

            return result
                .Then(expenses => expenses.Select(ExpenseModel.FromDomain).ToList())
                .ThenDo(expenses => logger.LogExpenseListSuccess(
                    request.Month,
                    request.Year,
                    request.Category,
                    expenses.Count))
                .ElseDo(errors => logger.LogExpenseListFailure(errors.FormatErrors()));
        }

        #endregion
        #region CategoryResolution
        private async Task<ErrorOr<string?>> ResolveCategoryAsync(
            int? categoryId,
            string? category,
            CancellationToken cancellationToken)
        {
            if (categoryId is null)
            {
                return category;
            }

            var categoryResult = await categoryRepository.GetByIdAsync(
                categoryId.Value,
                cancellationToken);
            if (categoryResult.IsError)
            {
                return categoryResult.Errors;
            }

            if (!string.IsNullOrWhiteSpace(category) &&
                !string.Equals(
                    categoryResult.Value.Name.Trim(),
                    category.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            {
                return CategoryError.Name.NotFound(category.Trim());
            }

            return categoryResult.Value.Name.Trim();
        }

        #endregion
        #region Validation
        public static ErrorOr<Success> ValidateRequest(Request request)
        {
            return (request.Description is null
                    ? Result.Success
                    : ExpenseValidation.ValidateDescription(request.Description))
                .Then(_ => request.Month is null
                    ? Result.Success
                    : CalendarValidation.ValidateMonth(request.Month))
                .Then(_ => request.Year is null
                    ? Result.Success
                    : CalendarValidation.ValidateYear(request.Year))
                .Then(_ => request.Day is null
                    ? Result.Success
                    : CalendarValidation.ValidateDay(request.Day))
                .Then(_ => string.IsNullOrWhiteSpace(request.Category)
                    ? Result.Success
                    : ExpenseValidation.ValidateCategory(request.Category))
                .Then(_ => request.CategoryId is null
                    ? Result.Success
                    : CategoryValidation.ValidateId(request.CategoryId.Value))
                .Then(_ => request.BudgetId is null
                    ? Result.Success
                    : BudgetValidation.ValidateId(request.BudgetId.Value));
        }
        #endregion
    }
    #endregion
}