# Round 1 — merged findings
**Date:** 2026-12-03
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues

### M1 — Severity: nit — Status: wontfix
- File: source/timewarp-contracts/operation-attribute.cs:50 (also operation-descriptor.cs:33)
- Description: The new `Details` members have `///` summary blocks that repeat the Design-region text. The task's own decision bans `///` outside the Purpose, Design, and Open Questions regions.
- Suggestion: Remove these blocks together with the rest of the `///` in the library, in the repo-wide change.
- Source: general
- Disposition notes: wontfix for this task, decided by the review oracle (orchestrator). This task's What list does not include removing XML docs. Every other public member in both files uses `///`, so dropping only these two would leave each file inconsistent and could trip CS1591 if documentation generation is on. The repo-wide removal is follow-up work and should drop these with the rest.

## Duplicates / conflicts

- None. There was one reviewer.

## Evidence

- The prompt listed no screenshots under `evidence/`. This is a library change with no page to view.
