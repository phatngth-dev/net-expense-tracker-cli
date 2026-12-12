namespace ExpenseTracker.Cli.Modules.Root;

public static partial class RootCommands
{
    #region Constants
    public static class Constants
    {
        #region Commands
        public static class Commands
        {
            #region Root
            public static class Root
            {
                public const string Description = "Expense tracker CLI";
            }
            #endregion

            #region Help
            public static class Help
            {
                public const string Name = "help";
                public const string Description = "Show usage information";
            }
            #endregion
        }
        #endregion

        #region Messages
        public static class Messages
        {
            public const string VersionFormat = "expense-cli {0}";
        }
        #endregion
    }
    #endregion
}