namespace ExpenseTracker.Application.Feature.Exports;

#region ExportFormat
public enum ExportFormat
{
    Csv,
    Json,
    Text
}
#endregion

#region ExportMode
public enum ExportMode
{
    Single,
    Multiple
}
#endregion

#region ExportFileResult
public sealed record ExportFileResult(
    string Path,
    string? Category,
    ExportFormat Format,
    int Count,
    long SizeBytes,
    string Sha256);
#endregion

#region ExportResult
public sealed record ExportResult(
    IReadOnlyList<ExportFileResult> Files,
    int Count,
    ExportFormat Format,
    ExportMode Mode);
#endregion