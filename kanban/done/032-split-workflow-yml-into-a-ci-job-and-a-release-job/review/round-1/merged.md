# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 1e42aa5c63e4abec99c0a7bf61c23568957b6dd7..f0cf3c719c65c27560d6f3442de823d3401aa285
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
- Location: .github/workflows/workflow.yml:50

Violation. Merging this branch silently undoes task 031 in the ci job. Trigger (produced): merge with current origin/master, which already contains PR #30 (task 031). Checked with `git merge-tree --write-tree --messages HEAD origin/master`, run to see whether the overlapping setup-dotnet edits conflict: workflow.yml auto-merges with no conflict. In the merged file the release job has `global-json-file: global.json`, but the ci job still has `dotnet-version: '11.0.x'` and `dotnet-quality: preview`. Impact: ci is the job that builds, tests and packs the published package, so the SDK is again chosen outside global.json and may be a preview, which is what RR-dev-cli-09 fixed. The merged global.json asks for 11.0.100 with allowPrerelease false, so if setup-dotnet installs only a prerelease SDK, CI fails; I did not run that case. Fix: bring current master into the branch and use `global-json-file: global.json`, with no dotnet-version or dotnet-quality, in the Setup .NET 11 step of both jobs. Then confirm that the PR's ci log shows a released 11.0 SDK. Recurrence: a proposed `ganda repo audit` check that every setup-dotnet step uses global-json-file when the repository has a global.json.

## Reviewer summary

Round 1 found one open bug, M1. The job split itself is correct and matches both the task and the restated goal, but merging this branch with current master undoes part of task 031.

Task 031 merged as PR #30 after this branch was cut. It pins the SDK through global.json. Git merges the two branches without a conflict, but only the release job picks up `global-json-file: global.json`. The ci job, which builds the published package, keeps `dotnet-version: '11.0.x'` with `dotnet-quality: preview`. The fix pass should bring in master and use `global-json-file: global.json` in both jobs.

I read the workflow diff, the release and workflow command code, and the recorded results. I did not run a build, tests or the audit. To check M1 I ran read-only git commands: `git merge-tree --write-tree --messages HEAD origin/master`, then `git show` on the resulting workflow.yml and global.json.

Still to do after the merge: run the `mode=probe` dispatch, because nobody could read the nuget.org trusted-publishing policy. I added the review disposition to work.md and left it unstaged.

## Reviewer detail

fix pass needed for open findings M1
