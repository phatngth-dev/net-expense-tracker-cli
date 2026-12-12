using System.Collections.Concurrent;

namespace ExpenseTracker.Application.Infrastructure.Repositories;

internal static class DataStoreCache
{
    private sealed record Entry(string Json, DateTime LastWriteTimeUtc, long Length);

    private static readonly ConcurrentDictionary<string, Entry> Entries = new(
        OperatingSystem.IsWindows()
            ? StringComparer.OrdinalIgnoreCase
            : StringComparer.Ordinal);

    public static bool TryGet(
        string path,
        DateTime lastWriteTimeUtc,
        long length,
        out string json)
    {
        if (Entries.TryGetValue(path, out var entry) &&
            entry.LastWriteTimeUtc == lastWriteTimeUtc &&
            entry.Length == length)
        {
            json = entry.Json;
            return true;
        }

        json = string.Empty;
        return false;
    }

    public static void Set(string path, string json, DateTime lastWriteTimeUtc, long length) =>
        Entries[path] = new Entry(json, lastWriteTimeUtc, length);

    public static void Invalidate(string path) =>
        Entries.TryRemove(path, out _);
}