using ErrorOr;

using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Expenses;

public static class AddExpense
{
    #region Request
    public sealed class Request
    {
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string? Category { get; set; }
        public DateOnly? Date { get; set; }
    }
    #endregion

    #region Handler
    public sealed class Handler(
        IExpenseRepository expenseRepository,
        ILogger<Handler> logger
        )
    {
        public async Task<ErrorOr<ExpenseModel>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation, ExpenseMethod
            // is business logic only, then persist and map to the response
            // model. Then/ThenAsync short-circuit to errors, and the
            // logging taps run on exactly one track.
            var addedResult = await ValidateRequest(request)
                .Then(_ => ExpenseMethod.Add(
                    Guid.NewGuid(),
                    request.Description,
                    request.Amount,
                    request.Date?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today,
                    request.Category ?? ExpenseDefault.Category.Default))
                .ThenAsync(expense => expenseRepository.AddAsync(expense, cancellationToken));

            return addedResult
                .Then(ExpenseModel.FromDomain)
                .ThenDo(expense => logger.LogExpenseCreationSuccess(expense.Id, expense.Amount))
                .ElseDo(errors => logger.LogExpenseCreationFailure(errors.FormatErrors()));
        }

        public static ErrorOr<Success> ValidateRequest(Request request)
        {
            return ExpenseValidation.ValidateDescription(request.Description)
                .Then(_ => ExpenseValidation.ValidateAmount(request.Amount))
                .Then(_ => request.Category is null
                    ? Result.Success
                    : ExpenseValidation.ValidateCategory(request.Category))
                .Then(_ => request.Date is null
                    ? Result.Success
                    : CalendarValidation.ValidateDate(request.Date));
        }
    }
    #endregion
}
