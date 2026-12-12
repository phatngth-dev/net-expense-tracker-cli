# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

This changelog is maintained manually. Add work-in-progress notes under
`## [Unreleased]`; when releasing, move them into a new
`## [<version>] - <date>` section above the previous release, mirror
the change in `docs/changelog.html`, and add the release at the top of
[`RELEASE.md`](RELEASE.md) (newest first).

## [Unreleased]

## [1.0.0] - 2026-12-12

### Highlights

- Expenses with categories and monthly budgets: automatic assignment by
  month or explicit assignment by budget ID (period-checked), with
  over-budget warnings in summaries
- JSON, CSV, and text storage modes with stamp-validated caching and
  atomic writes; multi-format export (single or per-category files) with
  per-file audit records (count, size, SHA-256)
- Full modular CLI (`expense`, `budget`, `category`, `export`, `storage`)
  with generated help, root-level aliases, and 0/1/2 exit codes
- GNU Make task runner, coverage gate (90% line / 80% branch), and
  CI/Release/Pages GitHub workflows

### Features

- feature: wire handler registration
- budgets: add budget feature handlers
- expenses: add expense feature handlers
- domain: add expense and budget methods
- domain: add budgets and shared calendar
- expenses: add expense domain and tests

### Refactoring

- domain: drop validation from methods
- domain: add regions and default tests

### Documentation

- update test count for new features

### Build & CI/CD

- init .NET 11 expense tracker solution
