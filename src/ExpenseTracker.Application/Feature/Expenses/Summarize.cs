using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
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
        string? Category = null);
    #endregion

    #region Handler
    public sealed class Handler(
        IExpenseRepository expenseRepository,
        IBudgetRepository budgetRepository,
        ILogger<Handler> logger
        )
    {
        public async Task<ErrorOr<ExpenseSummary>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation, then fetch
            // the filtered expenses and summarize them, including the
            // budget for the requested month/year when both are given.
            // Each step short-circuits to errors, and the logging taps
            // run on exactly one track.
            var result = await ValidateRequest(request)
                .ThenAsync(_ => expenseRepository.GetAllAsync(
                    new ExpenseFilter(
                        request.Description,
                        request.Month,
                        request.Year,
                        request.Day,
                        request.Category),
                    cancellationToken))
                .ThenAsync(expenses => SummarizeAsync(expenses, request, cancellationToken));

            return result
                .ThenDo(summary => logger.LogExpenseSummarySuccess(
                    summary.Month,
                    summary.Year,
                    summary.Total,
                    summary.Count,
                    summary.BudgetExceeded))
                .ElseDo(errors => logger.LogExpenseSummaryFailure(errors.FormatErrors()));
        }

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
                    : ExpenseValidation.ValidateCategory(request.Category));
        }

        private async Task<ErrorOr<ExpenseSummary>> SummarizeAsync(
            List<Expense> expenses,
            Request request,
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

            Budget? budget = null;
            decimal? remaining = null;
            var budgetExceeded = false;

            if (request.Month is { } month && request.Year is { } year)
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
                request.Year,
                budget is null ? null : BudgetModel.FromDomain(budget),
                remaining,
                budgetExceeded);
        }
    }
    #endregion
}
