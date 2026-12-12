# net-expense-tracker-cli

A cross-platform expense tracker command-line interface built with .NET.

> **Status:** Early scaffold. The solution, projects, and tooling are in
> place, but the expense-tracking features are not implemented yet. The CLI
> currently prints `Hello, World!`.

## Planned features

The intended feature set (from the project description in
`src/ExpenseTracker.Cli/ExpenseTracker.Cli.csproj`) is:

- [ ] JSON storage for expenses
- [ ] Expense categories
- [ ] Monthly budgets
- [ ] CSV export

None of these are available yet — they are planned, not shipped.

## Prerequisites

- [.NET SDK 11.0.100](https://dotnet.microsoft.com/download) or later.
  The exact SDK version is pinned in [`global.json`](global.json), so run
  `dotnet --version` inside the repo to confirm the pinned SDK resolves.
- Git

## Getting started

```bash
git clone https://github.com/phatngth-dev/net-expense-tracker-cli.git
cd net-expense-tracker-cli

dotnet restore net-expense-tracker-cli.slnx
dotnet build net-expense-tracker-cli.slnx
```

Run the CLI (currently a stub that prints `Hello, World!`):

```bash
dotnet run --project src/ExpenseTracker.Cli/ExpenseTracker.Cli.csproj
```

Or run the built binary directly (`expense-cli`, or `expense-cli.exe` on
Windows):

```bash
dotnet build src/ExpenseTracker.Cli/ExpenseTracker.Cli.csproj
./src/ExpenseTracker.Cli/bin/Debug/net11.0/expense-cli
```

## Testing

```bash
dotnet test net-expense-tracker-cli.slnx
```

Tests use xUnit v3 on the Microsoft Testing Platform (configured in
`global.json`). `ExpenseTracker.Unit.Test` contains 330 test cases covering
the expense, budget, and shared calendar (`Domain/Common`) domains: error codes and descriptions, field
validation (expense ID, description, amount, category; budget amount;
shared year/month/day/date), `ExpenseFilter` matching and date-criteria validation,
the `Expense` and `Budget` models (including `BudgetStatus.Evaluate`
spent-vs-budget checks), the
constraint/default/message constants, and the logging extensions; the CLI and
integration test projects contain no tests yet and report
`Zero tests ran` individually.

To collect coverage with the repo-local `dotnet-coverage` tool
(see [`dotnet-tools.json`](dotnet-tools.json)):

```bash
dotnet tool restore
dotnet dotnet-coverage collect "dotnet test net-expense-tracker-cli.slnx"
```

## Project structure

```text
.
├── global.json                          # Pin SDK 11.0.100 + test runner
├── net-expense-tracker-cli.slnx         # Solution file
├── dotnet-tools.json                    # Local tools (dotnet-coverage)
├── src/
│   ├── ExpenseTracker.Application/      # Application library
│   └── ExpenseTracker.Cli/              # CLI executable (expense-cli)
└── tests/
    ├── ExpenseTracker.Cli.Test/         # CLI tests
    ├── ExpenseTracker.Integration.Test/ # Integration tests
    └── ExpenseTracker.Unit.Test/        # Unit tests
```

| Project                             | Description                                                                 |
| ----------------------------------- | --------------------------------------------------------------------------- |
| `ExpenseTracker.Cli`                | Executable (`expense-cli`). References `System.CommandLine`; entry point is currently a `Hello, World!` stub. |
| `ExpenseTracker.Application`        | Class library. References `Microsoft.Extensions.Hosting` and `ErrorOr`; no application logic yet. |
| `ExpenseTracker.Cli.Test`           | Tests for the CLI project.                                                  |
| `ExpenseTracker.Integration.Test`   | Integration tests across the application and CLI.                           |
| `ExpenseTracker.Unit.Test`          | Unit tests for the application library.                                     |

## Tech stack

- **Runtime:** .NET 11 (`net11.0`), nullable reference types and implicit
  usings enabled
- **CLI:** `System.CommandLine` 3.0.1 (referenced, not wired up yet)
- **Application:** `Microsoft.Extensions.Hosting` 11.0.1, `ErrorOr` 2.1.1
- **Tests:** xUnit v3 4.0.4, AwesomeAssertions 9.6.0, Moq 4.20.72,
  Microsoft.NET.Test.Sdk 18.13.0, Microsoft Testing Platform
- **Coverage:** `dotnet-coverage` 18.12.0 (local tool)

## Development notes

- `global.json` pins the SDK and selects the Microsoft Testing Platform
  test runner — check `dotnet --version` output when building.
- `.vscode/settings.json` sets `net-expense-tracker-cli.slnx` as the
  default solution for VS Code.
- `.editorconfig` and `.gitignore` (standard .NET ignore rules, so
  `bin/`/`obj/` output is not committed) are included at the repo root.

## License

No license has been specified yet.
