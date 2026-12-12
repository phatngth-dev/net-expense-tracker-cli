using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Budgets;

public static class SummarizeBudgets
{
    #region Request
    public sealed record Request(int? Year = null);
    #endregion

    #region Handler
    public sealed class Handler(
        IBudgetRepository budgetRepository,
        ILogger<Handler> logger
        )
    {
        #region HandleAsync
        public async Task<ErrorOr<BudgetSummary>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation, then fetch
            // all budgets and summarize the requested year. Each step
            // short-circuits to errors, and the logging taps run on
            // exactly one track.
            var result = await ValidateRequest(request)
                .ThenAsync(_ => budgetRepository.GetBudgetsAsync(cancellationToken))
                .Then(budgets => Summarize(budgets, request));

            return result
                .ThenDo(summary => logger.LogBudgetSummarySuccess(
                    summary.Year,
                    summary.Total,
                    summary.Count))
                .ElseDo(errors => logger.LogBudgetSummaryFailure(errors.FormatErrors()));
        }

        #endregion
        #region Validation
        public static ErrorOr<Success> ValidateRequest(Request request) =>
            request.Year is null
                ? Result.Success
                : CalendarValidation.ValidateYear(request.Year);

        #endregion
        #region Summarize
        private static ErrorOr<BudgetSummary> Summarize(List<Budget> budgets, Request request)
        {
            var filtered = budgets
                .Where(budget => request.Year is null || budget.Year == request.Year)
                .OrderBy(budget => budget.Year)
                .ThenBy(budget => budget.Month)
                .ToList();

            var total = filtered.Sum(budget => budget.Amount);

            return new BudgetSummary(
                total,
                filtered.Count,
                filtered
                    .Select(budget => new MonthlyBudgetSummary(
                        budget.Id,
                        budget.Year,
                        budget.Month,
                        budget.Amount))
                    .ToList(),
                request.Year,
                filtered.Count == 0 ? null : total / filtered.Count);
        }
        #endregion
    }
    #endregion
}