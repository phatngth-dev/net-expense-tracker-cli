using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

// File-based app: dotnet run scripts/update-changelog.cs -- --version <version> [--dry-run] [--repo <path>]
// Folds Conventional Commits since the previous tag into a new
// `## [<version>]` section in CHANGELOG.md and regenerates
// docs/changelog.html from it. Re-running for an existing version is a no-op.

var version = (string?)null;
var repoPath = Directory.GetCurrentDirectory();
var dryRun = false;

for (var i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--version" when i + 1 < args.Length:
            version = args[++i];
            break;
        case "--repo" when i + 1 < args.Length:
            repoPath = args[++i];
            break;
        case "--dry-run":
            dryRun = true;
            break;
    }
}

if (string.IsNullOrWhiteSpace(version))
{
    Console.Error.WriteLine("usage: update-changelog --version <version> [--dry-run] [--repo <path>]");
    return 1;
}

var changelogPath = Path.Combine(repoPath, "CHANGELOG.md");
var changelog = File.ReadAllText(changelogPath);
var sectionHeader = $"## [{version}]";
if (changelog.Contains(sectionHeader, StringComparison.Ordinal))
{
    Console.WriteLine($"Changelog section {sectionHeader} already exists; nothing to do.");
    if (!dryRun)
    {
        WriteChangelogPage(repoPath, changelog);
    }

    return 0;
}

var commits = ReadCommitsSinceLastTag(repoPath);
var section = BuildSection(version!, commits, DateTime.Today.ToString("yyyy-MM-dd"));

if (dryRun)
{
    Console.WriteLine(section);
    return 0;
}

var updated = InsertSection(changelog, section);
File.WriteAllText(changelogPath, updated);
WriteChangelogPage(repoPath, updated);
Console.WriteLine($"Updated {changelogPath} with section {sectionHeader}.");
return 0;

static List<string> ReadCommitsSinceLastTag(string repoPath)
{
    var lastTag = RunGit(repoPath, "describe", "--tags", "--abbrev=0");
    var range = string.IsNullOrWhiteSpace(lastTag) ? "HEAD" : $"{lastTag.Trim()}..HEAD";
    var log = RunGit(repoPath, "log", range, "--pretty=format:%s");
    return log
        .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .ToList();
}

static string RunGit(string repoPath, params string[] arguments)
{
    var startInfo = new ProcessStartInfo("git", string.Join(' ', arguments))
    {
        WorkingDirectory = repoPath,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        UseShellExecute = false
    };
    using var process = Process.Start(startInfo)!;
    var output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    return process.ExitCode == 0 ? output : string.Empty;
}

static string BuildSection(string version, List<string> commits, string date)
{
    (string Heading, Func<string, bool> Matches)[] groups =
    [
        ("Features", subject => HasType(subject, "feat")),
        ("Bug Fixes", subject => HasType(subject, "fix")),
        ("Performance", subject => HasType(subject, "perf")),
        ("Refactoring", subject => HasType(subject, "refactor")),
        ("Documentation", subject => HasType(subject, "docs")),
        ("Tests", subject => HasType(subject, "test")),
        ("Build & CI/CD", subject => HasType(subject, "build") || HasType(subject, "ci") || HasType(subject, "chore")),
        ("Other Changes", _ => true)
    ];

    var builder = new StringBuilder();
    builder.AppendLine($"## [{version}] - {date}");
    var remaining = commits.ToList();
    foreach (var (heading, matches) in groups)
    {
        var groupCommits = remaining.Where(matches).ToList();
        if (groupCommits.Count == 0)
        {
            continue;
        }

        builder.AppendLine();
        builder.AppendLine($"### {heading}");
        builder.AppendLine();
        foreach (var commit in groupCommits)
        {
            builder.AppendLine($"- {FormatCommit(commit)}");
        }

        remaining = remaining.Where(commit => !matches(commit)).ToList();
    }

    if (builder.ToString().EndsWith("## [" + version + "] - " + date + "\n", StringComparison.Ordinal))
    {
        builder.AppendLine();
        builder.AppendLine("### Other Changes");
        builder.AppendLine();
        builder.AppendLine("- No notable changes.");
    }

    return builder.ToString().TrimEnd() + "\n";
}

static bool HasType(string subject, string type) =>
    Regex.IsMatch(subject, $@"^{Regex.Escape(type)}(\(.+\))?!?:\s");

static string FormatCommit(string subject)
{
    var match = Regex.Match(subject, @"^(\w+)(\(([^)]+)\))?!?:\s*(.+)$");
    if (!match.Success)
    {
        return subject;
    }

    var scope = match.Groups[3].Success ? $"{match.Groups[3].Value}: " : string.Empty;
    return scope + match.Groups[4].Value.Trim();
}

static string InsertSection(string changelog, string section)
{
    const string unreleasedHeader = "## [Unreleased]";
    var headerIndex = changelog.IndexOf($"\n{unreleasedHeader}", StringComparison.Ordinal);
    if (headerIndex >= 0)
    {
        headerIndex++;
    }
    if (headerIndex < 0)
    {
        return section + "\n" + changelog;
    }

    var insertAt = headerIndex + unreleasedHeader.Length;
    var nextSectionIndex = changelog.IndexOf("\n## [", insertAt, StringComparison.Ordinal);
    var before = nextSectionIndex >= 0
        ? changelog[..nextSectionIndex].TrimEnd()
        : changelog.TrimEnd();
    var after = nextSectionIndex >= 0 ? changelog[nextSectionIndex..] : string.Empty;

    return $"{before}\n\n{section.TrimEnd()}\n\n{after}".TrimEnd() + "\n";
}

static void WriteChangelogPage(string repoPath, string changelog)
{
    var docsDirectory = Path.Combine(repoPath, "docs");
    Directory.CreateDirectory(docsDirectory);
    var pagePath = Path.Combine(docsDirectory, "changelog.html");
    var body = new StringBuilder();
    foreach (var line in changelog.Split('\n'))
    {
        var trimmed = line.TrimEnd('\r');
        if (trimmed.StartsWith("## ", StringComparison.Ordinal))
        {
            body.AppendLine($"<h2>{Escape(trimmed[3..].Trim())}</h2>");
        }
        else if (trimmed.StartsWith("### ", StringComparison.Ordinal))
        {
            body.AppendLine($"<h3>{Escape(trimmed[4..].Trim())}</h3>");
        }
        else if (trimmed.StartsWith("- ", StringComparison.Ordinal))
        {
            body.AppendLine($"<p class=\"changelog-entry\">{Escape(trimmed)}</p>");
        }
        else if (trimmed.Length > 0 && !trimmed.StartsWith('#'))
        {
            body.AppendLine($"<p>{Escape(trimmed)}</p>");
        }
    }

    var page = $$"""
        <!doctype html>
        <html lang="en">
        <head>
          <meta charset="utf-8">
          <meta name="viewport" content="width=device-width, initial-scale=1">
          <title>Changelog - Expense Tracker CLI</title>
          <link rel="stylesheet" href="assets/style.css">
        </head>
        <body>
          <header class="site-header">
            <nav>
              <a href="index.html">Manual</a>
              <a href="getting-started.html">Getting started</a>
              <a href="commands.html">Commands</a>
              <a href="storage.html">Data, budgets &amp; export</a>
              <a href="architecture.html">Architecture</a>
              <a href="development.html">Development</a>
              <a href="releases.html">Releases</a>
              <a href="changelog.html" aria-current="page">Changelog</a>
            </nav>
          </header>
          <main>
            <h1>Changelog</h1>
        {{body}}
          </main>
        </body>
        </html>
        """;
    File.WriteAllText(pagePath, page);
}

static string Escape(string text) =>
    text.Replace("&", "&amp;", StringComparison.Ordinal)
        .Replace("<", "&lt;", StringComparison.Ordinal)
        .Replace(">", "&gt;", StringComparison.Ordinal);
