using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Feature.Common;

namespace ExpenseTracker.Unit.Test.Feature.Common;

public sealed class ErrorExtensionsSpec
{
    #region Cases
    public static TheoryData<Error[], string> FormatErrorsCases => new()
    {
        { [ExpenseError.Description.EmptyError], "Expense.Description.Empty: Expense description cannot be empty." },
        {
            [ExpenseError.Description.EmptyError, ExpenseError.Amount.OutOfRangeError],
            "Expense.Description.Empty: Expense description cannot be empty., Expense.Amount.Range: Expense amount must be between 0.0 and 1000000."
        },
        { [], "" }
    };
    #endregion

    #region Tests
    [Theory]
    [MemberData(nameof(FormatErrorsCases))]
    public void FormatErrors_ShouldJoinCodeAndDescription(Error[] errors, string expected)
    {
        var result = errors.FormatErrors();

        result.Should().Be(expected);
    }

    [Fact]
    public void FormatErrors_Null_ShouldReturnEmpty()
    {
        IEnumerable<Error>? errors = null;

        var result = errors.FormatErrors();

        result.Should().Be(string.Empty);
    }
    #endregion
}
