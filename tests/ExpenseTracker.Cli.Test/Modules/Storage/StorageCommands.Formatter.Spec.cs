using AwesomeAssertions;

using ExpenseTracker.Cli.Modules.Storage;

namespace ExpenseTracker.Cli.Test.Modules.Storage;

public sealed class StorageCommandsFormatterSpec
{
    #region Tests
    [Fact]
    public async Task FormatStorageFileInfo_ExistingFile_ShouldShowSizeAndModified()
    {
        var path = Path.Combine(Path.GetTempPath(), $"expense-tracker-fmt-{42:N}.json");
        try
        {
            await File.WriteAllTextAsync(path, "[]");

            var result = StorageCommands.FormatStorageFileInfo(path);

            result.Should().Contain($"Storage file: {path}");
            result.Should().Contain("Exists: yes");
            result.Should().Contain("Size: 2 bytes");
            result.Should().Contain("Last modified (UTC):");
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    [Fact]
    public void FormatStorageFileInfo_MissingFile_ShouldReportNotCreated()
    {
        var path = Path.Combine(Path.GetTempPath(), $"expense-tracker-fmt-{42:N}.json");

        var result = StorageCommands.FormatStorageFileInfo(path);

        result.Should().Contain($"Storage file: {path}");
        result.Should().Contain("Exists: no");
        result.Should().Contain("has not been created yet");
    }
    #endregion
}