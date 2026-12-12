# Task runner (GNU Make) - the sole task runner for local dev and CI.
# Usage: make <target> [CONFIG=Release] [VERSION=1.0.0] [RID=linux-x64] [ARGS="..."]
# Requires GNU Make and a Unix shell (bash); on Windows use Git Bash.

SHELL := /bin/bash
CONFIG ?= Release
VERSION ?= 1.0.0
RID ?= linux-x64
ARGS ?=
LINE_GATE ?= 90
BRANCH_GATE ?= 80
SLN := net-expense-tracker-cli.slnx
COVERAGE_DIR := artifacts/coverage
COVERAGE_FILE := $(COVERAGE_DIR)/coverage.xml

.PHONY: help sdk-version restore format format-fix build run test coverage ci clean publish smoke changelog

help: ## Show available targets
	@grep -E '^[a-zA-Z_-]+:.*?## .*$$' $(MAKEFILE_LIST) | sort | awk 'BEGIN {FS = ":.*?## "}; {printf "  %-12s %s\n", $$1, $$2}'

sdk-version: ## Print the installed .NET SDK version
	dotnet --version

restore: ## Restore dotnet tools and NuGet packages
	dotnet tool restore
	dotnet restore $(SLN)

format: ## Fail if sources are not formatted
	dotnet format $(SLN) --verify-no-changes --no-restore

format-fix: ## Apply formatting in place
	dotnet format $(SLN) --no-restore

build: ## Build (VERSION stamps the assembly)
	dotnet build $(SLN) -c $(CONFIG) --no-restore -p:Version=$(VERSION)

run: ## Run CLI from source (ARGS='expense add --description Lunch --amount 20')
	dotnet run --project src/ExpenseTracker.Cli/ExpenseTracker.Cli.csproj -c $(CONFIG) -- $(ARGS)

test: build ## Build, then run the test suite
	dotnet test $(SLN) -c $(CONFIG) --no-build --no-restore

coverage: build ## Run tests under coverage and enforce the line/branch gates
	dotnet tool restore
	dotnet coverage collect \
		"dotnet test $(SLN) -c $(CONFIG) --no-build --no-restore" \
		-s coverage.runsettings \
		-o $(COVERAGE_FILE) \
		-f cobertura \
		--nologo
	dotnet run scripts/check-coverage.cs -- $(COVERAGE_FILE) --line $(LINE_GATE) --branch $(BRANCH_GATE)

ci: restore format build coverage ## Full CI pipeline: restore, format, build, tests+coverage gate

clean: ## Remove build outputs and coverage artifacts
	dotnet clean $(SLN) -c $(CONFIG) --nologo -v q
	rm -rf artifacts

publish: ## Publish a self-contained single-file CLI for RID (used by release workflow)
	dotnet publish src/ExpenseTracker.Cli/ExpenseTracker.Cli.csproj \
		-c Release \
		-r $(RID) \
		--self-contained true \
		-p:PublishSingleFile=true \
		-p:IncludeNativeLibrariesForSelfExtract=true \
		-p:EnableCompressionInSingleFile=true \
		-p:DebugType=None \
		-p:DebugSymbols=false \
		-p:Version=$(VERSION) \
		-o staging/$(RID)

changelog: ## Update CHANGELOG.md and docs/changelog.html for VERSION from Conventional Commits since last tag
	dotnet run scripts/update-changelog.cs -- --version $(VERSION)

smoke: build ## End-to-end CLI smoke test against a temporary data directory (Unix shells)
	@set -e; \
	tmp=$$(mktemp -d); \
	trap 'rm -rf "$$tmp"' EXIT; \
	export EXPENSE_TRACKER_DATA_DIR="$$tmp/data"; \
	cli="./src/ExpenseTracker.Cli/bin/$(CONFIG)/net11.0/expense-cli"; \
	$$cli category add --name Food; \
	$$cli budget set --month 6 --year 2024 --amount 5; \
	$$cli expense add --description Lunch --amount 20 --category Food --date 2024-06-15; \
	$$cli expense summary --month 6 --year 2024 | grep -F 'Total: 20.00'; \
	$$cli expense summary --month 6 --year 2024 2>&1 | grep -F 'Warning: budget exceeded by 15.00'; \
	$$cli expense export --output $$tmp/out.csv; \
	grep -F 'Lunch,20.00' $$tmp/out.csv; \
	echo "smoke OK"
