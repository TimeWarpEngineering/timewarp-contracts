# Remove the TWA0023, TWA0053, TWA0054 opt-out and fix the repo under TimeWarp.SourceGenerators 1.0.0-beta.21

## Description

Task 016 takes `TimeWarp.SourceGenerators` 1.0.0-beta.21 and switches TWA0023, TWA0053 and
TWA0054 off in `.editorconfig` so the repo can merge and release. This task removes those three
lines and fixes what the rules then report.

| Rule | What it reports |
|------|-----------------|
| TWA0023 | identifiers that do not end with their type stem |
| TWA0053 | comments outside a Purpose, Design, or Open Questions region |
| TWA0054 | dated text in regions |

One known conflict to settle here, seen in timewarp-mediator: a shipped project that keeps
CS1591 on needs an XML doc comment on every public member, and TWA0053 reports those comments.
timewarp-architecture and timewarp-terminal silence CS1591 on every project, so XML docs are
not required there. Follow that unless this repo has a reason to keep them, and say which way
it went in `## Results`.

The same cleanup in timewarp-nuru is task 610.

## Goal (implementer restatement)

Task 016 took TimeWarp.SourceGenerators 1.0.0-beta.21 and turned TWA0023, TWA0053, and TWA0054 off so the repo could merge. This task turns those three rules back on at their default severity and clears every diagnostic they report.

An identifier whose type already names the role ends with that type's stem. A second instance of the same type keeps the stem and adds a qualifier in front. A public name on the shipped package stays as it is unless a rename is unavoidable, and each such rename is listed in Results.

A comment lives only inside a file's Purpose, Design, or Open Questions region. A comment that only restates the code is deleted. The reason a file is shaped the way it is moves into Design. Text inside those regions does not carry a task number or a since, until, before, from, or as-of date.

Shipped projects do not require XML documentation comments. Task 015 already decided that `///` is not an exception to the region rule, and that operation text lives on `[Operation]`, not in a doc comment. Documentation generation stays off, so the compiler does not emit CS1591 and the repo does not silence it with `NoWarn`. The analyzer-suppressions check rejects a new CS1591 suppression.

## Depends on

- 016

## Checklist

- [x] The three `dotnet_diagnostic.TWA00xx.severity = none` lines that name this task are gone from `.editorconfig`
- [x] The build is clean under TWA0023, TWA0053 and TWA0054 at their default severity
- [x] The CS1591 choice for shipped projects is made and recorded in `## Results`
- [x] No public API name changes in a shipped package, or each one is listed in `## Results`
- [ ] `ganda repo audit` passes

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven
- Implement oracle: implemented by implementer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25a68-465f-78f3-abb8-e416b36ff120, max-turns 500, Done — 2026-12-09T11:02:30Z
- Audit fix: removed the root CS1591 `NoWarn`. Documentation generation stays unset, so the compiler does not emit CS1591.
- Review oracle: Claude Code (anthropic, model claude-opus-5-5), body tw-implementation-review, effort 3, roster general, turn cap 200, 1 round, disposition accepted-exceptions (0 open) — 2026-12-09
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session b10ddc72-d370-4f7c-8167-28d2f64371d6, max-turns 200, artifacts general.md, merged.md, disposition.md — 2026-12-09T11:04:46Z

## Results

TWA0023, TWA0053, and TWA0054 are on at their default severity, and the solution build is clean under those three rules. XML documentation comments are not required. `GenerateDocumentationFile` stays unset on the shipped project, so the compiler does not emit CS1591, and root `Directory.Build.props` does not silence it. A `NoWarn` for CS1591 was a new analyzer suppression above the baseline. The `///` comments stay removed. That follows task 015: a comment lives only in Purpose, Design, or Open Questions, and operation text lives on the attribute. No shipped public name changed. `OperationBindings.Http`, `Cli`, and `Mcp`, and `OperationDescriptor.Kind` and `Bindings`, keep their names under an internal `TypeStemIdentifier` because those names are the catalog contract. The package version is `2.0.0-beta.38` because `2.0.0-beta.37` is already published. The host audit step runs `ganda repo audit`.

### How to validate

Smoke: `./bin/dev build`, then rebuild the dev-cli runfile, then run the contract test assembly with `--filter-class Given_`.

Expect: no TWA0023, TWA0053, or TWA0054 diagnostics, and the contract tests pass. `Http`, `Cli`, `Mcp`, `Kind`, and `Bindings` are still the property names.

- `./bin/dev build` — passed, 0 errors, 0 CS1591. TWA0023, TWA0053, and TWA0054: 0. Fifteen pre-existing TW0007 warnings remain (file-level usings in the test project). `GenerateDocumentationFile` is unset on `timewarp-contracts`.
- `dotnet build tools/dev-cli/dev.cs -c Release -t:Rebuild` — passed, 0 warnings. The solution build does not compile this runfile.
- `./bin/dev test <edited test files>` — the `test` route takes no file arguments (`Unknown command`).
- `dotnet run --file tests/timewarp-contracts-tests/operation-attribute-details-tests.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). Failed CS0234. CI runs the suite.
- `dotnet run --file tests/timewarp-contracts-tests/operation-attribute-group-tests.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). Failed CS0234. CI runs the suite.
- `dotnet run --file tests/timewarp-contracts-tests/operation-attribute-title-tests.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). Failed CS0234. CI runs the suite.
- `dotnet run --file tests/timewarp-contracts-tests/operation-catalog-details-tests.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). Failed CS0234. CI runs the suite.
- `dotnet run --file tests/timewarp-contracts-tests/operation-catalog-group-tests.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). Failed CS0234. CI runs the suite.
- `dotnet run --file tests/timewarp-contracts-tests/operation-catalog-tool-hint-tests.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). Failed CS0234. CI runs the suite.
- `dotnet run --file tests/timewarp-contracts-tests/tool-hint-attribute-tests.cs` — not a standalone runfile (no `#if !JARIBU_MULTI`). Failed CS0234. CI runs the suite.
- `dotnet tests/timewarp-contracts-tests/bin/Release/net11.0/timewarp-contracts-tests.dll --filter-class Given_` — passed, 29 succeeded, 0 failed. Covers the seven edited test files.

### Review disposition

- Rounds: 1. Roster: general. Effort 3 (by-diff budget, 933 lines).
- Final counts: bug 0, suggestion 0, nit 1 (wontfix). Open 0.
- Disposition: `accepted-exceptions`. M1 (nit): the `dev.cs` header that held the `self-install` bootstrap steps
  was deleted. It is wontfix because the `tw-dev-cli` skill documents the bootstrap and the Design region still
  names `self-install`.
- The reviewer checked: `TypeStemIdentifier` is the opt-out that TWA0023 supports (beta.21 readme), not a silencing.
  The test edits are renames only, with no changed assertion or expected value. The deleted XML doc facts are already
  in the Design regions. No XML doc file shipped before this change. No gates were re-run.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

## Review

- Round 1: Done
