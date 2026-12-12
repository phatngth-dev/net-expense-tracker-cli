using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

using ErrorOr;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Common;
using ExpenseTracker.Application.Feature.Expenses;
using ExpenseTracker.Application.Infrastructure.Repositories;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Exports;

public static class ExportExpenses
{
    #region Request
    public sealed record Request(
        string? Description = null,
        int? Month = null,
        int? Year = null,
        int? Day = null,
        string? Category = null,
        int? CategoryId = null,
        int? BudgetId = null,
        ExportFormat Format = ExportFormat.Csv,
        ExportMode Mode = ExportMode.Single,
        string? Output = null);
    #endregion

    #region Handler
    public sealed class Handler(
        IExpenseRepository expenseRepository,
        ICategoryRepository categoryRepository,
        IBudgetRepository budgetRepository,
        ILogger<Handler> logger
        )
    {
        #region HandleAsync
        public async Task<ErrorOr<ExportResult>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation, then fetch
            // the filtered expenses and write the export file(s) with a
            // per-file audit record. Each step short-circuits to errors,
            // and the logging taps run on exactly one track.
            string? resolvedCategory = null;
            var categoryResult = await ValidateRequest(request)
                .ThenAsync<Success>(async _ =>
                {
                    var resolvedResult = await ResolveCategoryAsync(
                        request.CategoryId,
                        request.Category,
                        cancellationToken);
                    if (!resolvedResult.IsError)
                    {
                        resolvedCategory = resolvedResult.Value;
                    }

                    if (resolvedResult.IsError)
                    {
                        return resolvedResult.Errors;
                    }

                    return Result.Success;
                });

            var budgetResult = await categoryResult
                .ThenAsync<Success>(async _ =>
                {
                    if (request.BudgetId is null)
                    {
                        return Result.Success;
                    }

                    var budgetExistsResult = await budgetRepository.GetByIdAsync(
                        request.BudgetId.Value,
                        cancellationToken);
                    if (budgetExistsResult.IsError)
                    {
                        return budgetExistsResult.Errors;
                    }

                    return Result.Success;
                });

            var result = await budgetResult
                .ThenAsync(_ => expenseRepository.GetAllAsync(
                    new ExpenseFilter(
                        request.Description,
                        request.Month,
                        request.Year,
                        request.Day,
                        resolvedCategory ?? request.Category,
                        request.BudgetId),
                    cancellationToken))
                .ThenAsync(expenses => WriteExportsAsync(expenses, request, cancellationToken));

            return result
                .ThenDo(export => logger.LogExpenseExportSuccess(export.Count))
                .ElseDo(errors => logger.LogExpenseExportFailure(errors.FormatErrors()));
        }

        private async Task<ErrorOr<string?>> ResolveCategoryAsync(
            int? categoryId,
            string? category,
            CancellationToken cancellationToken)
        {
            if (categoryId is null)
            {
                return category;
            }

            var categoryResult = await categoryRepository.GetByIdAsync(
                categoryId.Value,
                cancellationToken);
            if (categoryResult.IsError)
            {
                return categoryResult.Errors;
            }

            if (!string.IsNullOrWhiteSpace(category) &&
                !string.Equals(
                    categoryResult.Value.Name.Trim(),
                    category.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            {
                return CategoryError.Name.NotFound(category.Trim());
            }

            return categoryResult.Value.Name.Trim();
        }

        #endregion
        #region Validation
        public static ErrorOr<Success> ValidateRequest(Request request)
        {
            return (string.IsNullOrWhiteSpace(request.Description)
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
                    : ExpenseValidation.ValidateCategory(request.Category))
                .Then(_ => request.CategoryId is null
                    ? Result.Success
                    : CategoryValidation.ValidateId(request.CategoryId.Value))
                .Then(_ => request.BudgetId is null
                    ? Result.Success
                    : BudgetValidation.ValidateId(request.BudgetId.Value));
        }

        #endregion
        #region Writing
        private static async Task<ErrorOr<ExportResult>> WriteExportsAsync(
            List<Expense> expenses,
            Request request,
            CancellationToken cancellationToken)
        {
            try
            {
                var groups = request.Mode is ExportMode.Multiple
                    ? expenses
                        .GroupBy(
                            expense => expense.Category.Trim(),
                            StringComparer.OrdinalIgnoreCase)
                        .OrderBy(group => group.Key, StringComparer.OrdinalIgnoreCase)
                        .Select(group => (Category: (string?)group.Key, Items: group.ToList()))
                        .ToList()
                    : [(null, expenses)];

                var files = new List<ExportFileResult>();
                foreach (var (category, items) in groups)
                {
                    var content = FormatContent(items, request.Format);
                    var path = ResolveOutputPath(category, request);
                    var directory = Path.GetDirectoryName(Path.GetFullPath(path));
                    if (!string.IsNullOrWhiteSpace(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }

                    await File.WriteAllTextAsync(path, content, cancellationToken);
                    var bytes = Encoding.UTF8.GetBytes(content);
                    files.Add(new ExportFileResult(
                        Path.GetFullPath(path),
                        category,
                        request.Format,
                        items.Count,
                        bytes.LongLength,
                        Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()));
                }

                return new ExportResult(files, expenses.Count, request.Format, request.Mode);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return JsonDataStoreError.IoFailure;
            }
        }

        private static string ResolveOutputPath(string? category, Request request)
        {
            var extension = request.Format switch
            {
                ExportFormat.Json => ".json",
                ExportFormat.Text => ".txt",
                _ => ".csv"
            };

            if (request.Mode is ExportMode.Multiple)
            {
                var directory = request.Output ?? "exports";
                return Path.Combine(directory, SanitizeFileName(category) + extension);
            }

            return request.Output ?? $"expenses{extension}";
        }

        private static string SanitizeFileName(string? category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return "uncategorized";
            }

            var sanitized = new string(category.Trim().Select(character =>
                Path.GetInvalidFileNameChars().Contains(character) ||
                character is '/' or '\\'
                    ? '_'
                    : character).ToArray());
            return sanitized.Length == 0 ? "uncategorized" : sanitized;
        }

        #endregion
        #region Formatting
        private static string FormatContent(List<Expense> expenses, ExportFormat format) =>
            format switch
            {
                ExportFormat.Json => JsonSerializer.Serialize(
                    expenses.Select(ExpenseModel.FromDomain).ToList(),
                    JsonDataStoreOption.SerializerOptions),
                ExportFormat.Text => CsvDataStore.Serialize(
                    expenses.Select(ExpenseModel.FromDomain).ToList(),
                    '|'),
                _ => SerializeCsv(expenses)
            };

        private static string SerializeCsv(List<Expense> expenses)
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

            return content.ToString().TrimEnd('\r', '\n');
        }

        private static string EscapeCsvField(string field) =>
            field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r')
                ? $"\"{field.Replace("\"", "\"\"")}\""
                : field;
        #endregion
    }
    #endregion
}