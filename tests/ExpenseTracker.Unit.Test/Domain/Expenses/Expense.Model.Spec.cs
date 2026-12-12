using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Common;
using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Unit.Test.Domain.Expenses;

public sealed class ExpenseModelSpec
{
    private static readonly Guid ExpenseId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly DateTime ExpenseDate = new(2024, 6, 15, 12, 30, 0);

    private static Expense CreateExpense(
        DateTime? date = null,
        string category = "Food") => new()
        {
            Id = ExpenseId,
            Description = "Lunch",
            Amount = 12.30m,
            Date = date ?? ExpenseDate,
            Category = category
        };

    #region Cases
    public static TheoryData<int> InvalidMonthCases => new() { -1, 0, 13, 100 };

    public static TheoryData<int> InvalidYearCases => new() { -1, 0, 10000 };

    public static TheoryData<int> InvalidDayCases => new() { -1, 0, 32, 100 };

    public static TheoryData<ExpenseFilter, bool> MatchingCases => new()
    {
        // No criteria set: everything matches.
        { ExpenseFilter.All, true },
        { new ExpenseFilter(), true },
        // Single date criteria.
        { new ExpenseFilter(Month: 6), true },
        { new ExpenseFilter(Month: 7), false },
        { new ExpenseFilter(Year: 2024), true },
        { new ExpenseFilter(Year: 2023), false },
        { new ExpenseFilter(Day: 15), true },
        { new ExpenseFilter(Day: 16), false },
        // Category criteria: exact after trimming, case-insensitive.
        { new ExpenseFilter(Category: "Food"), true },
        { new ExpenseFilter(Category: "food"), true },
        { new ExpenseFilter(Category: "FOOD"), true },
        { new ExpenseFilter(Category: "  Food  "), true },
        { new ExpenseFilter(Category: "Travel"), false },
        { new ExpenseFilter(Category: "Foods"), false },
        // Null / empty / whitespace category means "no category filter".
        { new ExpenseFilter(Category: null), true },
        { new ExpenseFilter(Category: ""), true },
        { new ExpenseFilter(Category: "   "), true },
        // All criteria set.
        { new ExpenseFilter(Month: 6, Year: 2024, Day: 15, Category: "Food"), true },
        { new ExpenseFilter(Month: 7, Year: 2024, Day: 15, Category: "Food"), false },
        { new ExpenseFilter(Month: 6, Year: 2023, Day: 15, Category: "Food"), false },
        { new ExpenseFilter(Month: 6, Year: 2024, Day: 16, Category: "Food"), false },
        { new ExpenseFilter(Month: 6, Year: 2024, Day: 15, Category: "Travel"), false }
    };
    #endregion

    #region Tests
    [Theory]
    [MemberData(nameof(MatchingCases))]
    public void Matches_ShouldReturnExpectedResult(ExpenseFilter filter, bool expected)
    {
        var result = filter.Matches(CreateExpense());

        result.IsError.Should().BeFalse();
        result.Value.Should().Be(expected);
    }

    [Theory]
    [InlineData(1, 1, 1)]
    [InlineData(12, 9999, 31)]
    [InlineData(2, 2024, 29)]
    public void Matches_ValidBoundaryCriteria_ShouldNotError(int month, int year, int day)
    {
        var date = new DateTime(year, month, day);
        var filter = new ExpenseFilter(Month: month, Year: year, Day: day);

        var result = filter.Matches(CreateExpense(date: date));

        result.IsError.Should().BeFalse();
        result.Value.Should().BeTrue();
    }

    [Theory]
    [MemberData(nameof(InvalidMonthCases))]
    public void Matches_InvalidMonth_ShouldReturnInvalidMonthError(int month)
    {
        var result = new ExpenseFilter(Month: month).Matches(CreateExpense());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Month.Invalid.Code);
    }

    [Theory]
    [MemberData(nameof(InvalidYearCases))]
    public void Matches_InvalidYear_ShouldReturnInvalidYearError(int year)
    {
        var result = new ExpenseFilter(Year: year).Matches(CreateExpense());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Year.Invalid.Code);
    }

    [Theory]
    [MemberData(nameof(InvalidDayCases))]
    public void Matches_InvalidDay_ShouldReturnInvalidDayError(int day)
    {
        var result = new ExpenseFilter(Day: day).Matches(CreateExpense());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Day.Invalid.Code);
    }

    [Fact]
    public void Matches_MonthAndYearInvalid_ShouldReportMonthFirst()
    {
        var result = new ExpenseFilter(Month: 13, Year: 0, Day: 0).Matches(CreateExpense());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Month.Invalid.Code);
    }

    [Fact]
    public void Matches_YearAndDayInvalid_ShouldReportYearFirst()
    {
        var result = new ExpenseFilter(Month: 6, Year: 0, Day: 0).Matches(CreateExpense());

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(CalendarError.Year.Invalid.Code);
    }

    [Theory]
    [InlineData("2024-06-15", "food", true)]
    [InlineData("2024-06-15", "FOOD ", true)]
    [InlineData("1999-12-31", "Travel", true)]
    public void Matches_AllFilter_ShouldMatchAnyExpense(string date, string category, bool expected)
    {
        var expense = CreateExpense(
            date: DateTime.Parse(date, System.Globalization.CultureInfo.InvariantCulture),
            category: category);

        var result = ExpenseFilter.All.Matches(expense);

        result.IsError.Should().BeFalse();
        result.Value.Should().Be(expected);
    }
    #endregion
}
