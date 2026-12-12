using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Expenses;

public static class UpdateExpense
{
    #region Request
    public sealed class Request
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public decimal? Amount { get; set; }
        public DateOnly? Date { get; set; }
        public string? Category { get; set; }
        public int? CategoryId { get; set; }
        public int? BudgetId { get; set; }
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
        public async Task<ErrorOr<Updated>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation, then fetch,
            // verify an explicitly provided category exists, merge onto
            // the existing expense (business logic in ExpenseMethod), and
            // persist. Each step short-circuits to errors, and the logging
            // taps run on exactly one track.
            var existingResult = await ValidateRequest(request)
                .ThenAsync(_ => expenseRepository.GetByIdAsync(request.Id, cancellationToken));

            var validatedResult = await existingResult
                .ThenAsync(expense => ValidateCategoryExistsAsync(
                    expense,
                    request,
                    cancellationToken));

            int? resolvedBudgetId = null;
            var budgetResult = await validatedResult
                .ThenAsync<Expense>(async expense =>
                {
                    var resolvedResult = await ResolveBudgetAsync(
                        expense,
                        request,
                        cancellationToken);
                    if (!resolvedResult.IsError)
                    {
                        resolvedBudgetId = resolvedResult.Value;
                    }

                    if (resolvedResult.IsError)
                    {
                        return resolvedResult.Errors;
                    }

                    return expense;
                });

            var result = await budgetResult
                .Then(expense => ApplyUpdate(expense, request, resolvedBudgetId))
                .ThenAsync(expense => expenseRepository.UpdateAsync(expense, cancellationToken));

            return result
                .ThenDo(_ => logger.LogExpenseUpdateSuccess(request.Id))
                .ElseDo(errors => logger.LogExpenseUpdateFailure(request.Id, errors.FormatErrors()));
        }

        #endregion
        #region CategoryResolution
        private async Task<ErrorOr<Expense>> ValidateCategoryExistsAsync(
            Expense existing,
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

                if (!string.IsNullOrWhiteSpace(request.Category) &&
                    !string.Equals(
                        categoryResult.Value.Name.Trim(),
                        request.Category.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                {
                    return CategoryError.Name.NotFound(request.Category.Trim());
                }

                request.Category = categoryResult.Value.Name.Trim();
                return existing;
            }

            if (string.IsNullOrWhiteSpace(request.Category))
            {
                return existing;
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
                ? existing
                : CategoryError.Name.NotFound(request.Category.Trim());
        }

        #endregion
        #region BudgetAssignment
        private async Task<ErrorOr<int?>> ResolveBudgetAsync(
            Expense existing,
            Request request,
            CancellationToken cancellationToken)
        {
            var resultingDate = request.Date?.ToDateTime(TimeOnly.MinValue) ?? existing.Date;
            if (request.BudgetId is { } budgetId)
            {
                if (budgetId == 0)
                {
                    return await AutoAssignBudgetAsync(resultingDate, cancellationToken);
                }

                var budgetResult = await budgetRepository.GetByIdAsync(
                    budgetId,
                    cancellationToken);
                if (budgetResult.IsError)
                {
                    return budgetResult.Errors;
                }

                return budgetResult.Value.Year == resultingDate.Year &&
                       budgetResult.Value.Month == resultingDate.Month
                    ? budgetResult.Value.Id
                    : BudgetError.Period.Mismatch;
            }

            if (existing.BudgetId is { } existingBudgetId)
            {
                var existingBudgetResult = await budgetRepository.GetByIdAsync(
                    existingBudgetId,
                    cancellationToken);
                if (existingBudgetResult.IsError)
                {
                    return existingBudgetResult.Errors;
                }

                if (existingBudgetResult.Value.Year == resultingDate.Year &&
                    existingBudgetResult.Value.Month == resultingDate.Month)
                {
                    return existingBudgetId;
                }
            }

            return await AutoAssignBudgetAsync(resultingDate, cancellationToken);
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
            return ExpenseValidation.ValidateId(request.Id)
                .Then(_ => ValidateAnyFieldProvided(request))
                .Then(_ => request.Description is null
                    ? Result.Success
                    : ExpenseValidation.ValidateDescription(request.Description))
                .Then(_ => request.Amount is null
                    ? Result.Success
                    : ExpenseValidation.ValidateAmount(request.Amount))
                .Then(_ => request.Category is null
                    ? Result.Success
                    : ExpenseValidation.ValidateCategory(request.Category))
                .Then(_ => request.CategoryId is null
                    ? Result.Success
                    : CategoryValidation.ValidateId(request.CategoryId.Value))
                .Then(_ => request.BudgetId is null or 0
                    ? Result.Success
                    : BudgetValidation.ValidateId(request.BudgetId.Value))
                .Then(_ => request.Date is null
                    ? Result.Success
                    : CalendarValidation.ValidateDate(request.Date));
        }

        private static ErrorOr<Success> ValidateAnyFieldProvided(Request request) =>
            request.Description is null &&
            request.Amount is null &&
            request.Date is null &&
            request.Category is null &&
            request.CategoryId is null &&
            request.BudgetId is null
                ? ExpenseError.Update.NoFieldsError
                : Result.Success;

        #endregion
        #region ApplyUpdate
        private static ErrorOr<Expense> ApplyUpdate(Expense existing, Request request, int? resolvedBudgetId)
        {
            var updated = ExpenseMethod.Update(
                existing.Id,
                request.Description ?? existing.Description,
                request.Amount ?? existing.Amount,
                request.Date?.ToDateTime(TimeOnly.MinValue) ?? existing.Date,
                request.Category ?? existing.Category,
                resolvedBudgetId);

            updated.Value.CreatedAt = existing.CreatedAt;
            return updated;
        }
        #endregion
    }
    #endregion
}