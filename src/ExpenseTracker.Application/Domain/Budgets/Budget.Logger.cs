using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Domain.Budgets;

[ExcludeFromCodeCoverage]
public static partial class BudgetLogger
{
    #region Set
    [LoggerMessage(
        EventId = 3001,
        Level = LogLevel.Information,
        Message = "Budget set successfully. Year: {Year}, Month: {Month}, Amount: {Amount}")]
    public static partial void LogBudgetSetSuccess(
        this ILogger logger,
        int year,
        int month,
        decimal amount);

    [LoggerMessage(
        EventId = 3002,
        Level = LogLevel.Warning,
        Message = "Budget set failed. Year: {Year}, Month: {Month}, Errors: {Errors}")]
    public static partial void LogBudgetSetFailure(
        this ILogger logger,
        int year,
        int month,
        string errors);

    #endregion
    #region Delete
    [LoggerMessage(
        EventId = 3003,
        Level = LogLevel.Information,
        Message = "Budget deleted successfully. Year: {Year}, Month: {Month}")]
    public static partial void LogBudgetDeleteSuccess(
        this ILogger logger,
        int year,
        int month);

    [LoggerMessage(
        EventId = 3004,
        Level = LogLevel.Warning,
        Message = "Budget delete failed. Year: {Year}, Month: {Month}, Errors: {Errors}")]
    public static partial void LogBudgetDeleteFailure(
        this ILogger logger,
        int year,
        int month,
        string errors);

    #endregion
    #region List
    [LoggerMessage(
        EventId = 3005,
        Level = LogLevel.Information,
        Message = "Budget list retrieved successfully. Count: {Count}")]
    public static partial void LogBudgetListSuccess(
        this ILogger logger,
        int count);

    [LoggerMessage(
        EventId = 3006,
        Level = LogLevel.Warning,
        Message = "Budget list retrieval failed. Errors: {Errors}")]
    public static partial void LogBudgetListFailure(
        this ILogger logger,
        string errors);

    #endregion
    #region Status
    [LoggerMessage(
        EventId = 3007,
        Level = LogLevel.Information,
        Message = "Budget status calculated. Year: {Year}, Month: {Month}, Amount: {Amount}, SpentAmount: {SpentAmount}, Remaining: {Remaining}, BudgetExceeded: {BudgetExceeded}")]
    public static partial void LogBudgetStatusSuccess(
        this ILogger logger,
        int year,
        int month,
        decimal amount,
        decimal spentAmount,
        decimal remaining,
        bool budgetExceeded);

    [LoggerMessage(
        EventId = 3008,
        Level = LogLevel.Warning,
        Message = "Budget status failed. Year: {Year}, Month: {Month}, Errors: {Errors}")]
    public static partial void LogBudgetStatusFailure(
        this ILogger logger,
        int year,
        int month,
        string errors);
    #endregion

    #region Update
    [LoggerMessage(
        EventId = 3009,
        Level = LogLevel.Information,
        Message = "Budget updated successfully. Year: {Year}, Month: {Month}, Amount: {Amount}")]
    public static partial void LogBudgetUpdateSuccess(
        this ILogger logger,
        int year,
        int month,
        decimal amount);

    [LoggerMessage(
        EventId = 3010,
        Level = LogLevel.Warning,
        Message = "Budget update failed. Year: {Year}, Month: {Month}, Errors: {Errors}")]
    public static partial void LogBudgetUpdateFailure(
        this ILogger logger,
        int year,
        int month,
        string errors);
    #endregion

    #region Summary
    [LoggerMessage(
        EventId = 3011,
        Level = LogLevel.Information,
        Message = "Budget summary calculated. Year: {Year}, Total: {Total}, Count: {Count}")]
    public static partial void LogBudgetSummarySuccess(
        this ILogger logger,
        int? year,
        decimal total,
        int count);

    [LoggerMessage(
        EventId = 3012,
        Level = LogLevel.Warning,
        Message = "Budget summary failed. Errors: {Errors}")]
    public static partial void LogBudgetSummaryFailure(
        this ILogger logger,
        string errors);
    #endregion
}
