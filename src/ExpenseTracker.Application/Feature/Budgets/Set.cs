using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Budgets;

public static class SetBudget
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
        public async Task<ErrorOr<BudgetModel>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation,
            // BudgetMethod.Add is business logic only, then persist and
            // map to the response model. Then/ThenAsync short-circuit
            // to errors, and the logging taps run on exactly one track.
            var setResult = await ValidateRequest(request)
                .Then(_ => BudgetMethod.Add(request.Year, request.Month, request.Amount))
                .ThenAsync(budget => budgetRepository.SetBudgetAsync(budget, cancellationToken));

            return setResult
                .Then(BudgetModel.FromDomain)
                .ThenDo(budget => logger.LogBudgetSetSuccess(budget.Year, budget.Month, budget.Amount))
                .ElseDo(errors => logger.LogBudgetSetFailure(request.Year, request.Month, errors.FormatErrors()));
        }

        public static ErrorOr<Success> ValidateRequest(Request request)
        {
            return CalendarValidation.ValidateYear(request.Year)
                .Then(_ => CalendarValidation.ValidateMonth(request.Month))
                .Then(_ => BudgetValidation.ValidateAmount(request.Amount));
        }
    }
    #endregion
}
