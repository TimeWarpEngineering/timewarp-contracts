# Review framework

## Budget (by-diff)

- Lines changed: 53
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Scope

**Date:** 2026-11-29
**Host task:** kanban/in-progress/014-refresh-outdated-nu-get-packages-in-time-warp-engineering-timewarp-contracts/
**Diff scope:** branch `task/014-refresh-outdated-nu-get-packages-in-time-warp` vs `master` (`git diff master...HEAD`): `Directory.Packages.props` (1 line) and `task.md`
**Plan / brief:** bump TimeWarp.Terminal 2.0.0-beta.2 → 2.0.0-beta.3 (dev-only pin); leave `source/Directory.Build.props` `<Version>` alone
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review oracle claude-opus-5-5 (Claude Code, headless), session id not exposed

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading
  the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks
- Prior rounds are immutable; new work goes in `round-(N+1)/`
