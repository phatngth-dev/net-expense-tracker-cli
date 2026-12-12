using ErrorOr;

namespace ExpenseTracker.Application.Domain.Expenses;

public static class ExpenseValidation
{
    public static ErrorOr<Success> ValidateId(Guid id)
    {
        if (id == Guid.Empty)
        {
            return ExpenseError.Id.Invalid;
        }
        return Result.Success;
    }

    public static ErrorOr<Success> ValidateDescription(string description)
    {
        return description switch
        {
            null or "" => ExpenseError.Description.EmptyError,
            _ when description.Length > ExpenseConstraint.Description.Length.Max =>
                ExpenseError.Description.LengthError,
            _ => Result.Success
        };
    }

    public static ErrorOr<Success> ValidateAmount(decimal? amount)
    {
        return amount switch
        {
            null => ExpenseError.Amount.EmptyError,
            < ExpenseConstraint.Amount.Min or > ExpenseConstraint.Amount.Max =>
                ExpenseError.Amount.OutOfRangeError,
            _ when decimal.Round(amount ?? ExpenseConstraint.Amount.Min, ExpenseConstraint.Amount.DecimalPlaces) != amount =>
                ExpenseError.Amount.DecimalPlacesError,
            _ => Result.Success
        };
    }

    public static ErrorOr<Success> ValidateCategory(string? category)
    {
        return category switch
        {
            { } value when value.Trim().Length < ExpenseConstraint.Category.Length.Min ||
                   value.Trim().Length > ExpenseConstraint.Category.Length.Max =>
               ExpenseError.Category.LengthError,
            _ => Result.Success
        };
    }

    public static ErrorOr<Success> ValidateDate(DateOnly? date)
    {
        return date switch
        {
            { } value when value == default =>
                ExpenseError.Date.EmptyError,
            _ => Result.Success
        };
    }


}