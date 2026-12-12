using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Budgets;

namespace ExpenseTracker.Unit.Test.Domain.Budgets;

public sealed class BudgetSpec
{
    private static readonly DateTime CreatedAt = new(2024, 6, 1, 9, 0, 0);
    private static readonly DateTime UpdatedAt = new(2024, 6, 2, 10, 0, 0);

    #region Tests
    [Fact]
    public void Budget_Properties_ShouldHoldAssignedValues()
    {
        var budget = new Budget
        {
            Year = 2024,
            Month = 6,
            Amount = 500.00m,
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt
        };

        budget.Year.Should().Be(2024);
        budget.Month.Should().Be(6);
        budget.Amount.Should().Be(500.00m);
        budget.CreatedAt.Should().Be(CreatedAt);
        budget.UpdatedAt.Should().Be(UpdatedAt);
    }

    [Fact]
    public void Budget_DefaultInstance_ShouldHaveDefaultValues()
    {
        var budget = new Budget();

        budget.Year.Should().Be(0);
        budget.Month.Should().Be(0);
        budget.Amount.Should().Be(0m);
        budget.CreatedAt.Should().Be(default(DateTime));
        budget.UpdatedAt.Should().Be(default(DateTime));
    }

    [Fact]
    public void Budget_Properties_ShouldBeSettable()
    {
        var budget = new Budget
        {
            Year = 2024,
            Month = 6,
            Amount = 500.00m,
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt
        };
        var newUpdatedAt = new DateTime(2025, 1, 2, 10, 0, 0);

        budget.Year = 2025;
        budget.Month = 1;
        budget.Amount = 750.50m;
        budget.UpdatedAt = newUpdatedAt;

        budget.Year.Should().Be(2025);
        budget.Month.Should().Be(1);
        budget.Amount.Should().Be(750.50m);
        budget.CreatedAt.Should().Be(CreatedAt);
        budget.UpdatedAt.Should().Be(newUpdatedAt);
    }
    #endregion
}
