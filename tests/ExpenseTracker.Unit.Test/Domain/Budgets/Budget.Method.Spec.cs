using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Budgets;

namespace ExpenseTracker.Unit.Test.Domain.Budgets;

public sealed class BudgetMethodSpec
{
    #region Tests
    [Fact]
    public void Add_ShouldReturnBudget()
    {
        var result = BudgetMethod.Add(7, 2024, 6, 500m);

        result.IsError.Should().BeFalse();
        result.Value.Id.Should().Be(7);
        result.Value.Year.Should().Be(2024);
        result.Value.Month.Should().Be(6);
        result.Value.Amount.Should().Be(500m);
        result.Value.CreatedAt.Should().Be(result.Value.UpdatedAt);
        result.Value.CreatedAt.Should().NotBe(default(DateTime));
    }

    [Fact]
    public void Update_ShouldReturnBudget()
    {
        var result = BudgetMethod.Update(7, 2024, 6, 750.50m);

        result.IsError.Should().BeFalse();
        result.Value.Id.Should().Be(7);
        result.Value.Year.Should().Be(2024);
        result.Value.Month.Should().Be(6);
        result.Value.Amount.Should().Be(750.50m);
        result.Value.CreatedAt.Should().Be(result.Value.UpdatedAt);
        result.Value.CreatedAt.Should().NotBe(default(DateTime));
    }

    [Fact]
    public void Delete_ShouldSucceed()
    {
        var result = BudgetMethod.Delete(2024, 6);

        result.IsError.Should().BeFalse();
    }
    #endregion
}