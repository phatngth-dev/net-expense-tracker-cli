using AwesomeAssertions;

using ExpenseTracker.Cli.Formatting;

namespace ExpenseTracker.Cli.Test.Formatting;

public sealed class MoneyFormatterSpec
{
    #region Tests
    [Fact]
    public void MoneyFormatter_ShouldFormatInvariantly()
    {
        MoneyFormatter.Format(12.3m).Should().Be("12.30");
        MoneyFormatter.Format(0m).Should().Be("0.00");
        MoneyFormatter.Format(-7.3m).Should().Be("-7.30");
    }
    #endregion
}