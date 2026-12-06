# Round 1 — merged findings
**Date:** 2026-12-07
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: kanban/in-progress/016-adopt-time-warp-source-generators-1-0-0-beta-21-with-twa0023-twa0053-and-twa0054-off-until-the-cleanup-task/task.md:61
- Description: The original checklist requires `./bin/dev build` and the tests to pass, and that item is marked done. `### How to validate` records `./bin/dev build` (0 errors, 15 pre-existing TW0007 warnings) and says `tests/timewarp-contracts-tests` compiled in that build and that CI runs the suite. `BuildCommand` only calls `DotNet.Build()` (`tools/dev-cli/endpoints/build-command.cs:76`). `./bin/dev test` is a separate command (`tools/dev-cli/endpoints/test-command.cs:13`). The record has no total, passed, failed, or skipped count from that command. `TimeWarp.SourceGenerators` moved from 1.0.0-beta.18 to 1.0.0-beta.21, so compiling the test project does not cover the checklist item.
- Suggestion: Run `./bin/dev test` from the worktree root and record total, passed, failed, and skipped under `## Results`. Fix any failure that run shows. Keep the checklist item open until that record exists.
- Source: general
- Disposition notes: fixed in implement-fix pass (2026-12-07). Ran `./bin/dev test` from the worktree root: Passed, total 29, succeeded 29, failed 0, skipped 0. Recorded under `## Results` gates and `### How to validate` in task.md; the Goal restatement now names the test pass.

## Evidence

No screenshots were listed for this review; none viewed. Evidence was the branch diff (`.editorconfig`, `Directory.Packages.props`), `BuildCommand` / `TestCommand`, and the `## Results` record in `task.md`.

## Duplicates / conflicts

- One reviewer. Nothing to collapse.
