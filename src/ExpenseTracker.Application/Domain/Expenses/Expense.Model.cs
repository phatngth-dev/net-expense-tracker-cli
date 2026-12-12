using ErrorOr;

namespace ExpenseTracker.Application.Domain.Expenses;

public sealed record ExpenseFilter(
    int? Month = null,
    int? Year = null,
    int? Day = null,
    string? Category = null)
{
    public static ExpenseFilter All { get; } = new();

    public ErrorOr<bool> Matches(Expense expense)
    {
        if (Month is < ExpenseConstraint.Date.Month.Min or > ExpenseConstraint.Date.Month.Max)
            return ExpenseError.Date.InvalidMonth;
        if (Year is <= ExpenseConstraint.Date.Year.Min or > ExpenseConstraint.Date.Year.Max)
            return ExpenseError.Date.InvalidYear;
        if (Day is < ExpenseConstraint.Date.Day.Min or > ExpenseConstraint.Date.Day.Max)
            return ExpenseError.Date.InvalidDay;

        var matches =
            (Month is null || expense.Date.Month == Month) &&
            (Year is null || expense.Date.Year == Year) &&
            (Day is null || expense.Date.Day == Day) &&
            (string.IsNullOrWhiteSpace(Category) ||
             string.Equals(
                 expense.Category,
                 Category.Trim(),
                 StringComparison.OrdinalIgnoreCase));

        return matches;
    }
}