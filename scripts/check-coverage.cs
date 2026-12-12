using System.Xml.Linq;

// File-based app: dotnet run scripts/check-coverage.cs -- <report> [--line N] [--branch N]
// Fails (exit 1) when Cobertura coverage is below the configured thresholds.

var lineGate = 90.0;
var branchGate = 80.0;
string? reportPath = null;

for (var i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--line" when i + 1 < args.Length:
            lineGate = double.Parse(args[++i], System.Globalization.CultureInfo.InvariantCulture);
            break;
        case "--branch" when i + 1 < args.Length:
            branchGate = double.Parse(args[++i], System.Globalization.CultureInfo.InvariantCulture);
            break;
        default:
            reportPath ??= args[i];
            break;
    }
}

if (reportPath is null || !File.Exists(reportPath))
{
    Console.Error.WriteLine($"coverage report not found: {reportPath}");
    return 1;
}

var document = XDocument.Load(reportPath);
var root = document.Root!;
var line = Percentage(root.Attribute("line-rate")?.Value);
var branch = Percentage(root.Attribute("branch-rate")?.Value);

Console.WriteLine($"line coverage:   {line:F2}% (required {lineGate:F2}%)");
Console.WriteLine($"branch coverage: {branch:F2}% (required {branchGate:F2}%)");

foreach (var package in root.Descendants("package"))
{
    var name = package.Attribute("name")?.Value ?? "unknown";
    var packageLine = Percentage(package.Attribute("line-rate")?.Value);
    var packageBranch = Percentage(package.Attribute("branch-rate")?.Value);
    Console.WriteLine($"  {name}: line {packageLine:F2}% / branch {packageBranch:F2}%");
}

if (line + 1e-9 < lineGate || branch + 1e-9 < branchGate)
{
    Console.Error.WriteLine("coverage thresholds not met");
    return 1;
}

Console.WriteLine("coverage thresholds met");
return 0;

static double Percentage(string? value) =>
    value is null ? 0.0 : double.Parse(value, System.Globalization.CultureInfo.InvariantCulture) * 100.0;
