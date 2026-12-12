namespace ExpenseTracker.Cli.Modules.Expenses;

public static partial class ExpenseCommands
{
    #region Constants
    public static class Constants
    {
        #region Arguments
        public static class Arguments
        {
            #region DescriptionArgument
            public static class DescriptionArgument
            {
                public const string Name = "--description";
                public const string Description = "Expense description";
            }
            #endregion

            #region AmountArgument
            public static class AmountArgument
            {
                public const string Name = "--amount";
                public const string Description = "Expense amount";
            }
            #endregion

            #region CategoryArgument
            public static class CategoryArgument
            {
                public const string Name = "--category";
                public const string Description = "Expense category";
            }
            #endregion

            #region DateArgument
            public static class CategoryIdArgument
            {
                public const string Name = "--category-id";
                public const string Description = "Category ID";
            }

            public static class BudgetIdArgument
            {
                public const string Name = "--budget-id";
                public const string Description = "Budget ID";
            }

            public static class DateArgument
            {
                public const string Name = "--date";
                public const string Description = "Expense date (yyyy-MM-dd)";
            }
            #endregion

            #region IdArgument
            public static class IdArgument
            {
                public const string Name = "--id";
                public const string Description = "Expense ID";
            }
            #endregion

            #region NewDescriptionArgument
            public static class NewDescriptionArgument
            {
                public const string Name = "--description";
                public const string Description = "New description";
            }
            #endregion

            #region NewAmountArgument
            public static class NewAmountArgument
            {
                public const string Name = "--amount";
                public const string Description = "New amount";
            }
            #endregion

            #region NewCategoryArgument
            public static class NewCategoryArgument
            {
                public const string Name = "--category";
                public const string Description = "New category";
            }
            #endregion

            #region NewDateArgument
            public static class NewCategoryIdArgument
            {
                public const string Name = "--category-id";
                public const string Description = "New category ID";
            }

            public static class NewBudgetIdArgument
            {
                public const string Name = "--budget-id";
                public const string Description = "New budget ID (0 clears assignment)";
            }

            public static class NewDateArgument
            {
                public const string Name = "--date";
                public const string Description = "New date (yyyy-MM-dd)";
            }
            #endregion

            #region OutputArgument
            public static class OutputArgument
            {
                public const string Name = "--output";
                public const string Description = "Output file path";
            }
            #endregion

            #region DescriptionFilterArgument
            public static class CategoryIdFilterArgument
            {
                public const string Name = "--category-id";
                public const string Description = "Filter by category ID";
            }

            public static class BudgetIdFilterArgument
            {
                public const string Name = "--budget-id";
                public const string Description = "Filter by budget ID";
            }

            public static class DescriptionFilterArgument
            {
                public const string Name = "--description";
                public const string Description = "Filter by description";
            }
            #endregion

            #region MonthFilterArgument
            public static class MonthFilterArgument
            {
                public const string Name = "--month";
                public const string Description = "Filter by month";
            }
            #endregion

            #region YearFilterArgument
            public static class YearFilterArgument
            {
                public const string Name = "--year";
                public const string Description = "Filter by year";
            }
            #endregion

            #region DayFilterArgument
            public static class DayFilterArgument
            {
                public const string Name = "--day";
                public const string Description = "Filter by day";
            }
            #endregion

            #region CategoryFilterArgument
            public static class CategoryFilterArgument
            {
                public const string Name = "--category";
                public const string Description = "Filter by category";
            }
            #endregion
        }
        #endregion

        #region Commands
        public static class Commands
        {
            #region Expense
            public static class Expense
            {
                public const string Name = "expense";
                public const string Description = "Manage expenses";
            }
            #endregion

            #region Add
            public static class Add
            {
                public const string Name = "add";
                public const string Description = "Add an expense";

                #region Results
                public static class Results
                {
                    public const string Success = "Added expense {0}: {1} {2} [{3}] {4}";

                    #region Errors
                    public static class Errors
                    {
                        public const string InvalidDate = "Invalid --date value. Expected format: yyyy-MM-dd";
                    }
                    #endregion
                }
                #endregion

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli category add --name Food\n" +
                        "expense-cli expense add --description \"Lunch\" --amount 12.30 --category Food --date 2024-06-15\n" +
                        "=> Added category <id>: Food\n" +
                        "=> Added expense <id>: Lunch 12.30 [Food] 2024-06-15";
                }
                #endregion
            }
            #endregion

            #region Update
            public static class Update
            {
                public const string Name = "update";
                public const string Description = "Update an expense";

                #region Results
                public static class Results
                {
                    public const string Success = "Updated expense {0}.";

                    #region Errors
                    public static class Errors
                    {
                        public const string InvalidDate = "Invalid --date value. Expected format: yyyy-MM-dd";
                    }
                    #endregion
                }
                #endregion

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli expense add --description \"Lunch\" --amount 12.30 --date 2024-06-15\n" +
                        "expense-cli expense update --id <id> --description Dinner --amount 20\n" +
                        "expense-cli expense list\n" +
                        "=> Added expense <id>: Lunch 12.30 [Uncategorized] 2024-06-15\n" +
                        "=> Updated expense <id>.\n" +
                        "=> <id> | Dinner | 20.00 | 2024-06-15 | Uncategorized";
                }
                #endregion
            }
            #endregion

            #region Delete
            public static class Delete
            {
                public const string Name = "delete";
                public const string Description = "Delete an expense";

                #region Results
                public static class Results
                {
                    public const string Success = "Deleted expense {0}.";
                }
                #endregion

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli expense add --description \"Lunch\" --amount 12.30 --date 2024-06-15\n" +
                        "expense-cli expense delete --id <id>\n" +
                        "expense-cli expense list\n" +
                        "=> Added expense <id>: Lunch 12.30 [Uncategorized] 2024-06-15\n" +
                        "=> Deleted expense <id>.";
                }
                #endregion
            }
            #endregion

            #region List
            public static class List
            {
                public const string Name = "list";
                public const string Description = "List expenses";

                #region Results
                public static class Results
                {
                    public const string Empty = "No expenses found.";
                }
                #endregion

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli category add --name Food\n" +
                        "expense-cli expense add --description \"Lunch\" --amount 12.30 --category Food --date 2024-06-15\n" +
                        "expense-cli expense list --category Food\n" +
                        "=> Added category <id>: Food\n" +
                        "=> Added expense <id>: Lunch 12.30 [Food] 2024-06-15\n" +
                        "=> <id> | Lunch | 12.30 | 2024-06-15 | Food";
                }
                #endregion
            }
            #endregion

            #region Summary
            public static class Summary
            {
                public const string Name = "summary";
                public const string Description = "Summarize expenses";

                #region Results
                public static class Results
                {
                    #region Errors
                    public static class Errors
                    {
                        public const string BudgetExceeded =
                            "Warning: budget exceeded by {0} (budget {1}, spent {2})";
                    }
                    #endregion
                }
                #endregion

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli category add --name Food\n" +
                        "expense-cli budget set --month 6 --year 2024 --amount 5\n" +
                        "expense-cli expense add --description \"Lunch\" --amount 12.30 --category Food --date 2024-06-15\n" +
                        "expense-cli expense summary --month 6 --year 2024\n" +
                        "=> Total: 12.30 Count: 1 Month: 6 Year: 2024\n" +
                        "=> Budget: 5.00 Remaining: -7.30\n" +
                        "=> Warning: budget exceeded by 7.30 (budget 5.00, spent 12.30)";
                }
                #endregion
            }
            #endregion

            #region Export
            public static class Export
            {
                public const string Name = "export";
                public const string Description = "Export expenses to a CSV file";

                #region Results
                public static class Results
                {
                    public const string Success = "Exported {0} expense(s) to {1}";
                }
                #endregion

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli expense add --description \"Lunch\" --amount 12.30 --date 2024-06-15\n" +
                        "expense-cli expense export --output expenses.csv\n" +
                        "=> Added expense <id>: Lunch 12.30 [Uncategorized] 2024-06-15\n" +
                        "=> Exported 1 expense(s) to expenses.csv";
                }
                #endregion
            }
            #endregion
        }
        #endregion
    }
    #endregion
}