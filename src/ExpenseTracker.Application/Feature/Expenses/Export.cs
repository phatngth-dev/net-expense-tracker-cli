using System.Globalization;
using System.Text;

using ErrorOr;

using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Expenses;

public static class ExportExpenses
{
    #region Request
    public sealed record Request(
        string? Description = null,
        int? Month = null,
        int? Year = null,
        int? Day = null,
        string? Category = null);
    #endregion

    #region Result
    public sealed record Result(string Content, int Count);
    #endregion

    #region Handler
    public sealed class Handler(
        IExpenseRepository expenseRepository,
        ILogger<Handler> logger
        )
    {
        public async Task<ErrorOr<Result>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation, then fetch
            // the filtered expenses and export them as CSV. Each step
            // short-circuits to errors, and the logging taps run on
            // exactly one track.
            var result = await ValidateRequest(request)
                .ThenAsync(_ => expenseRepository.GetAllAsync(
                    new ExpenseFilter(
                        request.Description,
                        request.Month,
                        request.Year,
                        request.Day,
                        request.Category),
                    cancellationToken))
                .Then(Export);

            return result
                .ThenDo(export => logger.LogExpenseExportSuccess(export.Count))
                .ElseDo(errors => logger.LogExpenseExportFailure(errors.FormatErrors()));
        }

        public static ErrorOr<Success> ValidateRequest(Request request)
        {
            return (string.IsNullOrWhiteSpace(request.Description)
                    ? ErrorOr.Result.Success
                    : ExpenseValidation.ValidateDescription(request.Description))
                .Then(_ => request.Month is null
                    ? ErrorOr.Result.Success
                    : CalendarValidation.ValidateMonth(request.Month))
                .Then(_ => request.Year is null
                    ? ErrorOr.Result.Success
                    : CalendarValidation.ValidateYear(request.Year))
                .Then(_ => request.Day is null
                    ? ErrorOr.Result.Success
                    : CalendarValidation.ValidateDay(request.Day))
                .Then(_ => string.IsNullOrWhiteSpace(request.Category)
                    ? ErrorOr.Result.Success
                    : ExpenseValidation.ValidateCategory(request.Category));
        }

        private static ErrorOr<Result> Export(List<Expense> expenses)
        {
            var content = new StringBuilder();
            content.AppendLine("Id,Description,Amount,Date,Category,CreatedAt,UpdatedAt");
            foreach (var expense in expenses)
            {
                content.AppendLine(string.Join(
                    ",",
                    expense.Id.ToString(),
                    EscapeCsvField(expense.Description),
                    expense.Amount.ToString("0.00", CultureInfo.InvariantCulture),
                    expense.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    EscapeCsvField(expense.Category),
                    expense.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture),
                    expense.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture)));
            }

            return new Result(content.ToString().TrimEnd('\r', '\n'), expenses.Count);
        }

        private static string EscapeCsvField(string field) =>
            field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r')
                ? $"\"{field.Replace("\"", "\"\"")}\""
                : field;
    }
    #endregion
}
