using System.Text.Json;

using ErrorOr;

namespace ExpenseTracker.Application.Infrastructure.Repositories;

internal static class JsonDataStore
{
    public static async Task<ErrorOr<List<T>>> LoadAsync<T>(
        string path,
        CancellationToken cancellationToken)
    {
        var contentResult = await DataStoreFile.ReadTextAsync(path, cancellationToken);
        if (contentResult.IsError)
        {
            return contentResult.Errors;
        }

        var content = contentResult.Value;
        if (string.IsNullOrWhiteSpace(content))
        {
            return new List<T>();
        }

        return Deserialize<T>(content);
    }

    public static async Task<ErrorOr<Success>> SaveAsync<T>(
        string path,
        IReadOnlyList<T> items,
        CancellationToken cancellationToken)
    {
        string json;
        try
        {
            json = JsonSerializer.Serialize(items, JsonDataStoreOption.SerializerOptions);
        }
        catch (JsonException)
        {
            return JsonDataStoreError.IoFailure;
        }

        return await DataStoreFile.WriteTextAtomicAsync(path, json, cancellationToken);
    }

    private static ErrorOr<List<T>> Deserialize<T>(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<List<T>>(json, JsonDataStoreOption.SerializerOptions)
                ?? new List<T>();
        }
        catch (JsonException)
        {
            return JsonDataStoreError.CorruptData;
        }
    }
}