# Review framework

## Budget (by-diff)

- Lines changed: 365
- Effort: 2
- TCB hits: none
- Roster axes: general
- Turn cap: 120 (--max-turns; cursor uncapped)

# Review framework — task 015

**Date:** 2026-12-03
**Host task:** kanban/in-progress/015-operation-carries-the-long-description-so-hosts-need-no-xml-doc-comments/
**Diff scope:** branch `task/015-operation-carries-the-long-description-so-hosts` vs `master` (commits c8c1320, 9978ce5, 34db5a4)
**Plan / brief:** add `OperationAttribute.Details` (long description, blank rule like `Group`/`Title`), carry it on `OperationDescriptor`, state the summary / long-text mapping and line-break rule in the Design region, tests for set, blank, and unset.
**Effort:** 2 (by-diff budget)
**Reviewer roster:** general
**Session IDs:** review oracle (claude, claude-opus-5-5), session id not exposed in print mode

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading
  the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to
  the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the
  command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
