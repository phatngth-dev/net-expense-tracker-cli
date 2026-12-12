namespace ExpenseTracker.Cli.Modules.Categories;

public static partial class CategoryCommands
{
    #region Constants
    public static class Constants
    {
        #region Arguments
        public static class Arguments
        {
            #region NameArgument
            public static class NameArgument
            {
                public const string Name = "--name";
                public const string Description = "Category name";
            }
            #endregion

            #region NewNameArgument
            public static class NewNameArgument
            {
                public const string Name = "--name";
                public const string Description = "New category name";
            }
            #endregion

            #region IdArgument
            public static class IdArgument
            {
                public const string Name = "--id";
                public const string Description = "Category ID";
            }
            #endregion

            #region MonthArgument
            public static class MonthArgument
            {
                public const string Name = "--month";
                public const string Description = "Filter by month";
            }
            #endregion

            #region YearArgument
            public static class YearArgument
            {
                public const string Name = "--year";
                public const string Description = "Filter by year";
            }
            #endregion
        }
        #endregion

        #region Commands
        public static class Commands
        {
            #region Category
            public static class Category
            {
                public const string Name = "category";
                public const string Description = "Manage categories";
            }
            #endregion

            #region Add
            public static class Add
            {
                public const string Name = "add";
                public const string Description = "Add a category";

                #region Results
                public static class Results
                {
                    public const string Success = "Added category {0}: {1}";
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

            #region List
            public static class List
            {
                public const string Name = "list";
                public const string Description = "List categories";

                #region Results
                public static class Results
                {
                    public const string Empty = "No categories found.";
                }
                #endregion

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli category add --name Food\n" +
                        "expense-cli category add --name Travel\n" +
                        "expense-cli category list\n" +
                        "=> Added category <id>: Food\n" +
                        "=> Added category <id>: Travel\n" +
                        "=> <id> | Food\n" +
                        "=> <id> | Travel";
                }
                #endregion
            }
            #endregion

            #region Update
            public static class Update
            {
                public const string Name = "update";
                public const string Description = "Update a category";

                #region Results
                public static class Results
                {
                    public const string Success = "Updated category {0}.";
                }
                #endregion

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli category add --name Food\n" +
                        "expense-cli expense add --description \"Lunch\" --amount 12.30 --category Food --date 2024-06-15\n" +
                        "expense-cli category update --id <id> --name Travel\n" +
                        "expense-cli expense list\n" +
                        "=> Added category <id>: Food\n" +
                        "=> Added expense <id>: Lunch 12.30 [Food] 2024-06-15\n" +
                        "=> Updated category <id>.\n" +
                        "=> <id> | Lunch | 12.30 | 2024-06-15 | Travel";
                }
                #endregion
            }
            #endregion

            #region Delete
            public static class Delete
            {
                public const string Name = "delete";
                public const string Description = "Delete a category";

                #region Results
                public static class Results
                {
                    public const string Success = "Deleted category {0}.";
                }
                #endregion

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli category add --name Food\n" +
                        "expense-cli expense add --description \"Lunch\" --amount 12.30 --category Food --date 2024-06-15\n" +
                        "expense-cli category delete --id <id>\n" +
                        "expense-cli expense delete --id <id>\n" +
                        "expense-cli category delete --id <id>\n" +
                        "=> Added category <id>: Food\n" +
                        "=> Added expense <id>: Lunch 12.30 [Food] 2024-06-15\n" +
                        "=> Category.Repository.InUse: Category 'Food' is in use by expenses.\n" +
                        "=> Deleted expense <id>.\n" +
                        "=> Deleted category <id>.";
                }
                #endregion
            }
            #endregion

            #region Summarize
            public static class Summarize
            {
                public const string Name = "summarize";
                public const string Description = "Summarize categories";

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli category add --name Food\n" +
                        "expense-cli category add --name Travel\n" +
                        "expense-cli expense add --description \"Lunch\" --amount 12.30 --category Food --date 2024-06-15\n" +
                        "expense-cli category summarize\n" +
                        "=> Added category <id>: Food\n" +
                        "=> Added expense <id>: Lunch 12.30 [Food] 2024-06-15\n" +
                        "=> Total: 12.30 Count: 1 Month:  Year: \n" +
                        "=>   Food: 12.30 (1)\n" +
                        "=>   Travel: 0.00 (0)";
                }
                #endregion
            }
            #endregion

        }
        #endregion
    }
    #endregion
}