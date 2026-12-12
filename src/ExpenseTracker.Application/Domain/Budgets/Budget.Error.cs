using ErrorOr;

namespace ExpenseTracker.Application.Domain.Budgets;

public static class BudgetError
{
    #region Id
    public static class Id
    {
        public static readonly Error Invalid = Error.Validation(
            code: "Budget.Id.Invalid",
            description: "Budget ID is invalid.");
    }
    #endregion

    #region Period
    public static class Period
    {
        public static readonly Error Mismatch = Error.Validation(
            code: "Budget.Period.Mismatch",
            description: "Budget does not match the expense month.");
    }
    #endregion

    #region Amount
    public static class Amount
    {
        public static readonly Error EmptyError = Error.Validation(
            code: "Budget.Amount.Empty",
            description: "Budget amount cannot be empty.");

        public static readonly Error OutOfRangeError = Error.Validation(
            code: "Budget.Amount.Range",
            description: $"Budget amount must be between {BudgetConstraint.Amount.Min} and {BudgetConstraint.Amount.Max}.");

        public static readonly Error DecimalPlacesError = Error.Validation(
            code: "Budget.Amount.DecimalPlaces",
            description: $"Budget amount must have at most {BudgetConstraint.Amount.DecimalPlaces} decimal places.");
    }

    #endregion
    #region Repository
    public static class Repository
    {
        public static Error NotFound(int year, int month) => Error.NotFound(
            code: "Budget.Repository.NotFound",
            description: $"Budget for year {year}, month {month} was not found.");

        public static Error NotFoundById(int id) => Error.NotFound(
            code: "Budget.Repository.NotFound",
            description: $"Budget with ID {id} was not found.");

        public static Error AlreadyExists(int id) => Error.Conflict(
            code: "Budget.Repository.AlreadyExists",
            description: $"Budget with ID {id} already exists.");
    }
    #endregion
}