namespace ExpenseTracker.Cli.Modules.Storage;

public static partial class StorageCommands
{
    #region Constants
    public static class Constants
    {
        #region Commands
        public static class Commands
        {
            #region Storage
            public static class Storage
            {
                public const string Name = "storage";
                public const string Description = "Inspect or initialize the storage files";
            }
            #endregion

            #region Info
            public static class Info
            {
                public const string Name = "info";
                public const string Description = "Show storage file information";

                #region Results
                public static class Results
                {
                    public const string ExistingFileInfo =
                        "Storage file: {0}\n  Exists: yes\n  Size: {1} bytes\n  Last modified (UTC): {2}";
                    public const string MissingFileInfo =
                        "Storage file: {0}\n  Exists: no\n  The storage file has not been created yet.";
                }
                #endregion

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli storage init\n" +
                        "expense-cli storage info\n" +
                        "=> [SUCCESS] Storage initialized at <data-dir>.\n" +
                        "=> Storage file: <data-dir>/expenses.json\n" +
                        "=>   Exists: yes\n" +
                        "=>   Size: 2 bytes";
                }
                #endregion
            }
            #endregion

            #region Path
            public static class Path
            {
                public const string Name = "path";
                public const string Description = "Print the resolved storage file paths";

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli storage path\n" +
                        "=> <data-dir>/expenses.json\n" +
                        "=> <data-dir>/budgets.json\n" +
                        "=> <data-dir>/categories.json";
                }
                #endregion
            }
            #endregion

            #region Init
            public static class Init
            {
                public const string Name = "init";
                public const string Description = "Create the storage directory and files if they are missing";

                #region Results
                public static class Results
                {
                    public const string SuccessCreated = "[SUCCESS] Storage initialized at {0}.";
                    public const string SuccessAlreadyExists = "[SUCCESS] Storage already exists at {0}.";
                    public const string EmptyFileContent = "[]";
                }
                #endregion

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli storage init\n" +
                        "expense-cli storage init\n" +
                        "=> [SUCCESS] Storage initialized at <data-dir>.\n" +
                        "=> [SUCCESS] Storage already exists at <data-dir>.";
                }
                #endregion
            }
            #endregion
        }
        #endregion
    }
    #endregion
}