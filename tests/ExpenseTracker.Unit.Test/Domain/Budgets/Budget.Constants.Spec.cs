using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Budgets;

namespace ExpenseTracker.Unit.Test.Domain.Budgets;

public sealed class BudgetConstantsSpec
{
    #region Constraints
    [Fact]
    public void Constraint_ShouldHaveExpectedValues()
    {
        BudgetConstraint.Amount.Min.Should().Be(0.0m);
        BudgetConstraint.Amount.Max.Should().Be(1000000m);
        BudgetConstraint.Amount.DecimalPlaces.Should().Be(2);
    }

    #endregion
    #region Messages
    [Fact]
    public void Message_ShouldHaveExpectedTemplates()
    {
        BudgetMessage.Remaining.Should().Be("Budget: {0} (remaining: {1})");
        BudgetMessage.Exceeded.Should().Be("Budget exceeded by {0} (budget: {1}, spent: {2}).");
        BudgetMessage.Set.Should().Be("Budget for {0} set to {1}.");
        BudgetMessage.Removed.Should().Be("Budget for {0} removed.");
        BudgetMessage.NoBudgetsFound.Should().Be("No budgets found.");
    }

    [Fact]
    public void Message_Remaining_ShouldFormatBudgetAndRemaining()
    {
        string.Format(BudgetMessage.Remaining, 500m, 300m)
            .Should().Be("Budget: 500 (remaining: 300)");
    }

    [Fact]
    public void Message_Exceeded_ShouldFormatExceededBudgetAndSpent()
    {
        string.Format(BudgetMessage.Exceeded, 100m, 500m, 600m)
            .Should().Be("Budget exceeded by 100 (budget: 500, spent: 600).");
    }

    [Fact]
    public void Message_Set_ShouldFormatPeriodAndAmount()
    {
        string.Format(BudgetMessage.Set, "2024-06", 500m)
            .Should().Be("Budget for 2024-06 set to 500.");
    }

    [Fact]
    public void Message_Removed_ShouldFormatPeriod()
    {
        string.Format(BudgetMessage.Removed, "2024-06")
            .Should().Be("Budget for 2024-06 removed.");
    }
    #endregion
}
