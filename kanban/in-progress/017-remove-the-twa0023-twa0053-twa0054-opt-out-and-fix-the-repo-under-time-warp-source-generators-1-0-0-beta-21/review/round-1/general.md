# Round 1 — general
**Date:** 2026-12-09
**Scope reviewed:** branch vs master, all 36 files (source, tests, tools/dev-cli, props, .editorconfig, readme)

## Summary

The change removes the three task-017 opt-out lines from `.editorconfig`. It deletes every `///` doc comment in
`source/timewarp-contracts/` and adds a root `NoWarn` for CS1591. It renames locals, fields, and private record
members in tests and the dev CLI to their type stems. It also moves the few comments that carried a design reason
into Design regions. Shipped public names stay the same: an internal `TypeStemIdentifierAttribute` marks
`OperationBindings.Http/Cli/Mcp` and `OperationDescriptor.Kind/Bindings`, and each use gives a reason. Risk is
low. No test assertion or expected value changed (word diff: every test hunk is an identifier rename, 149/149
lines). The renamed dev-cli record members are private and used only in the same two files.

## Checks made

- Goal vs task: the restatement matches the task, including the CS1591 decision and the shipped-name rule. No misread.
- `.editorconfig`: all three `TWA00xx.severity = none` lines are gone. No other suppression was added.
- `TypeStemIdentifier` is the opt-out the rule supports, not a silencing. `~/.nuget/packages/timewarp.sourcegenerators/1.0.0-beta.21/readme.md:94`
  says the TWA0023 opt-out is `[TypeStemIdentifier("reason")]` and is matched by simple name. Every use gives a
  non-empty reason. Results lists the five members that keep their names.
- Removed XML docs: every public type that lost doc text already had a Design region with the same facts (the
  tri-state hints, MCP client defaults, Details/Group/Title blank rules, ReturnType/OneOf). Nothing in the deleted
  docs is missing from Design. On master no project set `GenerateDocumentationFile` (only dev-cli, set to false),
  so the beta.37 package shipped no XML doc file, and consumers lose no IntelliSense file.
- Version: `2.0.0-beta.37` is in the local NuGet cache, so it was published. The bump to beta.38 holds.
- Dev-cli renames: the `Color Color` pattern (`private BuildCommand BuildCommand`, `CancellationToken CancellationToken`)
  is legal, and the recorded dev-cli rebuild passed. Code comments moved into Design regions
  (`test-command.cs:9`, `workflow-release-steps.cs:8`, `build-command.cs` Design).
- Validation record: `./bin/dev build` passed with 0 TWA0023/53/54. The dev-cli runfile rebuild passed. The test
  assembly run with `--filter-class Given_` passed 29/29. The audit checklist item is left to the host audit node.
  The record covers the change.

## Issues

### Issue 1 — Severity: nit
- File: tools/dev-cli/dev.cs:1
- Description: The deleted header banner held the only bootstrap steps in the repo
  (`dotnet run tools/dev-cli/dev.cs -- self-install`, `direnv allow`). `bin/` is gitignored, so a fresh clone has no
  `./bin/dev`, and the root readme's `./bin/dev build` example does not say how to get it. The banner was usage text,
  not a restatement of the code. The Design region now mentions `self-install` only as a shared endpoint.
- Suggestion: Add one line to the `dev.cs` Purpose region, or to the root readme next to the `./bin/dev` block:
  "Bootstrap: `dotnet run --file tools/dev-cli/dev.cs -- self-install`".
- Status: open
