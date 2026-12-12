# Expense Tracker CLI

[![CI](https://github.com/phatngth-dev/net-expense-tracker-cli/actions/workflows/ci.yml/badge.svg)](https://github.com/phatngth-dev/net-expense-tracker-cli/actions/workflows/ci.yml)
[![Release](https://github.com/phatngth-dev/net-expense-tracker-cli/actions/workflows/release.yml/badge.svg)](https://github.com/phatngth-dev/net-expense-tracker-cli/actions/workflows/release.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

A small command-line expense tracker built with .NET 11,
`System.CommandLine`, [`ErrorOr`](https://www.nuget.org/packages/ErrorOr) and
Microsoft dependency injection. Expenses, categories and monthly budgets are
persisted in local files (JSON by default, optionally CSV or text) — no
database, no server, no account.

Built following the [roadmap.sh Expense Tracker project](https://roadmap.sh/projects/expense-tracker),
with vertical-slice features and a railway-oriented application API.

## Features

- Add an expense with a description, amount, category and date.
- Update any subset of an expense's fields; delete by ID.
- List expenses, filtered by description, month, year, day or category.
- Summarise all expenses, a specific month (of the current year when no year
  is given), or a year — grouped by category.
- Expense categories with integrity rules: explicit expense categories must
  exist, renames cascade to expenses, and in-use categories cannot be deleted.
- Summarise category usage (counts and totals per category, including
  registered categories with no expenses yet).
- Set a monthly budget and get a warning when spending exceeds it. Expenses are auto-assigned to their month's budget, or explicitly to a budget by ID (`--budget-id`, period-checked; `--budget-id 0` on update clears back to automatic).
- Export expenses to CSV, JSON or text — a single file, or one audited file
  per category (path, count, size and SHA-256 per file).
- Pluggable storage modes (`Storage:Mode` = Json, Csv or Text) over one
  cross-platform path resolver, with stamp-validated caching and atomic writes.
- Storage inspection commands (`storage info|path|init`).
- Layered domain/feature/infrastructure/CLI design with per-module command
  partials, nested argument/command/message constants, and formatter partials.
- Unit, integration and CLI test suites (535 tests) built with xUnit v3,
  AwesomeAssertions, Moq, theory data and parameterized cases.
- CI enforces format, build and a 90% line / 80% branch coverage gate.

## Requirements

- [.NET 11 SDK](https://dotnet.microsoft.com/) or later (pinned to `11.0.100`
  in [`global.json`](global.json)).
- GNU Make + Bash for the task-runner targets (Git Bash on Windows).

## Install

Download a self-contained single-file binary for Linux, macOS or Windows from
the [releases page](https://github.com/phatngth-dev/net-expense-tracker-cli/releases).
Extract the archive and run `expense-cli`.

The project is distributed as source and release binaries only. It is **not
published to NuGet.org or GitHub Packages**; no package-publishing workflow is
configured.

## Build

```bash
make restore
make build
```

Run from source:

```bash
make run ARGS='expense add --description "Lunch" --amount 20'
```

Run the built executable:

```bash
make build CONFIG=Debug
./src/ExpenseTracker.Cli/bin/Debug/net11.0/expense-cli expense list   # expense-cli.exe on Windows
```

## Test

```bash
make test
```

Coverage is collected and enforced (90% line / 80% branch) by the Make
target, which invokes the .NET file-based coverage gate in
[`scripts/check-coverage.cs`](scripts/check-coverage.cs):

```bash
make coverage   # writes artifacts/coverage/coverage.xml; ~94% line / ~80% branch today
```

The repository opts in to the Microsoft Testing Platform runner through
`global.json`. Test projects:

```text
tests/
  ExpenseTracker.Unit.Test/         Domain, feature-handler, store and DI tests (480)
  ExpenseTracker.Cli.Test/          Formatting, messages, constants, and full CLI workflows (31)
  ExpenseTracker.Integration.Test/  Real-storage workflows per module (24)
```

## Documentation

The full manual lives in [`docs/`](docs/index.html) and is published to GitHub
Pages from the `docs/` folder (see `.github/workflows/pages.yml`). Open
`docs/index.html` locally, or serve the folder with any static file server.
The manual includes step-by-step install instructions
([Getting started](docs/getting-started.html)), a
[Commands](docs/commands.html) reference,
[Data, budgets & export](docs/storage.html),
[Architecture](docs/architecture.html),
[Development](docs/development.html),
[Releases](docs/releases.html), and a
[Changelog](docs/changelog.html) page mirroring `CHANGELOG.md`.

## Publish an executable

Self-contained single-file publish (Linux x64 example; output in
`staging/linux-x64/`):

```bash
make publish RID=linux-x64
./staging/linux-x64/expense-cli help
```

The published executable is named `expense-cli` (`expense-cli.exe` on Windows).

## Usage

```text
Usage:
  expense-cli add --description <text> --amount <amount> [--category <name>|--category-id <id>] [--budget-id <id>] [--date <yyyy-MM-dd>]
  expense-cli list [--description <text>] [--month <1-12>] [--year <yyyy>] [--day <1-31>] [--category <name>|--category-id <id>] [--budget-id <id>]
  expense-cli update --id <id> [--description <text>] [--amount <amount>] [--category <name>] [--category-id <id>] [--budget-id <id>] [--date <yyyy-MM-dd>]
  expense-cli delete --id <id>
  expense-cli summary [--description <text>] [--month <1-12>] [--year <yyyy>] [--day <1-31>] [--category <name>]
  expense-cli export [--output <path>] [--format <csv|json|text>] [--mode <single|multiple>] [--description <text>] [--month <1-12>] [--year <yyyy>] [--day <1-31>] [--category <name>]
  expense-cli expense add|update|delete|list|summary|export (same options as above)
  expense-cli budget set --month <1-12> [--year <yyyy>] [--id <id>] --amount <amount>
  expense-cli budget list [--year <yyyy>]
  expense-cli budget update --month <1-12> [--year <yyyy>] --amount <amount>
  expense-cli budget remove --month <1-12> [--year <yyyy>]
  expense-cli budget summarize [--year <yyyy>]
  expense-cli category add --name <name>
  expense-cli category list
  expense-cli category update --id <id> --name <name>
  expense-cli category delete --id <id>
  expense-cli category summarize [--month <1-12>] [--year <yyyy>]
  expense-cli storage [info]
  expense-cli storage path
  expense-cli storage init
  expense-cli help
```

### Roadmap example

```bash
expense-cli category add --name Food
# Added category 66f41c2c-fc1f-4458-b114-39732a743dda: Food

expense-cli add --description "Lunch" --amount 20 --category Food --date 2026-08-06
# Added expense 0785fa3b-f67d-4577-b2df-ea3ef0cbdd75: Lunch 20.00 [Food] 2026-08-06

expense-cli list
# 0785fa3b-f67d-4577-b2df-ea3ef0cbdd75 | Lunch | 20.00 | 2026-08-06 | Food

expense-cli summary
# Total: 20.00 Count: 1 Month:  Year:
#   Food: 20.00 (1)

expense-cli delete --id 0785fa3b-f67d-4577-b2df-ea3ef0cbdd75
# Deleted expense 0785fa3b-f67d-4577-b2df-ea3ef0cbdd75.
```

### Categories, dates and budgets

```bash
expense-cli budget set --month 8 --amount 15
# Set budget 2026-08: 15.00

expense-cli summary --month 8
# Total: 20.00 Count: 1 Month: 8 Year: 2026
#   Food: 20.00 (1)
# Budget: 15.00 Remaining: -5.00
# Warning: budget exceeded by 5.00 (budget 15.00, spent 20.00)
```

Budget warnings are advisory: the summary still exits with `0`, so scripts can
display the warning without failing.

### Export

```bash
expense-cli export --output august.csv --month 8
# Exported 2 expense(s) to /path/to/august.csv

expense-cli export --format json --mode multiple --output exports
# Exported 1 expense(s) to /path/to/exports/Food.json
# Exported 1 expense(s) to /path/to/exports/Uncategorized.json
```

Formats are `csv` (default), `json` and `text` (pipe-delimited). In
`multiple` mode there is one file per category (default directory `exports/`);
every file is audited in the result with its path, category, row count, byte
size and SHA-256. CSV columns are
`Id,Description,Amount,Date,Category,CreatedAt,UpdatedAt`, with quoting for
fields containing commas, quotes or newlines.

### Built-in help

```bash
expense-cli --help
expense-cli expense add --help
expense-cli budget --help
expense-cli --version
```

Help is generated from the command tree itself (descriptions come from each
module's nested constants), so it always matches the shipped commands.

## Data storage

By default the CLI reads and writes `expenses.json`, `budgets.json` and
`categories.json` in a per-user data directory
(`ExpenseTracker` under the OS local application-data folder). Override the
directory with `EXPENSE_TRACKER_DATA_DIR`:

```bash
EXPENSE_TRACKER_DATA_DIR=~/expense-tracker expense-cli storage path
```

Directory resolution (first match wins): a direct rooted path or a custom
environment-variable name passed to the storage service, then
`EXPENSE_TRACKER_DATA_DIR`, then the platform default. Paths are resolved with
`System.IO.Path` and validated (rooted directories only, plain file names
only, containment-checked), so the same build works on Windows, Linux and
macOS.

Select the storage format with `Storage:Mode` configuration
(`Json` default, `Csv`, or `Text`):

```bash
Storage__Mode=Csv expense-cli storage path
# /home/you/.local/share/ExpenseTracker/expenses.csv
```

Use the `storage` commands to inspect or prepare the data files:

```bash
expense-cli storage          # Same as: expense-cli storage info
expense-cli storage info     # Per-file path, existence, size, last-modified
expense-cli storage path     # Resolved data-file paths, suitable for scripts
expense-cli storage init     # Create the data directory and files when missing
```

`storage init` is safe to run repeatedly: existing files are left untouched.
Writes are atomic (temporary file + move) and reads are served from a
stamp-validated in-memory cache, so unchanged files are not re-read.
A missing or empty file is treated as an empty list. Malformed data returns a
`Storage.Data.Corrupt` error and IO failures return `Storage.Data.IOFailure`,
without echoing filesystem paths.

```json
// expenses.json (Json mode)
[
  {
    "Id": "0785fa3b-f67d-4577-b2df-ea3ef0cbdd75",
    "Description": "Lunch",
    "Amount": 20.00,
    "Date": "2026-08-06T00:00:00",
    "Category": "Food",
    "CreatedAt": "2026-08-06T12:00:00",
    "UpdatedAt": "2026-08-06T12:00:00"
  }
]
```

## Exit codes

| Code | Meaning |
| ---- | ------- |
| `0`  | Success (including an advisory budget-exceeded warning) |
| `1`  | Validation, not-found, conflict or storage failure — printed as `Code: Description` on stderr |
| `2`  | Invalid usage — unrecognized command/option, malformed option value, or invalid export format/mode, reported with a `[USAGE]` prefix |

Successful output goes to stdout; errors and usage problems go to stderr, so
the tool composes cleanly in shell pipelines.

## Architecture

The codebase is organised as vertical slices. Each feature owns its request
handler, validation and response models; the CLI only parses input, renders
output and composes the handlers.

```text
src/
  ExpenseTracker.Application/                    Business logic, domain and persistence
    Domain/                                      Resource-owned domain model
      Expenses/                                  Entity, constraints, defaults, errors,
                                                 validation, filter, messages, logger, method, repository
      Budgets/                                   Monthly budget entity and the same supporting files
      Categories/                                Category entity and the same supporting files
      Common/                                    Shared calendar constraints, errors and validation
    Feature/                                     Vertical-slice handlers (request -> ErrorOr<T>)
      Expenses/                                  Add, Update, Delete, List, Summarize (+ Models, DI)
      Budgets/                                   Set, List, Update, Remove, Summarize (+ Models, DI)
      Categories/                                Add, List, Update, Delete, Summarize (+ Models, DI)
      Exports/                                   Multi-format, multi-file export with per-file audit
      Common/                                    Error formatting extensions
      DependencyInjection.cs                     AddFeatures facade
    Infrastructure/
      Storages/                                  Cross-platform path resolution, storage modes,
                                                 errors, defaults, constraints, logger
      Repositories/                              JSON/CSV/text-backed repositories with
                                                 stamp-validated cache and atomic writes
      DependencyInjection.cs                     AddInfrastructure registration
  ExpenseTracker.Cli/                            Presentation only
    Program.cs                                   Thin entry point (Main -> RunAsync)
    ExitCodes.cs                                 0 success / 1 failure / 2 usage
    Formatting/                                  Shared money formatting
    Modules/
      Root/                                      RootCommands (tree, help, UseCli), AddCli/AddCliLogging,
                                                 CliDependencyInjection, text-writer logging
      Expenses/                                  ExpenseCommands partials (one file per subcommand)
                                                 + Formatter + Constant (nested Arguments/Commands/
                                                   Messages/Examples, with per-command Results)
      Budgets/                                   BudgetCommands partials + Formatter + Constant
      Categories/                                CategoryCommands partials + Formatter + Constant
      Exports/                                 ExportCommands (+ Constant)
      Storage/                                   StorageCommands (+ Formatter + Constant)
      CommandHelpers.cs                          Shared option/filter/date/error helpers
tests/
  ExpenseTracker.Unit.Test/                      Domain, handler, store and DI tests
  ExpenseTracker.Integration.Test/               Real-storage workflows per module
  ExpenseTracker.Cli.Test/                       Formatter/message/constant specs and full CLI workflows
```

### Responsibilities

| Concern | Location |
| ------- | -------- |
| Parse commands and read arguments | `ExpenseTracker.Cli` with `System.CommandLine` |
| Show help and display results | CLI modules (`Modules/*`), generated help from the command tree |
| Validate request fields | Each feature handler's `ValidateRequest(Request)` |
| Field rules | `Domain/*/ *Validation`, shared calendar rules in `Domain/Common` |
| Business construction (timestamps, defaults) | Domain `*Method` classes (validation-free) |
| Expense/budget/category operations | Feature slices under `Feature/Expenses`, `Feature/Budgets`, `Feature/Categories` |
| Export (formats, modes, audit) | `Feature/Exports` |
| Define repository contracts | `Domain/Expenses/IExpenseRepository`, `Domain/Budgets/IBudgetRepository`, `Domain/Categories/ICategoryRepository` |
| Response models (DTOs, summaries) | `Feature/*/Models.cs` — handlers never return domain entities |
| Serialize/deserialize stored data | `Infrastructure/Repositories` (`JsonDataStore`, `CsvDataStore`, shared cache/file core) |
| Resolve storage paths cross-platform | `Infrastructure/Storages/ExpenseTrackerStorageService` |
| Inspect/init storage files | `storage` commands in `ExpenseTracker.Cli` |
| CLI strings (arguments, commands, examples, results) | Nested `Constants` classes in each module's `*Commands.Constant.cs` |
| Wire dependencies at startup | `AddInfrastructure`, feature `Add*Features`, and the CLI's `AddCli`/`UseCli` |

Slice handlers return `ErrorOr<T>` instead of throwing for expected failures.
Validation and handler pipelines use railway-style composition
(`Then` / `ThenAsync` / `ThenDo` / `ElseDo`) instead of long `if`/`else`
chains. The CLI composes and renders those results, while unexpected failures
are surfaced at the process boundary.

### Task runner

`Makefile` is the sole task runner; CI calls the same Make targets so local
and CI commands cannot drift:

```bash
make ci        # restore + format check + build + tests with coverage gate
make smoke     # end-to-end CLI smoke test (Unix shells)
make help      # list all targets
```

Targets: `restore`, `format`, `format-fix`, `build`, `run` (`ARGS=...`),
`test`, `coverage`, `ci`, `clean`, `publish` (`RID=... VERSION=...`), `smoke`,
`sdk-version`, `changelog` (`VERSION=...`).

## CI/CD

| Workflow | Trigger | What it does |
| -------- | ------- | ------------ |
| `CI` | Push or PR to `main`/`develop`/`dev`, manual dispatch | One Ubuntu job running the Makefile targets (`make restore/format/build/coverage`) with the 90/80 coverage gate and a coverage artifact. A Windows smoke job runs the same Make targets (GNU Make via Chocolatey, Git Bash shell) only on `main` pushes or manual dispatch. |
| `Release` | Tag `v*.*.*` or manual dispatch | Verifies with `make restore/build/test`, publishes self-contained single-file binaries via `make publish` for `linux-x64`, `osx-arm64` and `win-x64`, generates `SHA256SUMS` and creates a GitHub release. |
| `Pages` | Push to `main` touching `docs/`, manual dispatch | Deploys the static manual in `docs/` to GitHub Pages. |

The pipelines are intentionally small to stay within free-tier GitHub Actions
minutes: no macOS matrix, no duplicate restore/build jobs, no package
publishing, and documentation-only changes are ignored. Specifically:

- superseded CI runs are cancelled via workflow concurrency
- NuGet packages are cached between runs
- the Windows job (2× minute multiplier) runs only on `main` pushes or manual dispatch
- job timeouts (5–10 min) are sized to observed ~1–3 min runs, so a hung job stops early
- artifact retention is short: coverage reports 3 days, intermediate release
  artifacts 1 day (release assets themselves are permanent)
- Dependabot runs monthly with grouped minor/patch updates (one PR per group:
  `microsoft-extensions`, `test-stack`, `runtime`, `github-actions`), majors as
  individual PRs, at most one open PR per ecosystem, labelled so dependency
  bumps group correctly in the release notes

Create a release by pushing a semantic-version tag:

```bash
git tag v1.0.0
git push origin v1.0.0
```

### Release notes and changelog

GitHub release notes are auto-generated from PR titles — Conventional Commits,
grouped by the label-based categories in `.github/release.yml` (Features,
Bug Fixes, Dependencies, Build & CI/CD, …). On every tag, the release workflow
also maintains [`CHANGELOG.md`](CHANGELOG.md): it runs
`make changelog VERSION=<version>`, which folds the Conventional Commits since
the previous tag into a new `## [<version>]` section (clearing the
`## [Unreleased]` staging notes), regenerates the manual's changelog page
(`docs/changelog.html`) from it, then commits both files to `main` as
`chore(release): add changelog for v<version>` and dispatches the Pages
workflow so the live manual updates in the same run. That bot push uses
`GITHUB_TOKEN`, which does not trigger workflows, so it costs no CI minutes.
Preview a section locally with
`dotnet run scripts/update-changelog.cs -- --version <version> --dry-run`; the
generator is idempotent — re-running it for an existing version is a no-op.

## License

[MIT](LICENSE)
