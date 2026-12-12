using System.Text.Json;

namespace ExpenseTracker.Application.Infrastructure.Repositories;

public static class JsonDataStoreOption
{
    #region Serializer
    public static JsonSerializerOptions SerializerOptions { get; } = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };
    #endregion
}