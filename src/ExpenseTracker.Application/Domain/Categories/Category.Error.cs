using ErrorOr;

namespace ExpenseTracker.Application.Domain.Categories;

public static class CategoryError
{
    #region Id
    public static class Id
    {
        public static readonly Error Invalid = Error.Validation(
            code: "Category.Id.Invalid",
            description: "Category ID is invalid.");
    }
    #endregion

    #region Name
    public static class Name
    {
        public static readonly Error EmptyError = Error.Validation(
            code: "Category.Name.Empty",
            description: "Category name cannot be empty.");
        public static readonly Error LengthError = Error.Validation(
            code: "Category.Name.Length",
            description: $"Category name must be between {CategoryConstraint.Name.Length.Min} and {CategoryConstraint.Name.Length.Max} characters.");
        public static Error NotFound(string name) => Error.Validation(
            code: "Category.Name.NotFound",
            description: $"Category '{name}' was not found.");
    }
    #endregion

    #region Update
    public static class Update
    {
        public static readonly Error NoFieldsError = Error.Validation(
            code: "Category.Update.NoFields",
            description: "At least one field must be provided.");
    }
    #endregion

    #region Repository
    public static class Repository
    {
        public static Error NotFound(int id) => Error.NotFound(
            code: "Category.Repository.NotFound",
            description: $"Category with ID {id} was not found.");

        public static Error AlreadyExists(int id) => Error.Conflict(
            code: "Category.Repository.AlreadyExists",
            description: $"Category with ID {id} already exists.");

        public static Error InUse(string name) => Error.Conflict(
            code: "Category.Repository.InUse",
            description: $"Category '{name}' is in use by expenses.");
    }
    #endregion
}