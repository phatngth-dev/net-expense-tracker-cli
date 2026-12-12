using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Expenses;

public static class AddExpense
{
    #region Request
    public sealed class Request
    {
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string? Category { get; set; }
        public int? CategoryId { get; set; }
        public int? BudgetId { get; set; }
        public DateOnly? Date { get; set; }
    }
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
        public async Task<ErrorOr<ExpenseModel>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation, an explicit
            // category must exist in the category registry, ExpenseMethod
            // is business logic only, then persist and map to the response
            // model. Then/ThenAsync short-circuit to errors, and the
            // logging taps run on exactly one track.
            string? resolvedCategory = null;
            var categoryResult = await ValidateRequest(request)
                .ThenAsync<Success>(async _ =>
                {
                    var resolvedResult = await ResolveCategoryAsync(request, cancellationToken);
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

            var expenseDate = request.Date?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today;
            int? resolvedBudgetId = null;
            var budgetResult = await categoryResult
                .ThenAsync<Success>(async _ =>
                {
                    var resolvedResult = await ResolveBudgetAsync(
                        request.BudgetId,
                        expenseDate,
                        cancellationToken);
                    if (!resolvedResult.IsError)
                    {
                        resolvedBudgetId = resolvedResult.Value;
                    }

                    if (resolvedResult.IsError)
                    {
                        return resolvedResult.Errors;
                    }

                    return Result.Success;
                });

            var addedResult = await budgetResult
                .Then(_ => ExpenseMethod.Add(
                    0,
                    request.Description,
                    request.Amount,
                    expenseDate,
                    resolvedCategory ?? ExpenseDefault.Category.Default,
                    resolvedBudgetId))
                .ThenAsync(expense => expenseRepository.AddAsync(expense, cancellationToken));

            return addedResult
                .Then(ExpenseModel.FromDomain)
                .ThenDo(expense => logger.LogExpenseCreationSuccess(expense.Id, expense.Amount))
                .ElseDo(errors => logger.LogExpenseCreationFailure(errors.FormatErrors()));
        }

        #endregion
        #region CategoryResolution
        private async Task<ErrorOr<string?>> ResolveCategoryAsync(
            Request request,
            CancellationToken cancellationToken)
        {
            if (request.CategoryId is { } categoryId)
            {
                var categoryResult = await categoryRepository.GetByIdAsync(
                    categoryId,
                    cancellationToken);
                if (categoryResult.IsError)
                {
                    return categoryResult.Errors;
                }

                var resolvedName = categoryResult.Value.Name.Trim();
                if (!string.IsNullOrWhiteSpace(request.Category) &&
                    !string.Equals(resolvedName, request.Category.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return CategoryError.Name.NotFound(request.Category.Trim());
                }

                return resolvedName;
            }

            if (string.IsNullOrWhiteSpace(request.Category))
            {
                return (string?)null;
            }

            var categoriesResult = await categoryRepository.GetAllAsync(cancellationToken);
            if (categoriesResult.IsError)
            {
                return categoriesResult.Errors;
            }

            return categoriesResult.Value.Any(registered =>
                    string.Equals(
                        registered.Name.Trim(),
                        request.Category.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                ? request.Category
                : CategoryError.Name.NotFound(request.Category.Trim());
        }

        #endregion
        #region BudgetAssignment
        private async Task<ErrorOr<int?>> ResolveBudgetAsync(
                    int? budgetId,
                    DateTime expenseDate,
                    CancellationToken cancellationToken)
        {
            if (budgetId is null)
            {
                return await AutoAssignBudgetAsync(expenseDate, cancellationToken);
            }

            var budgetResult = await budgetRepository.GetByIdAsync(
                budgetId.Value,
                cancellationToken);
            if (budgetResult.IsError)
            {
                return budgetResult.Errors;
            }

            return budgetResult.Value.Year == expenseDate.Year &&
                   budgetResult.Value.Month == expenseDate.Month
                ? budgetResult.Value.Id
                : BudgetError.Period.Mismatch;
        }

        private async Task<ErrorOr<int?>> AutoAssignBudgetAsync(
            DateTime expenseDate,
            CancellationToken cancellationToken)
        {
            var findResult = await budgetRepository.FindBudgetAsync(
                expenseDate.Year,
                expenseDate.Month,
                cancellationToken);
            if (findResult.IsError)
            {
                return findResult.Errors;
            }

            return findResult.Value?.Id;
        }

        #endregion
        #region Validation
        public static ErrorOr<Success> ValidateRequest(Request request)
        {
            return ExpenseValidation.ValidateDescription(request.Description)
                .Then(_ => ExpenseValidation.ValidateAmount(request.Amount))
                .Then(_ => request.Category is null
                    ? Result.Success
                    : ExpenseValidation.ValidateCategory(request.Category))
                .Then(_ => request.CategoryId is null
                    ? Result.Success
                    : CategoryValidation.ValidateId(request.CategoryId.Value))
                .Then(_ => request.BudgetId is null
                    ? Result.Success
                    : BudgetValidation.ValidateId(request.BudgetId.Value))
                .Then(_ => request.Date is null
                    ? Result.Success
                    : CalendarValidation.ValidateDate(request.Date));
        }
        #endregion
    }
    #endregion
}