# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: f0cf3c719c65c27560d6f3442de823d3401aa285..5554b696cb47a116fa8fda6f7d49cc57ed79c1f2
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: .github/workflows/workflow.yml:50

Violation, now fixed. In round 1, merging this branch with master left the ci job on `dotnet-version: '11.0.x'` with `dotnet-quality: preview`, which undid task 031 in the job that builds and packs the published package. The fix pass set `global-json-file: global.json`, with no dotnet-version or dotnet-quality, in the Setup .NET 11 step of both jobs, and merged origin/master 7efac0d. Checked with `git merge-tree --write-tree HEAD origin/master`, run to see whether the merge still changes the SDK inputs: there is no conflict and the merged workflow.yml is identical to the branch copy. The PR's own ci log can only be checked once the PR is open. Recurrence: a proposed `ganda repo audit` check that every setup-dotnet step uses global-json-file when the repository has a global.json.

## Reviewer notes

Reviewed the changes from f0cf3c7 to 5554b69: the SDK fix in workflow.yml, global.json and tools/dev-cli/Directory.Build.props as brought in from master, the merge commit 05a34ea, and the updated results in work.md.

M1 is fixed. Both jobs take the SDK from global.json, which matches master. The latest master CI run uses the same setup step and selected SDK 11.0.101.

The merge kept the split intact. The ci job has only contents: read and keeps the coverage and package uploads. The release job has contents: read, actions: read and id-token: write, checks the break-glass confirmation first, and has no upload steps. The key reaches the promotion step only through NUGET_API_KEY. Apart from the kanban kitchen, the branch differs from master only in workflow.yml and one comment in workflow-command.cs.

The restated goal still matches the task, with M1 and the merge conflict added, so there is no misread to record. The recorded build, audit and workflow checks cover the fix. No new findings.
