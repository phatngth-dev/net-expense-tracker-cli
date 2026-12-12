using Microsoft.Extensions.Configuration;

namespace ExpenseTracker.Application.Infrastructure.Storages;

public enum StorageMode
{
    Json,
    Csv,
    Text
}

public static class StorageModeResolver
{
    public const string ConfigurationKey = "Storage:Mode";

    public static StorageMode Resolve(IConfiguration configuration) =>
        Enum.TryParse<StorageMode>(configuration[ConfigurationKey], ignoreCase: true, out var mode)
            ? mode
            : StorageMode.Json;

    public static string GetExtension(StorageMode mode) =>
        mode switch
        {
            StorageMode.Csv => ".csv",
            StorageMode.Text => ".txt",
            _ => ".json"
        };

    public static char GetDelimiter(StorageMode mode) =>
        mode is StorageMode.Text ? '|' : ',';
}