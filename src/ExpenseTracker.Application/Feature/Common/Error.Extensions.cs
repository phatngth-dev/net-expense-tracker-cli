using ErrorOr;

namespace ExpenseTracker.Application.Feature.Common;

public static class ErrorExtensions
{
    #region Methods
    public static string FormatErrors(this IEnumerable<Error>? errors) =>
        errors is null
            ? string.Empty
            : string.Join(", ", errors.Select(error => $"{error.Code}: {error.Description}"));
    #endregion
}
