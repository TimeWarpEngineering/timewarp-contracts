# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: c387217df75b96aec0fc800bee6e99814a13c56e..65f8c83848f48f82b90f5c661d22266c667fe9c0
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: tools/dev-cli/endpoints/workflow-release-steps.cs:130

Violation, now fixed. The Amuru beta.19 bump made the missing-gh branch in LocateCiRunAsync unreachable, because a no-validation command returns CommandOutput.NotFound = true with exit code -1 where beta.18 threw Win32Exception. Trigger (produced by the bump): run release mode where gh is not on PATH. Impact: the operator was told that gh run list failed, not that gh must be installed. Fix applied in fdade29: the try/catch is deleted and GhUnavailable is returned when runListCommandOutput.NotFound is true, before the ExitCode check. Verified against command-result.cs at Amuru tag v3.0.0-beta.19 and the recorded probe of both paths. Recurrence: Amuru beta.19 adds MockSetup.ProgramNotFound(), which a future test can use to cover this branch.

## Reviewer notes

Reviewed the delta since round 1: commit fdade29 in workflow-release-steps.cs and the updated work.md record. Read the no-validation capture path in the Amuru source at tag v3.0.0-beta.19 and confirmed that a missing program returns NotFound = true with exit code -1, so checking NotFound before ExitCode restores the GhUnavailable outcome. Confirmed that workflow-release-command.cs still maps GhUnavailable to the install-gh message and GhFailed to the retry or login message. A search found no other Win32Exception handling in the repo. The recorded results cover the fix with a probe of the missing-gh and failing-gh paths. The goal restatement matches the task. M1 is fixed and there are no new findings.
