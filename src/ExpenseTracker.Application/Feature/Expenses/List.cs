using ErrorOr;

using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Expenses;

public static class ListExpenses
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
        ILogger<Handler> logger
        )
    {
        public async Task<ErrorOr<List<ExpenseModel>>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation, then fetch
            // the filtered expenses and map them to response models. Each
            // step short-circuits to errors, and the logging taps run on
            // exactly one track.
            var result = await ValidateRequest(request)
                .ThenAsync(_ => expenseRepository.GetAllAsync(
                    new ExpenseFilter(
                        request.Description,
                        request.Month,
                        request.Year,
                        request.Day,
                        request.Category),
                    cancellationToken));

            return result
                .Then(expenses => expenses.Select(ExpenseModel.FromDomain).ToList())
                .ThenDo(expenses => logger.LogExpenseListSuccess(
                    request.Month,
                    request.Year,
                    request.Category,
                    expenses.Count))
                .ElseDo(errors => logger.LogExpenseListFailure(errors.FormatErrors()));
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
    }
    #endregion
}
