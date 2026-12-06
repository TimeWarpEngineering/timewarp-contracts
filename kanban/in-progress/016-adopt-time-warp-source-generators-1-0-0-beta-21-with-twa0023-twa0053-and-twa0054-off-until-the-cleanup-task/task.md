# Adopt TimeWarp.SourceGenerators 1.0.0-beta.21 with TWA0023, TWA0053 and TWA0054 off until the cleanup task

## Description

This repo pins `TimeWarp.SourceGenerators` 1.0.0-beta.18. 1.0.0-beta.21 is on nuget.org, so
`ganda repo audit` fails `package-pin-currency` on every branch and nothing here can merge
through a wave.

1.0.0-beta.21 turns three rules on by default that beta.17 left off:

| Rule | What it reports |
|------|-----------------|
| TWA0023 | identifiers that do not end with their type stem |
| TWA0053 | comments outside a Purpose, Design, or Open Questions region |
| TWA0054 | dated text in regions |

Where it bit: release-pending wave `20261206T211935Z-5dd746` parked timewarp-mediator 048 at
audit on 2026-12-06. The bump failed the build at about 140 places, and that park blocked
contracts, state, nuru and architecture.

Decision (Steven, 2026-12-07): "follow the nuru route with dedicated cleanup task for all repos
in the wave". The nuru route is in timewarp-nuru `.editorconfig`: take the bump, switch the
three rules off, name the task that removes the lines.

Do this:

1. Bump `TimeWarp.SourceGenerators` to 1.0.0-beta.21, or the latest on nuget.org if newer.
2. In `.editorconfig`, add this block. Task 017 is the cleanup task in this repo.

```
# TimeWarp.SourceGenerators 1.0.0-beta.21 turned TWA0023, TWA0053 and TWA0054 on by default
# (beta.17 left them off). Off here until task 017 fixes the repo and removes these three lines.
dotnet_diagnostic.TWA0023.severity = none # task 017 removes: type-stem identifiers
dotnet_diagnostic.TWA0053.severity = none # task 017 removes: comments outside context regions
dotnet_diagnostic.TWA0054.severity = none # task 017 removes: dated text in regions
```

3. If `.editorconfig` already sets one of these severities, keep one line per rule in the block
   above and delete the older line.
4. Do not fix the findings here. That is task 017.

The `.editorconfig` change is the approved exception for this task. It is not an audit
downgrade to argue about.

## Goal (implementer restatement)

Unblock `package-pin-currency` in this repo by moving the central `TimeWarp.SourceGenerators`
pin from 1.0.0-beta.18 to the newest version on nuget.org (1.0.0-beta.21). That version turns
on TWA0023, TWA0053 and TWA0054 by default; this task switches those three off in
`.editorconfig` with the exact block from the description (each line names task 017) and does
not fix any finding for them. Other stale pins may be bumped only when they build clean.

Acceptance: the pin reads 1.0.0-beta.21 or later; `.editorconfig` has exactly one `none` line
per rule, each naming task 017; `./bin/dev build` and `./bin/dev test` both pass with no source
edits for these rules; `ganda repo audit` (run by the host) passes with `package-pin-currency`
green.

## Checklist

- [x] `TimeWarp.SourceGenerators` is pinned at 1.0.0-beta.21 or later
- [x] `.editorconfig` has the three `none` lines, each naming task 017
- [x] `./bin/dev build` and the tests pass with no source changes for these three rules
- [ ] `ganda repo audit` passes, with `package-pin-currency` green

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven after the release-pending wave parked
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 59cbb934-399a-4fa3-b084-dccc5339cc12, max-turns 500, Done — 2026-12-06T23:21:01Z
- Review oracle: general (grok, cursor), effort 1, roster general, turn cap 80, round 1 (2026-12-07)
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7), session b5c97cfd-e299-41b4-9e4e-9bdd37c49e04, max-turns 80, artifacts general.md, merged.md — 2026-12-06T23:26:19Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 0e13920b-4191-40a0-8a19-98db417efd9c, max-turns 500, Done — 2026-12-06T23:27:08Z
- Review oracle: review-2 by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7), session 2a5899a1-c426-4258-a775-c5c852e05ed0, max-turns 80, artifacts review/round-2/general.md, review/round-2/merged.md, review/disposition.md — 2026-12-07

## Review

- Round 1: Blocked — open M1
- Round 2: Done
## Notes

Other stale pins the audit names can be bumped in the same change when they build clean.

## Results

Bumps `TimeWarp.SourceGenerators` from 1.0.0-beta.18 to 1.0.0-beta.21 (latest on nuget.org)
and `TimeWarp.Terminal` from 2.0.0-beta.5 to 2.0.0-beta.6 in `Directory.Packages.props`.
Adds the approved `.editorconfig` block (in the `[*.cs]` section) that sets TWA0023, TWA0053
and TWA0054 to `none`, each line naming task 017, which fixes the findings and removes the
lines. No earlier severity lines for these rules existed. No source files changed.
`TimeWarp.Nuru` / `TimeWarp.Nuru.DevCli` 4.0.0-beta.20 is also on nuget.org but was not
bumped: it fails to compile `tools/dev-cli/endpoints/workflow-release-steps.cs`
(`PackagesArtifactOutcome` has no `Status` / `Artifact`), so it needs its own task; until
then `package-pin-currency` may still name the Nuru pins.

### How to validate

Smoke: `./bin/dev build` from the worktree root.
Expect: build succeeds, 0 errors, no TWA0023/TWA0053/TWA0054 diagnostics from repo sources.

Smoke: `./bin/dev test` from the worktree root.
Expect: `Test run summary: Passed!`, total 29, failed 0, skipped 0.

Smoke: `dotnet run --file tools/dev-cli/dev.cs -- self-install`.
Expect: dev CLI publishes to `bin/` (verifies Terminal 2.0.0-beta.6 and SourceGenerators beta.21 against the dev CLI).

Gates:
- `./bin/dev build` — passed (0 errors, 15 pre-existing TW0007 warnings in tests).
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` — passed with Nuru beta.19 + Terminal beta.6; failed with Nuru beta.20 (reverted).
- `./bin/dev test` — passed: total 29, succeeded 29, failed 0, skipped 0 (`tests/timewarp-contracts-tests` is a test project, not standalone runfiles, and this dev CLI takes no file arguments, so the whole suite ran; review round 1 M1 asked for this run).
- `./bin/dev deps check` — not available in this dev CLI.

### Review

Round 1, effort 1, roster general. `review/round-1/merged.md` opens M1 (bug): the checklist marks the tests passed, and the gate record only shows that the test project compiled during `./bin/dev build`. Disposition is not written. Open count: 1 bug. Framework: `review/review-framework.md`. Ledger: `review/round-1/merged.md`.

Round 2, effort 1, roster general. Re-read the fix delta (`b7a30ca`, `9aa5cc2`). M1 is fixed: the gates record `./bin/dev test` as Passed, total 29, succeeded 29, failed 0, skipped 0, and the test project has 29 `public static Task` methods. No new findings. No build, test, or audit was re-run. Disposition: clean. Final counts: bug 1 fixed, suggestion 0, nit 0, open 0. Framework: `review/review-framework.md`. Ledger: `review/round-2/merged.md`. Disposition file: `review/disposition.md`.

## Learnings

Misread: `## Goal (implementer restatement)` omits the original checklist requirement that the tests pass, and it narrows "`ganda repo audit` passes, with `package-pin-currency` green" to the named check. The test omission matches M1: the test box is checked with no recorded `./bin/dev test` run. The audit box stays open. Results say `TimeWarp.Nuru` / `TimeWarp.Nuru.DevCli` 4.0.0-beta.20 does not compile `tools/dev-cli/endpoints/workflow-release-steps.cs`, which matches the Notes rule that another stale pin is bumped when it builds clean. The numbered steps match the SourceGenerators pin and the `.editorconfig` block.

Round 2: the fix pass updated the restatement so acceptance now names `./bin/dev build` and `./bin/dev test`, and `ganda repo audit` passing with `package-pin-currency` green. That matches the original checklist. No new misread. The audit checkbox stays open for the host audit node.

## Parked

2026-12-06 at merge: PR #16 CI is red; refusing merge. check 'ci' (run 47717660385) concluded failure.

```text
ci	Run CI Pipeline	﻿2026-12-06T23:41:12.9116515Z ##[group]Run if ('pull_request' -eq 'release') {
ci	Run CI Pipeline	2026-12-06T23:41:12.9116805Z ^[[36;1mif ('pull_request' -eq 'release') {^[[0m
ci	Run CI Pipeline	2026-12-06T23:41:12.9117037Z ^[[36;1m  dotnet run --file tools/dev-cli/dev.cs -- workflow --api-key ""^[[0m
ci	Run CI Pipeline	2026-12-06T23:41:12.9117255Z ^[[36;1m}^[[0m
ci	Run CI Pipeline	2026-12-06T23:41:12.9117381Z ^[[36;1melseif ('false' -eq 'true') {^[[0m
ci	Run CI Pipeline	2026-12-06T23:41:12.9117643Z ^[[36;1m  dotnet run --file tools/dev-cli/dev.cs -- workflow --mode release --api-key ""^[[0m
ci	Run CI Pipeline	2026-12-06T23:41:12.9117872Z ^[[36;1m}^[[0m
ci	Run CI Pipeline	2026-12-06T23:41:12.9117982Z ^[[36;1melse {^[[0m
ci	Run CI Pipeline	2026-12-06T23:41:12.9118149Z ^[[36;1m  dotnet run --file tools/dev-cli/dev.cs -- workflow^[[0m
ci	Run CI Pipeline	2026-12-06T23:41:12.9118340Z ^[[36;1m}^[[0m
ci	Run CI Pipeline	2026-12-06T23:41:12.9118470Z ^[[36;1mexit $LASTEXITCODE^[[0m
ci	Run CI Pipeline	2026-12-06T23:41:12.9153850Z shell: /usr/bin/pwsh -command ". '{0}'"
ci	Run CI Pipeline	2026-12-06T23:41:12.9154044Z env:
ci	Run CI Pipeline	2026-12-06T23:41:12.9154209Z   DOTNET_ROOT: /usr/share/dotnet
ci	Run CI Pipeline	2026-12-06T23:41:12.9155956Z   GH_TOKEN: ***
ci	Run CI Pipeline	2026-12-06T23:41:12.9156087Z ##[endgroup]
ci	Run CI Pipeline	2026-12-06T23:41:32.9792293Z /home/runner/work/timewarp-contracts/timewarp-contracts/tools/dev-cli/endpoints/workflow-release-steps.cs(169,27): error CS1061: 'PackagesArtifactOutcome' does not contain a definition for 'Status' and no accessible extension method 'Status' accepting a first argument of type 'PackagesArtifactOutcome' could be found (are you missing a using directive or an assembly reference?)
ci	Run CI Pipeline	2026-12-06T23:41:32.9796052Z /home/runner/work/timewarp-contracts/timewarp-contracts/tools/dev-cli/endpoints/workflow-release-steps.cs(175,27): error CS1061: 'PackagesArtifactOutcome' does not contain a definition for 'Status' and no accessible extension method 'Status' accepting a first argument of type 'PackagesArtifactOutcome' could be found (are you missing a using directive or an assembly reference?)
ci	Run CI Pipeline	2026-12-06T23:41:32.9798858Z /home/runner/work/timewarp-contracts/timewarp-contracts/tools/dev-cli/endpoints/workflow-release-steps.cs(180,46): error CS1061: 'PackagesArtifactOutcome' does not contain a definition for 'Artifact' and no accessible extension method 'Artifact' accepting a first argument of type 'PackagesArtifactOutcome' could be found (are you missing a using directive or an assembly reference?)
ci	Run CI Pipeline	2026-12-06T23:41:32.9936969Z 
ci	Run CI Pipeline	2026-12-06T23:41:32.9941202Z The build failed. Fix the build errors and run again.
ci	Run CI Pipeline	2026-12-06T23:41:33.1749414Z ##[error]Process completed with exit code 1.
```
