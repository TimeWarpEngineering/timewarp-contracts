# Round 1 — merged findings
**Date:** 2026-12-09
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues

### M1 — Severity: nit — Status: wontfix
- File: tools/dev-cli/dev.cs:1
- Description: The deleted header banner held the only in-repo bootstrap steps for `./bin/dev`
  (`dotnet run tools/dev-cli/dev.cs -- self-install`, `direnv allow`). `bin/` is gitignored, and the root readme
  shows `./bin/dev build` without saying how to get the binary.
- Suggestion: Add one bootstrap line to the `dev.cs` Purpose region or the root readme.
- Source: general
- Disposition notes: wontfix, decided by the review oracle (orchestrator) on 2026-12-09. The `tw-dev-cli` org skill
  documents the bootstrap (`dotnet run --file tools/dev-cli/dev.cs -- self-install`), and the org's own agents
  and maintainers are the consumers. The `dev.cs` Design region still names `self-install`. The gap is cosmetic
  and does not justify a fix round on a lint-cleanup task. A later readme pass can add the line.

## Evidence

No screenshots were listed under `evidence/`. The change has no UI.

## Duplicates / conflicts

- None. Single reviewer.
