# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 30c324d9fe5f837ce76c01fc80e9e1d5f164bdb0..145b4425518f1f63d4481688d8ed8a4eee819fa7
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: tools/dev-cli/dev.cs:15

Opportunity. The validation record does not cover the dev CLI. Trigger (produced): `./bin/dev build` builds timewarp-contracts.slnx, which holds only the source and test projects, while Nuru, Nuru.DevCli, Amuru, Amuru.Tools and Terminal are referenced only by tools/dev-cli. Impact: the Results statement that no new diagnostic IDs appeared was not shown for five of the six bumps. Targeted command, run to check for unreported diagnostics from the bump: `dotnet build tools/dev-cli/dev.cs --no-incremental`. It compiled with 2 TWA0023 warnings, on `options` (line 15) and `services` (line 16). Fix: record the dev CLI compile or self-install under How to validate, as task 019 did, and rename the two lambda parameters in separate cleanup work. Recurrence: have `dev build` also compile dev.cs. Wontfix rationale: the dev CLI compiles on the new pins. TWA0023 ships in TimeWarp.SourceGenerators 1.0.0-beta.23, which this task did not bump, and dev.cs is unchanged, so the warnings are attributed to earlier work (the old pins were not built to compare). The result is now recorded in work.md, and CI runs dev.cs.

## Reviewer summary

Round 1 review of task 023 found no blocking problems. There is one nit, M1, which I marked wontfix, so the disposition is accepted-exceptions.

What the change does: all six pins in Directory.Packages.props match the versions task.md asks for, and no other pin changed. The restated goal matches the task, so there is no misread to record.

Version change: source/Directory.Build.props moves <Version> from 2.0.0-beta.40 to 2.0.0-beta.41, although the task said not to change it. This is not a finding. The released-version audit check forces it because v2.0.0-beta.40 is already tagged, audit fixes are policy, task 019 did the same, and work.md records it under Spec corrections. Merging publishes nothing: the workflow publishes only on a release event or a confirmed manual dispatch.

The nit: the recorded ./bin/dev build covers only the solution, which does not include tools/dev-cli/dev.cs. That file is the only consumer of five of the six bumped packages. I ran one targeted command, `dotnet build tools/dev-cli/dev.cs --no-incremental`. It compiled with 2 TWA0023 warnings that Results does not mention. They come from TimeWarp.SourceGenerators 1.0.0-beta.23, which this task did not bump, and dev.cs is unchanged. I therefore attribute them to earlier work, though I did not build the old pins to compare.

I did not run the full build, tests or audit. No test run is recorded for the Jaribu.TestingPlatform bump, so PR CI is the first check of it. A trial merge with master is clean. Possible follow-up: rename the two lambda parameters in dev.cs to clear TWA0023. I added the review disposition to work.md and left it unstaged.
