using AwesomeAssertions;

using ExpenseTracker.Application.Infrastructure.Repositories;

namespace ExpenseTracker.Unit.Test.Infrastructure.Repositories;

public sealed class JsonDataStoreOptionSpec
{
    #region Tests
    [Fact]
    public void SerializerOptions_ShouldHaveExpectedSettings()
    {
        JsonDataStoreOption.SerializerOptions.PropertyNameCaseInsensitive.Should().BeTrue();
        JsonDataStoreOption.SerializerOptions.WriteIndented.Should().BeTrue();
    }
    #endregion
}