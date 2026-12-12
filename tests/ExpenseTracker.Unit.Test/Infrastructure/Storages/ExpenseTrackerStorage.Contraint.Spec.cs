using AwesomeAssertions;

using ExpenseTracker.Application.Infrastructure.Storages;

namespace ExpenseTracker.Unit.Test.Infrastructure.Storages;

public sealed class ExpenseTrackerStorageConstraintSpec
{
    #region Tests
    [Fact]
    public void Constraint_ShouldHaveExpectedValues()
    {
        ExpenseTrackerStorageConstraint.EnvironmentVariableName.MaxLength.Should().Be(128);
        ExpenseTrackerStorageConstraint.FileName.MaxLength.Should().Be(255);
    }
    #endregion
}