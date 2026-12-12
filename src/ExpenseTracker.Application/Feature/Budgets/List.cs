using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Budgets;

public static class ListBudgets
{
    #region Request
    public sealed record Request;
    #endregion

    #region Handler
    public sealed class Handler(
        IBudgetRepository budgetRepository,
        ILogger<Handler> logger
        )
    {
        #region HandleAsync
        public async Task<ErrorOr<List<BudgetModel>>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation, then fetch
            // all budgets and map them to response models. Each step
            // short-circuits to errors, and the logging taps run on
            // exactly one track.
            var result = await ValidateRequest(request)
                .ThenAsync(_ => budgetRepository.GetBudgetsAsync(cancellationToken));

            return result
                .Then(budgets => budgets.Select(BudgetModel.FromDomain).ToList())
                .ThenDo(budgets => logger.LogBudgetListSuccess(budgets.Count))
                .ElseDo(errors => logger.LogBudgetListFailure(errors.FormatErrors()));
        }

        #endregion
        #region Validation
        public static ErrorOr<Success> ValidateRequest(Request request) =>
            Result.Success;
        #endregion
    }
    #endregion
}