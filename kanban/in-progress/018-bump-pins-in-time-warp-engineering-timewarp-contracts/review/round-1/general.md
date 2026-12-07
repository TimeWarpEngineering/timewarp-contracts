# Round 1 — general
**Date:** 2026-12-07
**Scope reviewed:** branch `task/018-bump-pins-in-time-warp-engineering-timewarp` vs `master` (merge-base). Product diff plus the kitchen `## Results` / `### How to validate` record.

## Summary

The product diff moves one central pin and one package version. `Directory.Packages.props` sets `TimeWarp.Mediator` to 15.0.0-beta.11 and leaves every other pin unchanged. `source/Directory.Build.props` sets `<Version>2.0.0-beta.37</Version>` (hyphen form, one step above the 2.0.0-beta.36 on `master`). `source/timewarp-contracts/timewarp-contracts.csproj` references `TimeWarp.Mediator` with no version and no `PrivateAssets`, so the central pin is the library dependency the task names. The two readmes that state the current dependency version now say 15.0.0-beta.11. The csproj sentence that beta.9 dropped net10.0 is history and stays.

The recorded gates cover the change: `./bin/dev build` passed (0 errors, 15 existing TW0007 warnings in tests), and the already-built `timewarp-contracts-tests` host passed 29/29. That host is the only test project. `./bin/dev test` takes no file arguments, which matches the recorded reason for running the test app directly. `./bin/dev --capabilities` lists no `deps` endpoint, so the recorded skip of `./bin/dev deps check` matches this dev CLI. Existing `project.assets.json` for the library (mtime just before the bump commit) resolves `TimeWarp.Mediator/15.0.0-beta.11` and project version 2.0.0-beta.37. The two commits on `master` that are not on this branch only touch this task's `task.md`. Risk is low. No findings.

The implementer restatement adds an acceptance line the original task does not contain: `./bin/dev deps check` must pass. That command is not in this repo. The product edits still match the original task (pin and version only). The mismatch is a misread, recorded under `## Learnings`, and is not a finding.

## Issues

None.
