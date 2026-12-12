# Releases

All released versions of `expense-cli`, **newest first** — the latest
release is always at the top of the list, directly below the "Latest"
marker. This file is maintained manually (same process as
[`CHANGELOG.md`](CHANGELOG.md)); the content of each section mirrors the
notes and asset list published on the matching
[GitHub release](https://github.com/phatngth-dev/net-expense-tracker-cli/releases).

## How to add a release

1. Add the new section at the **top** of the list below, above the
   previous release — never append it at the bottom. Keep the
   `## [x.y.z] - YYYY-MM-DD` heading format and move the **Latest**
   marker to the new section.
2. Fill in the highlights, assets table and notes the same way they
   appear on the GitHub release page (the `Release` workflow creates the
   release with auto-generated notes; edit them on GitHub afterwards if
   needed, then mirror the final text here).
3. Move the `## [Unreleased]` notes in [`CHANGELOG.md`](CHANGELOG.md)
   into a `## [<version>] - <date>` section and mirror that change in
   [`docs/changelog.html`](docs/changelog.html).
4. Commit `RELEASE.md`, `CHANGELOG.md` and `docs/changelog.html`
   together (for example `docs: add release notes for v<x.y.z>`), then
   tag (`git tag v<x.y.z>`) and push the tag.

Asset links below point at the matching GitHub release download. Verify
any download with `sha256sum --check SHA256SUMS` (Linux) or
`shasum -a 256 -c SHA256SUMS` (macOS). The binaries are self-contained —
no .NET runtime required. To build from source instead:
`make restore && make build`.

---

## [1.0.0] - 2026-12-12 — Latest

**[`expense-cli v1.0.0`](https://github.com/phatngth-dev/net-expense-tracker-cli/releases/tag/v1.0.0)**

First stable release of `expense-cli`, a cross-platform .NET 11
command-line expense tracker backed by local files — no database, no
server, no account.

### Highlights

- **Expenses** — add, update, delete and list, with filtering by
  description, month, year, day and category; summaries for all expenses
  or a specific month (of the current year when no year is given),
  grouped by category.
- **Categories** — full CRUD with integrity rules: an explicitly
  referenced category must exist, renames cascade to expenses, and
  in-use categories cannot be deleted. Category usage summaries
  included.
- **Monthly budgets** — set/list/update/remove/summarize budgets with
  unique IDs. Expenses are auto-assigned to their month's budget or
  explicitly via `--budget-id` (period-checked; `--budget-id 0` on
  update clears back to automatic), with advisory over-budget warnings
  in summaries.
- **Export** — CSV, JSON or text, as a single file or one audited file
  per category (path, count, byte size and SHA-256 per file).
- **Storage modes** — JSON, CSV and text (`Storage:Mode`) over one
  cross-platform path resolver (`EXPENSE_TRACKER_DATA_DIR`), with
  stamp-validated caching and atomic writes.
- **CLI** — modular command tree (`expense`, `budget`, `category`,
  `export`, `storage`, plus root-level expense aliases), generated
  help, `--version`, and 0/1/2 success/failure/usage exit codes.
- **Tooling** — GNU Make task runner, format check, and a 90% line /
  80% branch coverage gate enforced in CI.

### Assets

| Asset | Platform |
| ----- | -------- |
| [`expense-cli-1.0.0-linux-x64.tar.gz`](https://github.com/phatngth-dev/net-expense-tracker-cli/releases/download/v1.0.0/expense-cli-1.0.0-linux-x64.tar.gz) | Linux x64 |
| [`expense-cli-1.0.0-osx-arm64.tar.gz`](https://github.com/phatngth-dev/net-expense-tracker-cli/releases/download/v1.0.0/expense-cli-1.0.0-osx-arm64.tar.gz) | macOS (Apple silicon) |
| [`expense-cli-1.0.0-win-x64.zip`](https://github.com/phatngth-dev/net-expense-tracker-cli/releases/download/v1.0.0/expense-cli-1.0.0-win-x64.zip) | Windows x64 (`expense-cli.exe`) |
| [`SHA256SUMS`](https://github.com/phatngth-dev/net-expense-tracker-cli/releases/download/v1.0.0/SHA256SUMS) | SHA-256 checksums for every archive |

### Notes

- Expense and category IDs are positive integers assigned by the
  repositories in increasing order; data files written by pre-1.0 builds
  (Guid IDs) are not compatible — start from a fresh data directory or
  regenerate your files.
- See [`CHANGELOG.md`](CHANGELOG.md) for the full change history and the
  [manual](https://phatngth-dev.github.io/net-expense-tracker-cli/) for
  usage details.
