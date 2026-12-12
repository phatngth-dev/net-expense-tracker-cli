using AwesomeAssertions;

using ExpenseTracker.Application.Infrastructure.Storages;

namespace ExpenseTracker.Unit.Test.Infrastructure.Storages;

public sealed class ExpenseTrackerStorageServiceSpec
{
    private static string CreateTempDirectory() =>
        Path.Combine(Path.GetTempPath(), $"expense-tracker-tests-{42:N}");

    private static void WithEnvironmentVariable(
        string name,
        string? value,
        Action action)
    {
        var original = Environment.GetEnvironmentVariable(name);
        try
        {
            Environment.SetEnvironmentVariable(name, value);
            action();
        }
        finally
        {
            Environment.SetEnvironmentVariable(name, original);
        }
    }

    #region Cases
    public static TheoryData<string> InvalidFileNameCases => new()
    {
        "../evil.json",
        "sub/data.json",
        "sub\\data.json",
        "/absolute.json",
        "..",
        "bad:name.json"
    };

    public static TheoryData<string?> DefaultFileNameCases => new()
    {
        { (string?)null },
        { "   " }
    };
    #endregion

    #region Tests
    [Fact]
    public void GetDataFilePath_DefaultEnvironmentVariableSet_ShouldUseItsDirectory()
    {
        var directory = CreateTempDirectory();
        var service = new ExpenseTrackerStorageService();

        WithEnvironmentVariable(
            ExpenseTrackerStorageDefault.EnvironmentVariable.Default,
            directory,
            () =>
            {
                var result = service.GetDataFilePath();

                result.IsError.Should().BeFalse();
                result.Value.Should().Be(
                    Path.GetFullPath(Path.Combine(directory, ExpenseTrackerStorageDefault.FileName.Default)));
            });
    }

    [Fact]
    public void GetDataFilePath_CustomEnvironmentVariableName_ShouldUseItsValue()
    {
        var directory = CreateTempDirectory();
        var variableName = $"EXPENSE_TRACKER_TEST_DIR_{42:N}";
        var service = new ExpenseTrackerStorageService();

        WithEnvironmentVariable(
            variableName,
            directory,
            () =>
            {
                var result = service.GetDataFilePath(variableName);

                result.IsError.Should().BeFalse();
                result.Value.Should().Be(
                    Path.GetFullPath(Path.Combine(directory, ExpenseTrackerStorageDefault.FileName.Default)));
            });
    }

    [Fact]
    public void GetDataFilePath_DirectPath_ShouldUseIt()
    {
        var directory = CreateTempDirectory();
        var service = new ExpenseTrackerStorageService();

        var result = service.GetDataFilePath(directory);

        result.IsError.Should().BeFalse();
        result.Value.Should().Be(
            Path.GetFullPath(Path.Combine(directory, ExpenseTrackerStorageDefault.FileName.Default)));
    }

    [Fact]
    public void GetDataFilePath_UnsetEnvironmentVariable_ShouldUsePlatformDefault()
    {
        var service = new ExpenseTrackerStorageService();
        var expected = Path.GetFullPath(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            ExpenseTrackerStorageDefault.FolderName.Default,
            ExpenseTrackerStorageDefault.FileName.Default));

        var result = service.GetDataFilePath($"EXPENSE_TRACKER_TEST_UNSET_{42:N}");

        result.IsError.Should().BeFalse();
        result.Value.Should().Be(expected);
    }

    [Fact]
    public void GetDataFilePath_CustomFileName_ShouldUseIt()
    {
        var directory = CreateTempDirectory();
        var service = new ExpenseTrackerStorageService();

        var result = service.GetDataFilePath(directory, "custom.json");

        result.IsError.Should().BeFalse();
        result.Value.Should().Be(Path.GetFullPath(Path.Combine(directory, "custom.json")));
    }

    [Theory]
    [MemberData(nameof(DefaultFileNameCases))]
    public void GetDataFilePath_NoFileName_ShouldUseDefaultFileName(string? fileName)
    {
        var directory = CreateTempDirectory();
        var service = new ExpenseTrackerStorageService();

        var result = service.GetDataFilePath(directory, fileName);

        result.IsError.Should().BeFalse();
        result.Value.Should().EndWith(ExpenseTrackerStorageDefault.FileName.Default);
    }

    [Theory]
    [MemberData(nameof(InvalidFileNameCases))]
    public void GetDataFilePath_InvalidFileName_ShouldReturnInvalidFileNameError(string fileName)
    {
        var service = new ExpenseTrackerStorageService();

        var result = service.GetDataFilePath(CreateTempDirectory(), fileName);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseTrackerStorageError.FileName.Invalid.Code);
    }

    [Fact]
    public void GetDataFilePath_RelativeEnvironmentDirectory_ShouldReturnInvalidDirectoryError()
    {
        var variableName = $"EXPENSE_TRACKER_TEST_REL_{42:N}";
        var service = new ExpenseTrackerStorageService();

        WithEnvironmentVariable(
            variableName,
            "relative/path",
            () =>
            {
                var result = service.GetDataFilePath(variableName);

                result.IsError.Should().BeTrue();
                result.FirstError.Code.Should().Be(
                    ExpenseTrackerStorageError.Directory.Invalid.Code);
            });
    }

    [Fact]
    public void GetDataFilePath_InvalidEnvironmentVariableName_ShouldReturnInvalidDirectoryError()
    {
        var service = new ExpenseTrackerStorageService();

        var result = service.GetDataFilePath("BAD=NAME");

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseTrackerStorageError.Directory.Invalid.Code);
    }
    #endregion
}