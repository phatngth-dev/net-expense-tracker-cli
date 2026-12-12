using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Unit.Test.Domain.Expenses;

public sealed class ExpenseConstantsSpec
{
    #region Constraints
    [Fact]
    public void Constraint_ShouldHaveExpectedValues()
    {
        ExpenseConstraint.Description.Length.Max.Should().Be(100);

        ExpenseConstraint.Amount.Min.Should().Be(0.0m);
        ExpenseConstraint.Amount.Max.Should().Be(1000000m);
        ExpenseConstraint.Amount.DecimalPlaces.Should().Be(2);

        ExpenseConstraint.Category.Length.Min.Should().Be(1);
        ExpenseConstraint.Category.Length.Max.Should().Be(50);
    }

    #endregion
    #region Messages
    [Fact]
    public void Message_ShouldHaveExpectedTemplates()
    {
        ExpenseMessage.Added.Should().Be("Expense added successfully (ID : {0}).");
        ExpenseMessage.Updated.Should().Be("Expense updated successfully (ID : {0}).");
        ExpenseMessage.Deleted.Should().Be("Expense deleted successfully (ID : {0}).");
    }

    [Theory]
    [InlineData("Expense added successfully (ID : 7).")]
    public void Message_Added_ShouldFormatId(string expected)
    {
        string.Format(ExpenseMessage.Added, 7).Should().Be(expected);
    }

    [Fact]
    public void Message_Updated_ShouldFormatId()
    {
        string.Format(ExpenseMessage.Updated, 7)
            .Should().Be("Expense updated successfully (ID : 7).");
    }

    [Fact]
    public void Message_Deleted_ShouldFormatId()
    {
        string.Format(ExpenseMessage.Deleted, 7)
            .Should().Be("Expense deleted successfully (ID : 7).");
    }
    #endregion
}
