using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Domain.Expenses;

[ExcludeFromCodeCoverage]
public static partial class ExpenseLogger
{
    #region Creation
    [LoggerMessage(
        EventId = 2001,
        Level = LogLevel.Information,
        Message = "Expense created successfully. ExpenseId: {ExpenseId}, Amount: {Amount}")]
    public static partial void LogExpenseCreationSuccess(
        this ILogger logger,
        Guid expenseId,
        decimal amount);

    [LoggerMessage(
        EventId = 2002,
        Level = LogLevel.Warning,
        Message = "Expense creation failed. Errors: {Errors}")]
    public static partial void LogExpenseCreationFailure(
        this ILogger logger,
        string errors);

    #endregion
    #region Update
    [LoggerMessage(
        EventId = 2003,
        Level = LogLevel.Information,
        Message = "Expense updated successfully. ExpenseId: {ExpenseId}")]
    public static partial void LogExpenseUpdateSuccess(
        this ILogger logger,
        Guid expenseId);

    [LoggerMessage(
        EventId = 2004,
        Level = LogLevel.Warning,
        Message = "Expense update failed. ExpenseId: {ExpenseId}, Errors: {Errors}")]
    public static partial void LogExpenseUpdateFailure(
        this ILogger logger,
        Guid expenseId,
        string errors);

    #endregion
    #region Delete
    [LoggerMessage(
        EventId = 2005,
        Level = LogLevel.Information,
        Message = "Expense deleted successfully. ExpenseId: {ExpenseId}")]
    public static partial void LogExpenseDeleteSuccess(
        this ILogger logger,
        Guid expenseId);

    [LoggerMessage(
        EventId = 2006,
        Level = LogLevel.Warning,
        Message = "Expense delete failed. ExpenseId: {ExpenseId}, Errors: {Errors}")]
    public static partial void LogExpenseDeleteFailure(
        this ILogger logger,
        Guid expenseId,
        string errors);

    #endregion
    #region List
    [LoggerMessage(
        EventId = 2007,
        Level = LogLevel.Information,
        Message = "Expense list retrieved successfully. Month: {Month}, Year: {Year}, Category: {Category}, Count: {Count}")]
    public static partial void LogExpenseListSuccess(
        this ILogger logger,
        int? month,
        int? year,
        string? category,
        int count);

    [LoggerMessage(
        EventId = 2008,
        Level = LogLevel.Warning,
        Message = "Expense list retrieval failed. Errors: {Errors}")]
    public static partial void LogExpenseListFailure(
        this ILogger logger,
        string errors);

    #endregion
    #region Summary
    [LoggerMessage(
        EventId = 2009,
        Level = LogLevel.Information,
        Message = "Expense summary calculated. Month: {Month}, Year: {Year}, Total: {Total}, Count: {Count}, BudgetExceeded: {BudgetExceeded}")]
    public static partial void LogExpenseSummarySuccess(
        this ILogger logger,
        int? month,
        int? year,
        decimal total,
        int count,
        bool budgetExceeded);

    [LoggerMessage(
        EventId = 2010,
        Level = LogLevel.Warning,
        Message = "Expense summary failed. Errors: {Errors}")]
    public static partial void LogExpenseSummaryFailure(
        this ILogger logger,
        string errors);
    #endregion

    #region Export
    [LoggerMessage(
        EventId = 2011,
        Level = LogLevel.Information,
        Message = "Expense export completed. Count: {Count}")]
    public static partial void LogExpenseExportSuccess(
        this ILogger logger,
        int count);

    [LoggerMessage(
        EventId = 2012,
        Level = LogLevel.Warning,
        Message = "Expense export failed. Errors: {Errors}")]
    public static partial void LogExpenseExportFailure(
        this ILogger logger,
        string errors);
    #endregion
}
