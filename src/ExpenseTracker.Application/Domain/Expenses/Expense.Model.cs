using ErrorOr;

using ExpenseTracker.Application.Domain.Common;

namespace ExpenseTracker.Application.Domain.Expenses;

public sealed record ExpenseFilter(
    string? Description = null,
    int? Month = null,
    int? Year = null,
    int? Day = null,
    string? Category = null,
    int? BudgetId = null)
{
    #region Properties
    public static ExpenseFilter All { get; } = new();

    #endregion
    #region Methods
    public ErrorOr<bool> Matches(Expense expense)
    {
        if (!string.IsNullOrWhiteSpace(Description))
        {
            var descriptionResult = ExpenseValidation.ValidateDescription(Description);
            if (descriptionResult.IsError)
                return descriptionResult.Errors;
        }

        // Null criteria mean "no filter", so only validate set values.
        if (Month is not null)
        {
            var monthResult = CalendarValidation.ValidateMonth(Month);
            if (monthResult.IsError)
                return monthResult.Errors;
        }

        if (Year is not null)
        {
            var yearResult = CalendarValidation.ValidateYear(Year);
            if (yearResult.IsError)
                return yearResult.Errors;
        }

        if (Day is not null)
        {
            var dayResult = CalendarValidation.ValidateDay(Day);
            if (dayResult.IsError)
                return dayResult.Errors;
        }

        var matches =
            (string.IsNullOrEmpty(Description) || expense.Description.Equals(Description, StringComparison.CurrentCultureIgnoreCase)) &&
            (Month is null || expense.Date.Month == Month) &&
            (Year is null || expense.Date.Year == Year) &&
            (Day is null || expense.Date.Day == Day) &&
            (string.IsNullOrWhiteSpace(Category) ||
             string.Equals(
                 expense.Category,
                 Category.Trim(),
                 StringComparison.OrdinalIgnoreCase)) &&
            (BudgetId is null || expense.BudgetId == BudgetId);

        return matches;
    }
    #endregion
}