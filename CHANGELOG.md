# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

Release sections are generated from Conventional Commit subjects with
`make changelog VERSION=<version>` (also run automatically by the release
workflow on every tag). Add work-in-progress notes under
`## [Unreleased]`; the next release folds them, with the commit history,
into its own section.

## [Unreleased]

### Features

- Expense budgets, categories, summaries, and CSV/JSON/text export
  (single-file and per-category multi-file with per-file audit records)
- JSON, CSV, and text storage modes with stamp-validated caching and
  atomic writes
- Full CLI: `expense`, `budget`, `category`, `export`, and `storage`
  command modules with root-level aliases, generated help, and
  success/failure/usage exit codes
- GNU Make task runner (`make help`) with a .NET file-based coverage gate

## [1.0.0] - 2026-12-12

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
