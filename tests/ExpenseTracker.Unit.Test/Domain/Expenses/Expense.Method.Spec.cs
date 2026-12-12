using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Unit.Test.Domain.Expenses;

public sealed class ExpenseMethodSpec
{
    private static readonly Guid ExpenseId = Guid.Parse("99999999-9999-9999-9999-999999999999");
    private static readonly DateTime ExpenseDate = new(2024, 6, 15, 12, 30, 0);

    #region Cases
    public static TheoryData<Guid, string, decimal, DateTime, string, string> InvalidCases => new()
    {
        { Guid.Empty, "Lunch", 12.30m, ExpenseDate, "Food", ExpenseError.Id.Invalid.Code },
        { ExpenseId, "", 12.30m, ExpenseDate, "Food", ExpenseError.Description.EmptyError.Code },
        { ExpenseId, new string('a', ExpenseConstraint.Description.Length.Max + 1), 12.30m, ExpenseDate, "Food", ExpenseError.Description.LengthError.Code },
        { ExpenseId, "Lunch", -1m, ExpenseDate, "Food", ExpenseError.Amount.OutOfRangeError.Code },
        { ExpenseId, "Lunch", 10.999m, ExpenseDate, "Food", ExpenseError.Amount.DecimalPlacesError.Code },
        { ExpenseId, "Lunch", 12.30m, ExpenseDate, "", ExpenseError.Category.LengthError.Code },
        { ExpenseId, "Lunch", 12.30m, ExpenseDate, new string('a', ExpenseConstraint.Category.Length.Max + 1), ExpenseError.Category.LengthError.Code },
        { ExpenseId, "Lunch", 12.30m, default(DateTime), "Food", CalendarError.Date.EmptyError.Code }
    };
    #endregion

    #region Tests
    [Fact]
    public void Add_ValidParameters_ShouldReturnExpense()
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
    public void Update_ValidParameters_ShouldReturnExpense()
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

    [Theory]
    [MemberData(nameof(InvalidCases))]
    public void Add_InvalidParameters_ShouldReturnExpectedError(
        Guid id,
        string description,
        decimal amount,
        DateTime date,
        string category,
        string expectedCode)
    {
        var result = ExpenseMethod.Add(id, description, amount, date, category);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(expectedCode);
    }

    [Theory]
    [MemberData(nameof(InvalidCases))]
    public void Update_InvalidParameters_ShouldReturnExpectedError(
        Guid id,
        string description,
        decimal amount,
        DateTime date,
        string category,
        string expectedCode)
    {
        var result = ExpenseMethod.Update(id, description, amount, date, category);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(expectedCode);
    }

    [Fact]
    public void Add_InvalidIdAndDescription_ShouldReportIdFirst()
    {
        var result = ExpenseMethod.Add(Guid.Empty, "", -1m, default, "");

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Id.Invalid.Code);
    }

    [Fact]
    public void Add_InvalidDescriptionAndAmount_ShouldReportDescriptionFirst()
    {
        var result = ExpenseMethod.Add(ExpenseId, "", -1m, default, "");

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Description.EmptyError.Code);
    }

    [Fact]
    public void Delete_ValidId_ShouldSucceed()
    {
        var result = ExpenseMethod.Delete(ExpenseId);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void Delete_EmptyId_ShouldReturnInvalidError()
    {
        var result = ExpenseMethod.Delete(Guid.Empty);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Id.Invalid.Code);
    }
    #endregion
}
