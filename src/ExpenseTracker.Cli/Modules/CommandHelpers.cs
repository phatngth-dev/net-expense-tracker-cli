using System.CommandLine;
using System.Globalization;

using ErrorOr;

using ExpenseTracker.Cli.Modules.Expenses;

namespace ExpenseTracker.Cli.Modules;

public static class CommandHelpers
{
    #region Options
    public static Option<T> CreateOption<T>(string name, string description, bool required = false) =>
        new(name)
        {
            Description = description,
            Required = required
        };

    public static void AddFilterOptions(
        Command command,
        out Option<string?> description,
        out Option<int?> month,
        out Option<int?> year,
        out Option<int?> day,
        out Option<string?> category,
        out Option<int?> categoryId,
        out Option<int?> budgetId)
    {
        description = CreateOption<string?>(ExpenseCommands.Constants.Arguments.DescriptionFilterArgument.Name, ExpenseCommands.Constants.Arguments.DescriptionFilterArgument.Description);
        month = CreateOption<int?>(ExpenseCommands.Constants.Arguments.MonthFilterArgument.Name, ExpenseCommands.Constants.Arguments.MonthFilterArgument.Description);
        year = CreateOption<int?>(ExpenseCommands.Constants.Arguments.YearFilterArgument.Name, ExpenseCommands.Constants.Arguments.YearFilterArgument.Description);
        day = CreateOption<int?>(ExpenseCommands.Constants.Arguments.DayFilterArgument.Name, ExpenseCommands.Constants.Arguments.DayFilterArgument.Description);
        category = CreateOption<string?>(ExpenseCommands.Constants.Arguments.CategoryFilterArgument.Name, ExpenseCommands.Constants.Arguments.CategoryFilterArgument.Description);
        categoryId = CreateOption<int?>(ExpenseCommands.Constants.Arguments.CategoryIdFilterArgument.Name, ExpenseCommands.Constants.Arguments.CategoryIdFilterArgument.Description);
        budgetId = CreateOption<int?>(ExpenseCommands.Constants.Arguments.BudgetIdFilterArgument.Name, ExpenseCommands.Constants.Arguments.BudgetIdFilterArgument.Description);
        command.Add(description);
        command.Add(month);
        command.Add(year);
        command.Add(day);
        command.Add(category);
        command.Add(categoryId);
        command.Add(budgetId);
    }

    #endregion
    #region DateParsing
    public static bool TryParseDate(string? value, out DateOnly? date)
    {
        date = null;
        if (value is null)
        {
            return true;
        }

        if (!DateOnly.TryParseExact(
                value,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var parsed))
        {
            return false;
        }

        date = parsed;
        return true;
    }

    public static int InvalidDate(TextWriter error, string message)
    {
        error.WriteLine(message);
        return ExitCodes.Usage;
    }

    #endregion
    #region ErrorPrinting
    public static int PrintErrors<T>(ErrorOr<T> result, TextWriter error)
    {
        foreach (var item in result.Errors)
        {
            PrintError(item, error);
        }

        return ExitCodes.Failure;
    }

    public static void PrintError(Error error, TextWriter writer) =>
        writer.WriteLine($"{error.Code}: {error.Description}");
    #endregion
}