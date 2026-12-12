using ErrorOr;

namespace ExpenseTracker.Application.Infrastructure.Storages;

public sealed class ExpenseTrackerStorageService : IExpenseTrackerStorage
{
    #region Methods
    public ErrorOr<string> GetDataFilePath(string? pathEnv = null, string? fileName = null)
    {
        var resolvedFileName = string.IsNullOrWhiteSpace(fileName)
            ? ExpenseTrackerStorageDefault.FileName.Default
            : fileName;
        if (!IsValidFileName(resolvedFileName))
        {
            return ExpenseTrackerStorageError.FileName.Invalid;
        }

        var baseDirectoryResult = ResolveBaseDirectory(pathEnv);
        if (baseDirectoryResult.IsError)
        {
            return baseDirectoryResult.Errors;
        }

        var fullBaseDirectory = baseDirectoryResult.Value;
        var fullPath = Path.GetFullPath(Path.Combine(fullBaseDirectory, resolvedFileName));
        var comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;
        var basePrefix = fullBaseDirectory.TrimEnd(
            Path.DirectorySeparatorChar,
            Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!fullPath.StartsWith(basePrefix, comparison))
        {
            return ExpenseTrackerStorageError.FileName.Invalid;
        }

        return fullPath;
    }
    #endregion

    #region Helpers
    private static ErrorOr<string> ResolveBaseDirectory(string? pathEnv)
    {
        var directoryResult = ResolveConfiguredDirectory(pathEnv);
        if (directoryResult.IsError)
        {
            return directoryResult.Errors;
        }

        var directory = directoryResult.Value;
        if (directory is not null)
        {
            return ValidateDirectory(directory);
        }

        var defaultDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            ExpenseTrackerStorageDefault.FolderName.Default);
        if (string.IsNullOrWhiteSpace(defaultDirectory))
        {
            return ExpenseTrackerStorageError.Directory.Invalid;
        }

        return Path.GetFullPath(defaultDirectory);
    }

    private static ErrorOr<string?> ResolveConfiguredDirectory(string? pathEnv)
    {
        if (string.IsNullOrWhiteSpace(pathEnv))
        {
            return Environment.GetEnvironmentVariable(ExpenseTrackerStorageDefault.EnvironmentVariable.Default);
        }

        var trimmed = pathEnv.Trim();
        if (trimmed.Contains('\0'))
        {
            return ExpenseTrackerStorageError.Directory.Invalid;
        }

        // A value containing a directory separator (or rooted) is a direct
        // directory path; a bare token is an environment variable name.
        if (trimmed.Contains('/') || trimmed.Contains('\\') || Path.IsPathRooted(trimmed))
        {
            return trimmed;
        }

        if (!IsValidEnvironmentVariableName(trimmed))
        {
            return ExpenseTrackerStorageError.Directory.Invalid;
        }

        return Environment.GetEnvironmentVariable(trimmed);
    }

    private static ErrorOr<string> ValidateDirectory(string directory)
    {
        var trimmed = directory.Trim();
        if (trimmed.Length == 0 ||
            trimmed.Contains('\0') ||
            !Path.IsPathRooted(trimmed))
        {
            return ExpenseTrackerStorageError.Directory.Invalid;
        }

        return Path.GetFullPath(trimmed);
    }

    private static bool IsValidFileName(string fileName)
    {
        if (fileName.Length == 0 ||
            fileName.Length > ExpenseTrackerStorageConstraint.FileName.MaxLength ||
            fileName is "." or ".." ||
            Path.IsPathRooted(fileName) ||
            fileName.Contains('/') ||
            fileName.Contains('\\') ||
            fileName.Contains('\0'))
        {
            return false;
        }

        return fileName.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 &&
            fileName.IndexOfAny(['<', '>', ':', '"', '|', '?', '*']) < 0;
    }

    private static bool IsValidEnvironmentVariableName(string name) =>
        name.Length is > 0 and <= ExpenseTrackerStorageConstraint.EnvironmentVariableName.MaxLength &&
        !name.Contains('=') &&
        !name.Any(char.IsWhiteSpace);
    #endregion
}