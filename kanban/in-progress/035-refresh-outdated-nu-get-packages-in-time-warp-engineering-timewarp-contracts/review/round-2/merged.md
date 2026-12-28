# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: c387217df75b96aec0fc800bee6e99814a13c56e..65f8c83848f48f82b90f5c661d22266c667fe9c0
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
- Location: tools/dev-cli/endpoints/workflow-release-steps.cs:130

Violation, now fixed. The Amuru beta.19 bump made the missing-gh branch in LocateCiRunAsync unreachable, because a no-validation command returns CommandOutput.NotFound = true with exit code -1 where beta.18 threw Win32Exception. Trigger (produced by the bump): run release mode where gh is not on PATH. Impact: the operator was told that gh run list failed, not that gh must be installed. Fix applied in fdade29: the try/catch is deleted and GhUnavailable is returned when runListCommandOutput.NotFound is true, before the ExitCode check. Verified against command-result.cs at Amuru tag v3.0.0-beta.19 and the recorded probe of both paths. Recurrence: Amuru beta.19 adds MockSetup.ProgramNotFound(), which a future test can use to cover this branch.

## Reviewer summary

Round 2 reviewed the fix delta for task 035 at 65f8c83. M1 is fixed, there are no new findings, and the disposition is clean.

The fix in fdade29 removes the dead Win32Exception catch in LocateCiRunAsync. It now returns GhUnavailable when the gh result has NotFound set, before the exit code check. In the Amuru source at tag v3.0.0-beta.19, a no-validation capture of a missing program returns NotFound = true with exit code -1, so the operator again sees the message to install gh. A gh that runs and fails still returns GhFailed with its stderr. No other Win32Exception handling remains in the repo.

I ran no build, test or audit. The implementer recorded a CLI self-install after the package bump, a zero-warning build, and a probe of both the missing-gh and failing-gh paths against the rebuilt dev.dll. No committed test covers this branch, and the artifact download was not exercised. The first real release run will be the first use of the numeric run ID download call.

The global using for System.Globalization in tools/dev-cli/global-usings.cs no longer has a user in the dev CLI that I could find. It is harmless and I did not raise it as a finding.

The goal restatement matches the task, so I recorded no misread. I added the round 2 disposition to work.md and left it unstaged for the host.
