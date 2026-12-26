# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 1e42aa5c63e4abec99c0a7bf61c23568957b6dd7..f0cf3c719c65c27560d6f3442de823d3401aa285
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: .github/workflows/workflow.yml:50

Violation. Merging this branch silently undoes task 031 in the ci job. Trigger (produced): merge with current origin/master, which already contains PR #30 (task 031). Checked with `git merge-tree --write-tree --messages HEAD origin/master`, run to see whether the overlapping setup-dotnet edits conflict: workflow.yml auto-merges with no conflict. In the merged file the release job has `global-json-file: global.json`, but the ci job still has `dotnet-version: '11.0.x'` and `dotnet-quality: preview`. Impact: ci is the job that builds, tests and packs the published package, so the SDK is again chosen outside global.json and may be a preview, which is what RR-dev-cli-09 fixed. The merged global.json asks for 11.0.100 with allowPrerelease false, so if setup-dotnet installs only a prerelease SDK, CI fails; I did not run that case. Fix: bring current master into the branch and use `global-json-file: global.json`, with no dotnet-version or dotnet-quality, in the Setup .NET 11 step of both jobs. Then confirm that the PR's ci log shows a released 11.0 SDK. Recurrence: a proposed `ganda repo audit` check that every setup-dotnet step uses global-json-file when the repository has a global.json.

## Reviewer notes

Reviewed the workflow split, the workflow-command.cs comment change, the release code the workflow calls, the recorded results, and the merge with current master.

The split is correct. The ci job runs for pull requests, pushes and dispatch with mode=merge, and has only contents: read. The release job runs for published releases and for dispatch with mode=release or mode=probe, and has contents: read, actions: read and id-token: write. The break-glass check is the first release step, so a missing confirmation stops the job before checkout or login. On a release event inputs.mode is empty, so the promotion step runs and MODE falls back to release. A probe skips promotion. PushPackagesAsync falls back to NUGET_API_KEY when no --api-key is given, so the key is no longer an argument to the dev CLI command. The tag assertion still reads GITHUB_EVENT_NAME, so passing --mode release does not bypass it. The coverage step is unchanged and now runs only in ci.

The restated goal matches the task, so there is no misread to record. The recorded validation covers the change. The nuget.org policy could not be read, and the implementer recorded that along with the post-merge probe.

One defect remains, M1: the clean auto-merge with master leaves the ci job on the old preview SDK inputs that task 031 removed.
