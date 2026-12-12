using ErrorOr;

namespace ExpenseTracker.Application.Domain.Categories;

public static class CategoryValidation
{
    #region Id
    public static ErrorOr<Success> ValidateId(int id)
    {
        if (id <= 0)
        {
            return CategoryError.Id.Invalid;
        }
        return Result.Success;
    }
    #endregion

    #region Name
    public static ErrorOr<Success> ValidateName(string? name)
    {
        return name switch
        {
            null or "" => CategoryError.Name.EmptyError,
            { } value when value.Trim().Length < CategoryConstraint.Name.Length.Min ||
                   value.Trim().Length > CategoryConstraint.Name.Length.Max =>
               CategoryError.Name.LengthError,
            _ => Result.Success
        };
    }
    #endregion
}