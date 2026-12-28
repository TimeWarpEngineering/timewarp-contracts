# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 5fac088aace580c78320d58bacc46c7f663b9a56..c387217df75b96aec0fc800bee6e99814a13c56e
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: tools/dev-cli/endpoints/workflow-release-steps.cs:133

Violation. The Amuru beta.19 bump makes the missing-gh branch in LocateCiRunAsync unreachable. Trigger (produced by the bump): run release mode where gh is not on PATH. In beta.18, CaptureAsync threw Win32Exception, and the catch at line 133 returned LocateRunStatus.GhUnavailable. In beta.19 (timewarp-amuru commit ddef35fd), a command built with WithNoValidation returns a CommandOutput with NotFound = true and ExitCode = -1, and does not throw. Impact: the code falls through to the ExitCode != 0 check at line 138 and returns GhFailed. The operator is told gh run list failed and to retry or run 'gh auth login', not that the gh CLI is required and must be installed. The release still aborts. The try/catch is now dead code for a missing program. Fix: delete the try/catch, assign runListCommandOutput directly, and return GhUnavailable when runListCommandOutput.NotFound is true, before the ExitCode check. Amuru made the same change to its own dev CLI in commit ea8c1f18. Recurrence: beta.19 adds MockSetup.ProgramNotFound(), which lets a test cover this branch; an analyzer that flags catching Win32Exception around a no-validation Amuru call would prevent repeats across repos.

## Reviewer notes

Reviewed the full diff against origin/master, the task spec, the goal restatement, the recorded Results and How to validate, and the dev CLI code that calls the bumped packages. The restatement matches the task, so there is no misread. The four pins match the versions the task names. The version change to 2.0.0-beta.42 is the audit-written bump the task allows, and v2.0.0-beta.41 exists as a tag on origin. The Download(long) call matches the beta.19 signature, which formats the ID with the invariant culture, so the gh argument is unchanged. The recorded results cover the build, self-install and audit, and state that the artifact download was not exercised. Comparing Amuru beta.18 with beta.19 showed a runtime behavior change the compiler cannot flag: a missing executable is now reported through CommandOutput.NotFound and no longer throws under WithNoValidation. That breaks the missing-gh handling in the release step (M1). The edit also removed the last use of System.Globalization in the dev CLI. I raised no finding on that global using, because the same file already lists other namespaces with no apparent use, such as System.Net.Http.
