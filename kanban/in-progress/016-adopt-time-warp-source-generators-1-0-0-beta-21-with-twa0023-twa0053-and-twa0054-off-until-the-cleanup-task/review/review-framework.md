# Review framework — task 016

**Date:** 2026-12-07
**Host task:** kanban/in-progress/016-adopt-time-warp-source-generators-1-0-0-beta-21-with-twa0023-twa0053-and-twa0054-off-until-the-cleanup-task/
**Diff scope:** branch `task/016-adopt-time-warp-source-generators-1-0-0-beta-21` vs `master` (three-dot). Product paths: `.editorconfig`, `Directory.Packages.props`. Kitchen: this task's `task.md`. The branch is one kanban-land commit behind `master` (`ef7e02d`); that commit changes no file content.
**Plan / brief:** Bump `TimeWarp.SourceGenerators` from 1.0.0-beta.18 to 1.0.0-beta.21, add the approved TWA0023 / TWA0053 / TWA0054 `none` block that names task 017, and leave those findings for task 017. Notes allow other stale pins when they build clean. The diff also moves `TimeWarp.Terminal` 2.0.0-beta.5 → 2.0.0-beta.6 and leaves `TimeWarp.Nuru` / `TimeWarp.Nuru.DevCli` at 4.0.0-beta.19.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** Implementer session 59cbb934-399a-4fa3-b084-dccc5339cc12 (claude, 2026-12-07). Review oracle: this walk, general, 2026-12-07. No separate review session id was exposed.

## Budget (by-diff)

- Lines changed: 96
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`

## Round 2

**Date:** 2026-12-07
**Diff scope:** delta since round 1. `b7a30ca` records the `./bin/dev test` pass and lands the round-1 review files. `9aa5cc2` adds the implement-fix session line. Product paths are unchanged in this delta (`.editorconfig`, `Directory.Packages.props`).
**Session IDs:** Review-2 oracle session 2a5899a1-c426-4258-a775-c5c852e05ed0 (grok-4.7, general, turn cap 80, 2026-12-07). Implement-fix session 0e13920b-4191-40a0-8a19-98db417efd9c.
