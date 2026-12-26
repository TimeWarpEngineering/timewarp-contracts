# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 084739e27b5958348ed7cca0bd272e79c234c4d0..dad853c9e2ff5b1dd9b1793dfff0539c6bb08992
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: kanban/in-progress/029-remove-dev-cli-leftovers-add-the-license-file-and-split-the-package-pins/work.md:35

Violation, now fixed. Round 1: the Results said all 13 package versions were preserved although cc4aa4c changed six, and the recorded build ran before the pins changed. The fix pass rewrote the Results to list the six updates with their old and new versions and to name the package-pin-currency fixer as the source; these match the diff of Directory.Packages.props. It also recorded a ./bin/dev build on e770c5e, whose product files are the same as the reviewed head. The project.assets.json files (00:55:41) and assemblies (00:55:43) are newer than the pin change (00:52:06) and resolve Build.Tasks beta.5, Jaribu.TestingPlatform beta.27 and Amuru beta.18.

## Reviewer summary

M1 is fixed and no finding is open, so the review disposition is clean.

The fix pass changed only work.md; no product file changed after cc4aa4c. The Results now list the six TimeWarp package updates and name the `package-pin-currency` fixer as their source. I compared all 13 pins with the diff and the text is correct.

The implementer recorded a new `./bin/dev build` on e770c5e with zero warnings and zero errors. Files on disk support that: the restore output (00:55:41) and the built assemblies (00:55:43) are newer than the pin change (00:52:06). The restore output resolves Build.Tasks beta.5, Jaribu.TestingPlatform beta.27 and Amuru beta.18. The build's own output is not in the walk logs, so the zero-warning count is the implementer's statement. The same is true of the audit report marking the pin fixer as FIXED.

I ran no build, test or audit. I updated the review section of work.md with round 2, the final counts and the disposition.

Two things remain for CI on the pull request: confirming that TWA0023 no longer appears, and running the tests on the new Jaribu version. The branch is 15 commits behind master, but a trial merge had no conflicts.
