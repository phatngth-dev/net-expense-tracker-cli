namespace ExpenseTracker.Cli.Modules.Budgets;

public static partial class BudgetCommands
{
    #region Constants
    public static class Constants
    {
        #region Arguments
        public static class Arguments
        {
            #region YearArgument
            public static class IdArgument
            {
                public const string Name = "--id";
                public const string Description = "Budget ID";
            }

            public static class YearArgument
            {
                public const string Name = "--year";
                public const string Description = "Budget year (defaults to the current year)";
            }
            #endregion

            #region MonthArgument
            public static class MonthArgument
            {
                public const string Name = "--month";
                public const string Description = "Budget month";
            }
            #endregion

            #region AmountArgument
            public static class AmountArgument
            {
                public const string Name = "--amount";
                public const string Description = "Budget amount";
            }
            #endregion

            #region NewAmountArgument
            public static class NewAmountArgument
            {
                public const string Name = "--amount";
                public const string Description = "New budget amount";
            }
            #endregion

            #region YearFilterArgument
            public static class YearFilterArgument
            {
                public const string Name = "--year";
                public const string Description = "Only list budgets for this year";
            }
            #endregion

            #region YearSummaryArgument
            public static class YearSummaryArgument
            {
                public const string Name = "--year";
                public const string Description = "Budget year";
            }
            #endregion
        }
        #endregion

        #region Commands
        public static class Commands
        {
            #region Budget
            public static class Budget
            {
                public const string Name = "budget";
                public const string Description = "Manage budgets";
            }
            #endregion

            #region Set
            public static class Set
            {
                public const string Name = "set";
                public const string Description = "Set the budget for a month";

                #region Results
                public static class Results
                {
                    public const string Success = "Set budget {0}-{1:D2}: {2}";
                }
                #endregion

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli budget set --month 6 --year 2024 --amount 500\n" +
                        "expense-cli budget list\n" +
                        "=> Set budget 2024-06: 500.00\n" +
                        "=> 2024-06: 500.00";
                }
                #endregion
            }
            #endregion

            #region List
            public static class List
            {
                public const string Name = "list";
                public const string Description = "List budgets";

                #region Results
                public static class Results
                {
                    public const string Empty = "No budgets found.";
                }
                #endregion

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli budget set --month 6 --year 2024 --amount 500\n" +
                        "expense-cli budget set --month 7 --year 2024 --amount 300\n" +
                        "expense-cli budget list --year 2024\n" +
                        "=> Set budget 2024-06: 500.00\n" +
                        "=> Set budget 2024-07: 300.00\n" +
                        "=> 2024-06: 500.00\n" +
                        "=> 2024-07: 300.00";
                }
                #endregion
            }
            #endregion

            #region Update
            public static class Update
            {
                public const string Name = "update";
                public const string Description = "Update the budget for a month";

                #region Results
                public static class Results
                {
                    public const string Success = "Updated budget {0}-{1:D2}: {2}";
                }
                #endregion

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli budget set --month 6 --year 2024 --amount 500\n" +
                        "expense-cli budget update --month 6 --year 2024 --amount 750\n" +
                        "expense-cli budget list\n" +
                        "=> Set budget 2024-06: 500.00\n" +
                        "=> Updated budget 2024-06: 750.00\n" +
                        "=> 2024-06: 750.00";
                }
                #endregion
            }
            #endregion

            #region Remove
            public static class Remove
            {
                public const string Name = "remove";
                public const string Description = "Remove the budget for a month";

                #region Results
                public static class Results
                {
                    public const string Success = "Removed budget {0}-{1:D2}.";
                }
                #endregion

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli budget set --month 6 --year 2024 --amount 500\n" +
                        "expense-cli budget remove --month 6 --year 2024\n" +
                        "expense-cli budget list\n" +
                        "=> Set budget 2024-06: 500.00\n" +
                        "=> Removed budget 2024-06.";
                }
                #endregion
            }
            #endregion

            #region Summarize
            public static class Summarize
            {
                public const string Name = "summarize";
                public const string Description = "Summarize budgets";

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli budget set --month 6 --year 2024 --amount 500\n" +
                        "expense-cli budget set --month 7 --year 2024 --amount 300\n" +
                        "expense-cli budget summarize --year 2024\n" +
                        "=> Total: 800.00 Count: 2 Year: 2024 Average: 400.00\n" +
                        "=>   2024-06: 500.00\n" +
                        "=>   2024-07: 300.00";
                }
                #endregion
            }
            #endregion
        }
        #endregion
    }
    #endregion
}