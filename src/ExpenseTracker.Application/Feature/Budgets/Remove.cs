using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Budgets;

public static class RemoveBudget
{
    #region Request
    public sealed class Request
    {
        public int Year { get; set; }
        public int Month { get; set; }
    }
    #endregion

    #region Handler
    public sealed class Handler(
        IBudgetRepository budgetRepository,
        ILogger<Handler> logger
        )
    {
        #region HandleAsync
        public async Task<ErrorOr<Deleted>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation,
            // BudgetMethod.Delete is business logic only, then persist.
            // Then/ThenAsync short-circuit to errors, and the logging
            // taps run on exactly one track.
            var result = await ValidateRequest(request)
                .Then(_ => BudgetMethod.Delete(request.Year, request.Month))
                .ThenAsync(_ => budgetRepository.DeleteBudgetAsync(
                    request.Year,
                    request.Month,
                    cancellationToken));

            return result
                .ThenDo(_ => logger.LogBudgetDeleteSuccess(request.Year, request.Month))
                .ElseDo(errors => logger.LogBudgetDeleteFailure(request.Year, request.Month, errors.FormatErrors()));
        }

        #endregion
        #region Validation
        public static ErrorOr<Success> ValidateRequest(Request request)
        {
            return CalendarValidation.ValidateYear(request.Year)
                .Then(_ => CalendarValidation.ValidateMonth(request.Month));
        }
        #endregion
    }
    #endregion
}