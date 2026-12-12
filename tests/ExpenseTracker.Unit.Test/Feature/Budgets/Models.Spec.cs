using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Feature.Budgets;

namespace ExpenseTracker.Unit.Test.Feature.Budgets;

public sealed class BudgetModelsSpec
{
    #region Tests
    [Fact]
    public void BudgetModel_FromDomain_ShouldMapAllFields()
    {
        var createdAt = new DateTime(2024, 6, 1, 9, 0, 0);
        var updatedAt = new DateTime(2024, 6, 2, 10, 0, 0);
        var budget = new Budget
        {
            Year = 2024,
            Month = 6,
            Amount = 500m,
            CreatedAt = createdAt,
            UpdatedAt = updatedAt
        };

        var model = BudgetModel.FromDomain(budget);

        model.Year.Should().Be(2024);
        model.Month.Should().Be(6);
        model.Amount.Should().Be(500m);
        model.CreatedAt.Should().Be(createdAt);
        model.UpdatedAt.Should().Be(updatedAt);
    }
    #endregion
}
