using ErrorOr;

namespace ExpenseTracker.Application.Infrastructure.Repositories;

internal static class DataStoreFile
{
    public static async Task<ErrorOr<string?>> ReadTextAsync(
        string path,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!File.Exists(path))
            {
                DataStoreCache.Invalidate(path);
                return (string?)null;
            }

            var stampBefore = GetStamp(path);
            if (DataStoreCache.TryGet(
                    path,
                    stampBefore.LastWriteTimeUtc,
                    stampBefore.Length,
                    out var cachedContent))
            {
                return cachedContent;
            }

            var content = await File.ReadAllTextAsync(path, cancellationToken);
            var stampAfter = GetStamp(path);
            if (stampAfter == stampBefore)
            {
                DataStoreCache.Set(
                    path,
                    content,
                    stampAfter.LastWriteTimeUtc,
                    stampAfter.Length);
            }

            return content;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return JsonDataStoreError.IoFailure;
        }
    }

    public static async Task<ErrorOr<Success>> WriteTextAtomicAsync(
        string path,
        string content,
        CancellationToken cancellationToken)
    {
        var temporaryPath = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await File.WriteAllTextAsync(temporaryPath, content, cancellationToken);
            File.Move(temporaryPath, path, overwrite: true);

            var stamp = GetStamp(path);
            DataStoreCache.Set(path, content, stamp.LastWriteTimeUtc, stamp.Length);
            return Result.Success;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return JsonDataStoreError.IoFailure;
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }

    private static (DateTime LastWriteTimeUtc, long Length) GetStamp(string path)
    {
        var fileInfo = new FileInfo(path);
        fileInfo.Refresh();
        return (fileInfo.LastWriteTimeUtc, fileInfo.Length);
    }
}