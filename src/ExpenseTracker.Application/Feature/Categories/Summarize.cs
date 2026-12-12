using ErrorOr;

using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Categories;

public static class SummarizeCategories
{
    #region Request
    public sealed record Request(int? Month = null, int? Year = null);
    #endregion

    #region Handler
    public sealed class Handler(
        ICategoryRepository categoryRepository,
        IExpenseRepository expenseRepository,
        ILogger<Handler> logger
        )
    {
        #region HandleAsync
        public async Task<ErrorOr<CategorySummaries>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation, then fetch
            // the registered categories and the filtered expenses and
            // summarize usage per category. A month without a year means
            // that month of the current year. Each step short-circuits
            // to errors, and the logging taps run on exactly one track.
            var effectiveYear = request.Year ??
                (request.Month is null ? null : DateTime.Today.Year);

            var categoriesResult = await ValidateRequest(request)
                .ThenAsync(_ => categoryRepository.GetAllAsync(cancellationToken));

            var result = await categoriesResult
                .ThenAsync(categories => expenseRepository.GetAllAsync(
                    new ExpenseFilter(Month: request.Month, Year: effectiveYear),
                    cancellationToken)
                    .Then(expenses => Summarize(categories, expenses, request, effectiveYear)));

            return result
                .ThenDo(summary => logger.LogCategorySummarySuccess(summary.Count, summary.Total))
                .ElseDo(errors => logger.LogCategorySummaryFailure(errors.FormatErrors()));
        }

        #endregion
        #region Validation
        public static ErrorOr<Success> ValidateRequest(Request request)
        {
            return (request.Month is null
                    ? Result.Success
                    : CalendarValidation.ValidateMonth(request.Month))
                .Then(_ => request.Year is null
                    ? Result.Success
                    : CalendarValidation.ValidateYear(request.Year));
        }

        #endregion
        #region Summarize
        private static ErrorOr<CategorySummaries> Summarize(
            List<Category> categories,
            List<Expense> expenses,
            Request request,
            int? effectiveYear)
        {
            var usageByName = new Dictionary<string, CategoryUsageSummary>(
                StringComparer.OrdinalIgnoreCase);
            foreach (var category in categories)
            {
                usageByName[category.Name.Trim()] =
                    new CategoryUsageSummary(category.Name.Trim(), 0, 0m);
            }

            foreach (var expense in expenses)
            {
                var key = expense.Category.Trim();
                usageByName[key] = usageByName.TryGetValue(key, out var existing)
                    ? existing with
                    {
                        Count = existing.Count + 1,
                        Total = existing.Total + expense.Amount
                    }
                    : new CategoryUsageSummary(key, 1, expense.Amount);
            }

            return new CategorySummaries(
                expenses.Sum(expense => expense.Amount),
                expenses.Count,
                usageByName.Values
                    .OrderBy(usage => usage.Category, StringComparer.OrdinalIgnoreCase)
                    .ToList(),
                request.Month,
                effectiveYear);
        }
        #endregion
    }
    #endregion
}