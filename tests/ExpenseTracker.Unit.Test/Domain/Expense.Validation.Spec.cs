using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Unit.Test.Domain;

public sealed class ExpenseValidationSpec
{
    #region Cases
    // Fixed Guids only: TheoryData is re-evaluated on every discovery/run,
    // so Guid.NewGuid() here gave each run different test ids and VS Code
    // reported these cases as skipped (discovered id != executed id).
    public static TheoryData<Guid> ValidIdCases => new()
    {
        { Guid.Parse("11111111-1111-1111-1111-111111111111") },
        { Guid.Parse("44444444-4444-4444-4444-444444444444") }
    };

    public static TheoryData<string?> InvalidDescriptionCases => new()
    {
        { (string?)null },
        { "" },
        { new string('a', ExpenseConstraint.Description.Length.Max + 1) }
    };

    public static TheoryData<string> ValidDescriptionCases => new()
    {
        { "Coffee" },
        { "a" },
        { new string('a', ExpenseConstraint.Description.Length.Max) }
    };

    public static TheoryData<decimal?, Error> InvalidAmountCases => new()
    {
        { null, ExpenseError.Amount.EmptyError },
        { -0.01m, ExpenseError.Amount.OutOfRangeError },
        { -100m, ExpenseError.Amount.OutOfRangeError },
        { ExpenseConstraint.Amount.Max + 1m, ExpenseError.Amount.OutOfRangeError },
        { ExpenseConstraint.Amount.Max + 0.01m, ExpenseError.Amount.OutOfRangeError },
        // Range is checked before decimal places.
        { -1.234m, ExpenseError.Amount.OutOfRangeError },
        { 10.999m, ExpenseError.Amount.DecimalPlacesError },
        { 0.001m, ExpenseError.Amount.DecimalPlacesError },
        { 1.005m, ExpenseError.Amount.DecimalPlacesError }
    };

    public static TheoryData<decimal?> ValidAmountCases => new()
    {
        { ExpenseConstraint.Amount.Min },
        { 0.01m },
        { 10.9m },
        { 10.99m },
        { 10.990m },
        { 999999.99m },
        { ExpenseConstraint.Amount.Max }
    };

    public static TheoryData<string?> InvalidCategoryCases => new()
    {
        { "" },
        { "   " },
        { new string('a', ExpenseConstraint.Category.Length.Max + 1) },
        { " " + new string('a', ExpenseConstraint.Category.Length.Max + 1) + " " }
    };

    public static TheoryData<string?> ValidCategoryCases => new()
    {
        { "F" },
        { "Food" },
        { "  Food  " },
        { new string('a', ExpenseConstraint.Category.Length.Max) },
        // Length is measured after trimming, so padding does not count.
        { " " + new string('a', ExpenseConstraint.Category.Length.Max) + " " }
    };

    public static TheoryData<DateOnly?> ValidDateCases => new()
    {
        { new DateOnly(2024, 1, 15) },
        { DateOnly.MaxValue }
    };
    #endregion

    #region Tests
    [Fact]
    public void ValidateId_EmptyGuid_ShouldReturnInvalidError()
    {
        var result = ExpenseValidation.ValidateId(Guid.Empty);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Id.Invalid.Code);
        result.FirstError.Type.Should().Be(ErrorType.Validation);
    }

    [Theory]
    [MemberData(nameof(ValidIdCases))]
    public void ValidateId_NonEmptyGuid_ShouldSucceed(Guid id)
    {
        var result = ExpenseValidation.ValidateId(id);

        result.IsError.Should().BeFalse();
    }

    [Theory]
    [MemberData(nameof(InvalidDescriptionCases))]
    public void ValidateDescription_NullEmptyOrTooLong_ShouldFail(string? description)
    {
        var result = ExpenseValidation.ValidateDescription(description!);

        result.IsError.Should().BeTrue();
        result.Errors.Should().ContainSingle();
    }

    [Fact]
    public void ValidateDescription_NullOrEmpty_ShouldReturnEmptyError()
    {
        ExpenseValidation.ValidateDescription(null!).FirstError
            .Code.Should().Be(ExpenseError.Description.EmptyError.Code);
        ExpenseValidation.ValidateDescription("").FirstError
            .Code.Should().Be(ExpenseError.Description.EmptyError.Code);
    }

    [Fact]
    public void ValidateDescription_TooLong_ShouldReturnLengthError()
    {
        var description = new string('a', ExpenseConstraint.Description.Length.Max + 1);

        var result = ExpenseValidation.ValidateDescription(description);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Description.LengthError.Code);
    }

    [Theory]
    [MemberData(nameof(ValidDescriptionCases))]
    public void ValidateDescription_WithinLengthLimit_ShouldSucceed(string description)
    {
        var result = ExpenseValidation.ValidateDescription(description);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void ValidateDescription_WhitespaceOnly_ShouldSucceed()
    {
        // Only null and "" are treated as empty; whitespace has length >= 1.
        var result = ExpenseValidation.ValidateDescription("   ");

        result.IsError.Should().BeFalse();
    }

    [Theory]
    [MemberData(nameof(InvalidAmountCases))]
    public void ValidateAmount_InvalidAmount_ShouldReturnExpectedError(
        decimal? amount,
        Error expectedError)
    {
        var result = ExpenseValidation.ValidateAmount(amount);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(expectedError.Code);
        result.FirstError.Type.Should().Be(ErrorType.Validation);
    }

    [Theory]
    [MemberData(nameof(ValidAmountCases))]
    public void ValidateAmount_ValidAmount_ShouldSucceed(decimal? amount)
    {
        var result = ExpenseValidation.ValidateAmount(amount);

        result.IsError.Should().BeFalse();
    }

    [Theory]
    [MemberData(nameof(InvalidCategoryCases))]
    public void ValidateCategory_InvalidCategory_ShouldReturnLengthError(string? category)
    {
        var result = ExpenseValidation.ValidateCategory(category);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Category.LengthError.Code);
    }

    [Theory]
    [MemberData(nameof(ValidCategoryCases))]
    public void ValidateCategory_ValidCategory_ShouldSucceed(string? category)
    {
        var result = ExpenseValidation.ValidateCategory(category);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void ValidateCategory_Null_ShouldSucceed()
    {
        // Null does not match the length pattern, so it falls through to success.
        var result = ExpenseValidation.ValidateCategory(null);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void ValidateDate_DefaultDate_ShouldReturnEmptyError()
    {
        var result = ExpenseValidation.ValidateDate(default(DateOnly));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(ExpenseError.Date.EmptyError.Code);
    }

    [Theory]
    [MemberData(nameof(ValidDateCases))]
    public void ValidateDate_ValidDate_ShouldSucceed(DateOnly? date)
    {
        var result = ExpenseValidation.ValidateDate(date);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void ValidateDate_Null_ShouldSucceed()
    {
        // Null does not match the default-value pattern, so it falls through to success.
        var result = ExpenseValidation.ValidateDate(null);

        result.IsError.Should().BeFalse();
    }
    #endregion
}
