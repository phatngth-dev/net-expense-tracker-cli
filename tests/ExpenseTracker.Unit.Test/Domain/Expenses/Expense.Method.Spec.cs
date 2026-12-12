using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Unit.Test.Domain.Expenses;

public sealed class ExpenseMethodSpec
{
    private static readonly Guid ExpenseId = Guid.Parse("99999999-9999-9999-9999-999999999999");
    private static readonly DateTime ExpenseDate = new(2024, 6, 15, 12, 30, 0);

    #region Tests
    [Fact]
    public void Add_ShouldReturnExpense()
    {
        var result = ExpenseMethod.Add(ExpenseId, "Lunch", 12.30m, ExpenseDate, "Food");

        result.IsError.Should().BeFalse();
        result.Value.Id.Should().Be(ExpenseId);
        result.Value.Description.Should().Be("Lunch");
        result.Value.Amount.Should().Be(12.30m);
        result.Value.Date.Should().Be(ExpenseDate);
        result.Value.Category.Should().Be("Food");
        result.Value.CreatedAt.Should().Be(result.Value.UpdatedAt);
        result.Value.CreatedAt.Should().NotBe(default(DateTime));
    }

    [Fact]
    public void Update_ShouldReturnExpense()
    {
        var result = ExpenseMethod.Update(ExpenseId, "Dinner", 25.50m, ExpenseDate, "Travel");

        result.IsError.Should().BeFalse();
        result.Value.Id.Should().Be(ExpenseId);
        result.Value.Description.Should().Be("Dinner");
        result.Value.Amount.Should().Be(25.50m);
        result.Value.Date.Should().Be(ExpenseDate);
        result.Value.Category.Should().Be("Travel");
        result.Value.CreatedAt.Should().Be(result.Value.UpdatedAt);
        result.Value.CreatedAt.Should().NotBe(default(DateTime));
    }

    [Fact]
    public void Delete_ShouldSucceed()
    {
        var result = ExpenseMethod.Delete(ExpenseId);

        result.IsError.Should().BeFalse();
    }
    #endregion
}
