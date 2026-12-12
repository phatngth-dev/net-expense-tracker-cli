using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Infrastructure.Storages;

[ExcludeFromCodeCoverage]
public static partial class ExpenseTrackerStorageLogger
{
    #region PathResolution
    [LoggerMessage(
        EventId = 4001,
        Level = LogLevel.Information,
        Message = "Storage data file path resolved. Path: {Path}")]
    public static partial void LogStoragePathResolvedSuccess(
        this ILogger logger,
        string path);

    [LoggerMessage(
        EventId = 4002,
        Level = LogLevel.Warning,
        Message = "Storage data file path resolution failed. Errors: {Errors}")]
    public static partial void LogStoragePathResolutionFailure(
        this ILogger logger,
        string errors);
    #endregion
}