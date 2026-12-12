using ErrorOr;

using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Application.Domain.Expenses;

public static class ExpenseError
{
    public static class Id
    {
        public static readonly Error Invalid = Error.Validation(
            code: "Expense.Id.Invalid",
            description: "Expense ID is invalid.");
    }
    public static class Description
    {
        public static readonly Error EmptyError = Error.Validation(
            code: "Expense.Description.Empty",
            description: "Expense description cannot be empty.");
        public static readonly Error LengthError = Error.Validation(
            code: "Expense.Description.Length",
            description: $"Expense description must be at most {ExpenseConstraint.Description.Length.Max} characters.");
    }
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
    public static class Category
    {
        public static readonly Error LengthError = Error.Validation(
            code: "Expense.Category.Length",
            description: $"Expense category must be between {ExpenseConstraint.Category.Length.Min} and {ExpenseConstraint.Category.Length.Max} characters.");
    }
    public static class Date
    {
        public static readonly Error EmptyError = Error.Validation(
            code: "Expense.Date.Empty",
            description: "Expense date cannot be empty.");

        public static readonly Error InvalidMonth = Error.Validation(
            code: "Expense.Date.Month.Invalid",
            description: $"Expense month must be between {ExpenseConstraint.Date.Month.Min} and {ExpenseConstraint.Date.Month.Max}.");

        public static readonly Error InvalidYear = Error.Validation(
            code: "Expense.Date.Year.Invalid",
            description: $"Expense year must be between {ExpenseConstraint.Date.Year.Min} and {ExpenseConstraint.Date.Year.Max}.");

        public static readonly Error InvalidDay = Error.Validation(
            code: "Expense.Date.Day.Invalid",
            description: $"Expense day must be between {ExpenseConstraint.Date.Day.Min} and {ExpenseConstraint.Date.Day.Max}.");

    }
    public static class Update
    {
        public static readonly Error NoFieldsError = Error.Validation(
            code: "Expense.Update.NoFields",
            description: "At least one field must be provided.");
    }

    public static class Repository
    {
        public static Error NotFound(int id) => Error.NotFound(
            code: "Expense.Repository.NotFound",
            description: $"Expense with ID {id} was not found.");

        public static Error AlreadyExists(int id) => Error.Conflict(
            code: "Expense.Repository.AlreadyExists",
            description: $"Expense with ID {id} already exists.");
    }
}