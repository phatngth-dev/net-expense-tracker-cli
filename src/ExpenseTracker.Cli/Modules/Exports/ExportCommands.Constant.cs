namespace ExpenseTracker.Cli.Modules.Exports;

public static partial class ExportCommands
{
    #region Constants
    public static class Constants
    {
        #region Arguments
        public static class Arguments
        {
            #region FormatArgument
            public static class FormatArgument
            {
                public const string Name = "--format";
                public const string Description = "Export format (csv, json or text)";
            }
            #endregion

            #region ModeArgument
            public static class ModeArgument
            {
                public const string Name = "--mode";
                public const string Description = "Export mode (single or multiple)";
            }
            #endregion

            #region OutputArgument
            public static class OutputArgument
            {
                public const string Name = "--output";
                public const string Description = "Output file path (directory when mode is multiple)";
            }
            #endregion
        }
        #endregion

        #region Commands
        public static class Commands
        {
            #region Export
            public static class Export
            {
                public const string Name = "export";
                public const string Description = "Export expenses to a CSV file";

                #region Results
                public static class Results
                {
                    public const string Exported = "Exported {0} expense(s) to {1}";

                    #region Errors
                    public static class Errors
                    {
                        public const string InvalidFormat = "Invalid --format '{0}'. Use csv, json or text.";
                        public const string InvalidMode = "Invalid --mode '{0}'. Use single or multiple.";
                    }
                    #endregion
                }
                #endregion

                #region Examples
                public static class Examples
                {
                    public const string Workflow =
                        "expense-cli expense add --description \"Lunch\" --amount 12.30 --date 2024-06-15\n" +
                        "expense-cli export --format json --mode multiple --output exports\n" +
                        "=> Added expense <id>: Lunch 12.30 [Uncategorized] 2024-06-15\n" +
                        "=> Exported 1 expense(s) to exports/Uncategorized.json";
                }
                #endregion
            }
            #endregion
        }
        #endregion
    }
    #endregion
}