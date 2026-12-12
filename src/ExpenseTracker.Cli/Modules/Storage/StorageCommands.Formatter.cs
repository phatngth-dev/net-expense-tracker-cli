using System.Globalization;

namespace ExpenseTracker.Cli.Modules.Storage;

public static partial class StorageCommands
{
    #region Formatting
    public static string FormatStorageFileInfo(string path)
    {
        var fileInfo = new FileInfo(path);
        return fileInfo.Exists
            ? string.Format(
                CultureInfo.InvariantCulture,
                Constants.Commands.Info.Results.ExistingFileInfo,
                path,
                fileInfo.Length,
                fileInfo.LastWriteTimeUtc.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture))
            : string.Format(CultureInfo.InvariantCulture, Constants.Commands.Info.Results.MissingFileInfo, path);
    }
    #endregion
}