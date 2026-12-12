using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Domain.Categories;

[ExcludeFromCodeCoverage]
public static partial class CategoryLogger
{
    #region Creation
    [LoggerMessage(
        EventId = 5001,
        Level = LogLevel.Information,
        Message = "Category created successfully. CategoryId: {CategoryId}, Name: {Name}")]
    public static partial void LogCategoryCreationSuccess(
        this ILogger logger,
        int categoryId,
        string name);

    [LoggerMessage(
        EventId = 5002,
        Level = LogLevel.Warning,
        Message = "Category creation failed. Errors: {Errors}")]
    public static partial void LogCategoryCreationFailure(
        this ILogger logger,
        string errors);
    #endregion

    #region Update
    [LoggerMessage(
        EventId = 5003,
        Level = LogLevel.Information,
        Message = "Category updated successfully. CategoryId: {CategoryId}")]
    public static partial void LogCategoryUpdateSuccess(
        this ILogger logger,
        int categoryId);

    [LoggerMessage(
        EventId = 5004,
        Level = LogLevel.Warning,
        Message = "Category update failed. CategoryId: {CategoryId}, Errors: {Errors}")]
    public static partial void LogCategoryUpdateFailure(
        this ILogger logger,
        int categoryId,
        string errors);
    #endregion

    #region Delete
    [LoggerMessage(
        EventId = 5005,
        Level = LogLevel.Information,
        Message = "Category deleted successfully. CategoryId: {CategoryId}")]
    public static partial void LogCategoryDeleteSuccess(
        this ILogger logger,
        int categoryId);

    [LoggerMessage(
        EventId = 5006,
        Level = LogLevel.Warning,
        Message = "Category delete failed. CategoryId: {CategoryId}, Errors: {Errors}")]
    public static partial void LogCategoryDeleteFailure(
        this ILogger logger,
        int categoryId,
        string errors);
    #endregion

    #region List
    [LoggerMessage(
        EventId = 5007,
        Level = LogLevel.Information,
        Message = "Category list retrieved successfully. Count: {Count}")]
    public static partial void LogCategoryListSuccess(
        this ILogger logger,
        int count);

    [LoggerMessage(
        EventId = 5008,
        Level = LogLevel.Warning,
        Message = "Category list retrieval failed. Errors: {Errors}")]
    public static partial void LogCategoryListFailure(
        this ILogger logger,
        string errors);
    #endregion

    #region Summary
    [LoggerMessage(
        EventId = 5009,
        Level = LogLevel.Information,
        Message = "Category summary calculated. Count: {Count}, Total: {Total}")]
    public static partial void LogCategorySummarySuccess(
        this ILogger logger,
        int count,
        decimal total);

    [LoggerMessage(
        EventId = 5010,
        Level = LogLevel.Warning,
        Message = "Category summary failed. Errors: {Errors}")]
    public static partial void LogCategorySummaryFailure(
        this ILogger logger,
        string errors);
    #endregion
}