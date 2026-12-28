# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 5fac088aace580c78320d58bacc46c7f663b9a56..c387217df75b96aec0fc800bee6e99814a13c56e
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: tools/dev-cli/endpoints/workflow-release-steps.cs:133

Violation. The Amuru beta.19 bump makes the missing-gh branch in LocateCiRunAsync unreachable. Trigger (produced by the bump): run release mode where gh is not on PATH. In beta.18, CaptureAsync threw Win32Exception, and the catch at line 133 returned LocateRunStatus.GhUnavailable. In beta.19 (timewarp-amuru commit ddef35fd), a command built with WithNoValidation returns a CommandOutput with NotFound = true and ExitCode = -1, and does not throw. Impact: the code falls through to the ExitCode != 0 check at line 138 and returns GhFailed. The operator is told gh run list failed and to retry or run 'gh auth login', not that the gh CLI is required and must be installed. The release still aborts. The try/catch is now dead code for a missing program. Fix: delete the try/catch, assign runListCommandOutput directly, and return GhUnavailable when runListCommandOutput.NotFound is true, before the ExitCode check. Amuru made the same change to its own dev CLI in commit ea8c1f18. Recurrence: beta.19 adds MockSetup.ProgramNotFound(), which lets a test cover this branch; an analyzer that flags catching Win32Exception around a no-validation Amuru call would prevent repeats across repos.

## Reviewer summary

I reviewed task 035 at c387217. The four package bumps match the task, and beta.42 is the version the audit was allowed to write, because v2.0.0-beta.41 is already tagged. Passing the numeric run ID to Download is correct: Amuru.Tools beta.19 takes a long and formats it with the invariant culture itself.

There is one open bug, M1. Amuru beta.19 changed how a missing program is reported. With WithNoValidation it now returns a result with NotFound set, where beta.18 threw Win32Exception. The release step still relies on that exception to detect a missing gh CLI, so that branch no longer runs. The release still aborts, but with the generic "gh run list failed" message that suggests retrying or logging in, not the one that says to install gh. The compiler cannot catch this, so the clean build does not cover it.

I ran no build, test or audit. I confirmed M1 by reading the Amuru source at both version tags and by checking that the NotFound member is in the beta.19 assembly and not in beta.18. The recorded results cover the build, the dev CLI self-install and the audit. They also say plainly that the artifact download was not exercised. The implementer's goal restatement matches the task, so I recorded no misread. I added a short review note to work.md; its disposition is pending the fix for M1.

## Reviewer detail

fix pass needed for open findings M1
