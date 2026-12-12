using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Budgets;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Expenses;

public static class SummarizeExpenses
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
        IBudgetRepository budgetRepository,
        ICategoryRepository categoryRepository,
        ILogger<Handler> logger
        )
    {
        #region HandleAsync
        public async Task<ErrorOr<ExpenseSummary>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation, then fetch
            // the filtered expenses and summarize them, including the
            // budget for the requested month. A month without a year
            // means that month of the current year.
            // Each step short-circuits to errors, and the logging taps
            // run on exactly one track.
            var effectiveYear = request.Year ??
                (request.Month is null ? null : DateTime.Today.Year);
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

            Budget? assignedBudget = null;
            var budgetResult = await categoryResult
                .ThenAsync<Success>(async _ =>
                {
                    if (request.BudgetId is null)
                    {
                        return Result.Success;
                    }

                    var assignedResult = await budgetRepository.GetByIdAsync(
                        request.BudgetId.Value,
                        cancellationToken);
                    if (assignedResult.IsError)
                    {
                        return assignedResult.Errors;
                    }

                    assignedBudget = assignedResult.Value;
                    return Result.Success;
                });

            var result = await budgetResult
                .ThenAsync(_ => expenseRepository.GetAllAsync(
                    new ExpenseFilter(
                        request.Description,
                        request.Month,
                        effectiveYear,
                        request.Day,
                        resolvedCategory ?? request.Category,
                        request.BudgetId),
                    cancellationToken))
                .ThenAsync(expenses => SummarizeAsync(expenses, request, effectiveYear, assignedBudget, cancellationToken));

            return result
                .ThenDo(summary => logger.LogExpenseSummarySuccess(
                    summary.Month,
                    summary.Year,
                    summary.Total,
                    summary.Count,
                    summary.BudgetExceeded))
                .ElseDo(errors => logger.LogExpenseSummaryFailure(errors.FormatErrors()));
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
        #region Summarize
        private async Task<ErrorOr<ExpenseSummary>> SummarizeAsync(
            List<Expense> expenses,
            Request request,
            int? effectiveYear,
            Budget? assignedBudget,
            CancellationToken cancellationToken)
        {
            var byCategory = expenses
                .GroupBy(
                    expense => expense.Category,
                    StringComparer.OrdinalIgnoreCase)
                .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase)
                .Select(group => new CategorySummary(
                    group.Key,
                    group.Sum(expense => expense.Amount),
                    group.Count()))
                .ToList();

            var total = expenses.Sum(expense => expense.Amount);

            Budget? budget = assignedBudget;
            decimal? remaining = null;
            var budgetExceeded = false;

            if (budget is not null)
            {
                var assignedStatusResult = BudgetStatus.Evaluate(budget, total);
                if (assignedStatusResult.IsError)
                {
                    return assignedStatusResult.Errors;
                }

                remaining = assignedStatusResult.Value.Remaining;
                budgetExceeded = assignedStatusResult.Value.IsExceeded;
            }
            else if (request.Month is { } month && effectiveYear is { } year)
            {
                var findResult = await budgetRepository.FindBudgetAsync(
                    year,
                    month,
                    cancellationToken);
                if (findResult.IsError)
                {
                    return findResult.Errors;
                }

                budget = findResult.Value;
                if (budget is not null)
                {
                    var statusResult = BudgetStatus.Evaluate(budget, total);
                    if (statusResult.IsError)
                    {
                        return statusResult.Errors;
                    }

                    remaining = statusResult.Value.Remaining;
                    budgetExceeded = statusResult.Value.IsExceeded;
                }
            }

            return new ExpenseSummary(
                total,
                expenses.Count,
                byCategory,
                request.Month,
                effectiveYear,
                budget is null ? null : BudgetModel.FromDomain(budget),
                remaining,
                budgetExceeded);
        }
        #endregion
    }
    #endregion
}