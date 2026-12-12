using ErrorOr;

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
        public Guid Id { get; set; }
        public string? Description { get; set; }
        public decimal? Amount { get; set; }
        public DateOnly? Date { get; set; }
        public string? Category { get; set; }
    }
    #endregion

    #region Handler
    public sealed class Handler(
        IExpenseRepository expenseRepository,
        ILogger<Handler> logger
        )
    {
        public async Task<ErrorOr<Updated>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation, then fetch,
            // merge onto the existing expense (business logic in
            // ExpenseMethod), and persist. Each step short-circuits to
            // errors, and the logging taps run on exactly one track.
            var existingResult = await ValidateRequest(request)
                .ThenAsync(_ => expenseRepository.GetByIdAsync(request.Id, cancellationToken));

            var result = await existingResult
                .Then(expense => ApplyUpdate(expense, request))
                .ThenAsync(expense => expenseRepository.UpdateAsync(expense, cancellationToken));

            return result
                .ThenDo(_ => logger.LogExpenseUpdateSuccess(request.Id))
                .ElseDo(errors => logger.LogExpenseUpdateFailure(request.Id, errors.FormatErrors()));
        }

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
                .Then(_ => request.Date is null
                    ? Result.Success
                    : CalendarValidation.ValidateDate(request.Date));
        }

        private static ErrorOr<Success> ValidateAnyFieldProvided(Request request) =>
            request.Description is null &&
            request.Amount is null &&
            request.Date is null &&
            request.Category is null
                ? ExpenseError.Update.NoFieldsError
                : Result.Success;

        private static ErrorOr<Expense> ApplyUpdate(Expense existing, Request request)
        {
            var updated = ExpenseMethod.Update(
                existing.Id,
                request.Description ?? existing.Description,
                request.Amount ?? existing.Amount,
                request.Date?.ToDateTime(TimeOnly.MinValue) ?? existing.Date,
                request.Category ?? existing.Category);

            updated.Value.CreatedAt = existing.CreatedAt;
            return updated;
        }
    }
    #endregion
}
