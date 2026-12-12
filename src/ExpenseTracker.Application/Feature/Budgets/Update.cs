using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Budgets;

public static class UpdateBudget
{
    #region Request
    public sealed class Request
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Amount { get; set; }
    }
    #endregion

    #region Handler
    public sealed class Handler(
        IBudgetRepository budgetRepository,
        ILogger<Handler> logger
        )
    {
        #region HandleAsync
        public async Task<ErrorOr<BudgetModel>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation, then find
            // the existing budget, rebuild it via BudgetMethod.Update
            // (business logic only), and persist via SetBudgetAsync.
            // Each step short-circuits to errors, and the logging taps
            // run on exactly one track.
            var existingResult = await ValidateRequest(request)
                .ThenAsync(_ => budgetRepository.FindBudgetAsync(
                    request.Year,
                    request.Month,
                    cancellationToken));

            var result = await existingResult
                .Then(existing => ApplyUpdate(existing, request))
                .ThenAsync(budget => budgetRepository.SetBudgetAsync(budget, cancellationToken));

            return result
                .Then(BudgetModel.FromDomain)
                .ThenDo(budget => logger.LogBudgetUpdateSuccess(budget.Year, budget.Month, budget.Amount))
                .ElseDo(errors => logger.LogBudgetUpdateFailure(request.Year, request.Month, errors.FormatErrors()));
        }

        #endregion
        #region Validation
        public static ErrorOr<Success> ValidateRequest(Request request)
        {
            return CalendarValidation.ValidateYear(request.Year)
                .Then(_ => CalendarValidation.ValidateMonth(request.Month))
                .Then(_ => BudgetValidation.ValidateAmount(request.Amount));
        }

        #endregion
        #region ApplyUpdate
        private static ErrorOr<Budget> ApplyUpdate(Budget? existing, Request request)
        {
            if (existing is null)
            {
                return BudgetError.Repository.NotFound(request.Year, request.Month);
            }

            var updated = BudgetMethod.Update(existing.Id, request.Year, request.Month, request.Amount);
            updated.Value.CreatedAt = existing.CreatedAt;
            return updated;
        }
        #endregion
    }
    #endregion
}