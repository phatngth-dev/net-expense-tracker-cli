using ErrorOr;

using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Expenses;

public static class DeleteExpense
{
    #region Request
    public sealed class Request
    {
        public int Id { get; set; }
    }
    #endregion

    #region Handler
    public sealed class Handler(
        IExpenseRepository expenseRepository,
        ILogger<Handler> logger
        )
    {
        #region HandleAsync
        public async Task<ErrorOr<Deleted>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation,
            // ExpenseMethod.Delete is business logic only, then persist.
            // Then/ThenAsync short-circuit to errors, and the logging
            // taps run on exactly one track.
            var result = await ValidateRequest(request)
                .Then(_ => ExpenseMethod.Delete(request.Id))
                .ThenAsync(_ => expenseRepository.DeleteAsync(request.Id, cancellationToken));

            return result
                .ThenDo(_ => logger.LogExpenseDeleteSuccess(request.Id))
                .ElseDo(errors => logger.LogExpenseDeleteFailure(request.Id, errors.FormatErrors()));
        }

        #endregion
        #region Validation
        public static ErrorOr<Success> ValidateRequest(Request request) =>
            ExpenseValidation.ValidateId(request.Id);
        #endregion
    }
    #endregion
}