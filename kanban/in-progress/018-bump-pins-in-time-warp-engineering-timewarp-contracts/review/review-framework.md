# Review framework — task 018

**Date:** 2026-12-07
**Host task:** kanban/in-progress/018-bump-pins-in-time-warp-engineering-timewarp-contracts/
**Diff scope:** branch `task/018-bump-pins-in-time-warp-engineering-timewarp` vs `master` (merge-base). Product files: `Directory.Packages.props`, `source/Directory.Build.props`, `readme.md`, `source/timewarp-contracts/readme.md`. Kitchen: `task.md`.
**Plan / brief:** Move the central `TimeWarp.Mediator` pin from 15.0.0-beta.10 to 15.0.0-beta.11, and set `<Version>` in `source/Directory.Build.props` from 2.0.0-beta.36 to 2.0.0-beta.37 (hyphen prerelease). The wave releases after merge.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** implementer session 28e598a1-99d8-4137-838f-9273f405d82a (claude-opus-5-5, 2026-12-07). Review oracle: grok, 2026-12-07 (no separate vendor session id on this launch).

## Budget (by-diff)

- Lines changed: 59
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
