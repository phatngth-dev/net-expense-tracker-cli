using ErrorOr;

using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Application.Domain.Expenses;

public static class ExpenseError
{
    #region Id
    public static class Id
    {
        public static readonly Error Invalid = Error.Validation(
            code: "Expense.Id.Invalid",
            description: "Expense ID is invalid.");
    }
    #endregion
    #region Description
    public static class Description
    {
        public static readonly Error EmptyError = Error.Validation(
            code: "Expense.Description.Empty",
            description: "Expense description cannot be empty.");
        public static readonly Error LengthError = Error.Validation(
            code: "Expense.Description.Length",
            description: $"Expense description must be at most {ExpenseConstraint.Description.Length.Max} characters.");
    }
    #endregion
    #region Amount
    public static class Amount
    {
        public static readonly Error EmptyError = Error.Validation(
            code: "Expense.Amount.Empty",
            description: "Expense amount cannot be empty.");

        public static readonly Error OutOfRangeError = Error.Validation(
            code: "Expense.Amount.Range",
            description: $"Expense amount must be between {ExpenseConstraint.Amount.Min} and {ExpenseConstraint.Amount.Max}.");

        public static readonly Error DecimalPlacesError = Error.Validation(
            code: "Expense.Amount.DecimalPlaces",
            description: $"Expense amount must have at most {ExpenseConstraint.Amount.DecimalPlaces} decimal places.");

    }
    #endregion
    #region Category
    public static class Category
    {
        public static readonly Error LengthError = Error.Validation(
            code: "Expense.Category.Length",
            description: $"Expense category must be between {ExpenseConstraint.Category.Length.Min} and {ExpenseConstraint.Category.Length.Max} characters.");
    }
    #endregion
    #region Update
    public static class Update
    {
        public static readonly Error NoFieldsError = Error.Validation(
            code: "Expense.Update.NoFields",
            description: "At least one field must be provided.");
    }

    #endregion
    #region Repository
    public static class Repository
    {
        public static Error NotFound(Guid id) => Error.NotFound(
            code: "Expense.Repository.NotFound",
            description: $"Expense with ID {id} was not found.");

        public static Error AlreadyExists(Guid id) => Error.Conflict(
            code: "Expense.Repository.AlreadyExists",
            description: $"Expense with ID {id} already exists.");
    }
    #endregion
}
