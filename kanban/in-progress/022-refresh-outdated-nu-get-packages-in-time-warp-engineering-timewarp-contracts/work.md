# Work — 022

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-contracts (filter TimeWarp*).
- TimeWarp.Terminal 2.0.0-beta.8 -> 2.0.0-beta.9 (dev-only: tools/dev-cli/Directory.Build.props).
- TimeWarp.SourceGenerators 1.0.0-beta.22 -> 1.0.0-beta.23 (dev-only: PrivateAssets=all on Directory.Build.props).
- TimeWarp.Build.Tasks 2.0.1-beta.3 -> 2.0.1-beta.4 (dev-only: PrivateAssets=all on Directory.Build.props).
- TimeWarp.Mediator 15.0.0-beta.12 -> 15.0.0-beta.13 (library: source/timewarp-contracts/timewarp-contracts.csproj has no PrivateAssets=all).
- Bump the dev-only pins in this same task, so one release carries them.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`; apply shipped code fixes with `ganda repo fix <ID>` and commit; hand-fix only ids with no code fix and the sites left; hand-fix ids whose fix deletes text (TWA0053).
- Edit Directory.Packages.props in this repo only.
- Version: set <Version> in source/Directory.Build.props from 2.0.0-beta.39 to 2.0.0-beta.40 (-beta.N, never +beta.N).

## Results

This change bumps the four outdated TimeWarp packages in `Directory.Packages.props`: TimeWarp.Terminal 2.0.0-beta.8 → 2.0.0-beta.9, TimeWarp.SourceGenerators 1.0.0-beta.22 → 1.0.0-beta.23, TimeWarp.Build.Tasks 2.0.1-beta.3 → 2.0.1-beta.4, and TimeWarp.Mediator 15.0.0-beta.12 → 15.0.0-beta.13. It also sets `<Version>` in `source/Directory.Build.props` from 2.0.0-beta.39 to 2.0.0-beta.40, so the wave can release one package that carries all four. The bump adds no new diagnostic ids. The only warnings in the build are 15 TW0007 warnings in `tests/timewarp-contracts-tests`, and task 016 already recorded those as existing before its change. `ganda repo fix TW0007 --dry-run` reports no code fix for them and changes 0 files. They are not new, so this task leaves them alone. Both readmes (`readme.md` and the packed `source/timewarp-contracts/readme.md`) now name TimeWarp.Mediator 15.0.0-beta.13, the version this release depends on.

### How to validate

Smoke:
- `./bin/dev build`
- `ganda nuget outdated`
- `grep -o 'TimeWarp\.[A-Za-z.]*" Version="[^"]*"' Directory.Packages.props`

Expect:
- The build succeeds with 0 errors and only the 15 TW0007 warnings that were already there.
- `ganda nuget outdated` prints "All packages are up to date!".
- The pins read Terminal 2.0.0-beta.9, SourceGenerators 1.0.0-beta.23, Build.Tasks 2.0.1-beta.4, and Mediator 15.0.0-beta.13.
- `source/Directory.Build.props` has `<Version>2.0.0-beta.40</Version>`.
- `grep -n 'TimeWarp.Mediator' readme.md source/timewarp-contracts/readme.md` shows 15.0.0-beta.13 in both dependency sentences.

Gates (one tree, recorded once):
- `./bin/dev build`: succeeded with 0 errors and 15 warnings, all TW0007 and all existing before this change (log `/tmp/task022-build.log`).
- Diagnostics: `ganda repo fix TW0007 --dry-run` found no code fix in the analyzer packages and would change 0 files. There are no new ids, so nothing was fixed.
- Test files: none were added or edited, and no production code changed. The files in `tests/timewarp-contracts-tests/*.cs` cannot run on their own (they have no `#if !JARIBU_MULTI` guard), and `./bin/dev test` has no `files` parameter. CI runs the suite on the pull request.
- Dev CLI: `dotnet run --file tools/dev-cli/dev.cs -- self-install` succeeded, so the dev CLI compiles against TimeWarp.Terminal 2.0.0-beta.9.
- `ganda repo audit --fix`: 45 passed, 0 failed, 0 warnings. It changed no files.
- `ganda nuget outdated`: all packages up to date.

Fix pass 1 (review round 1 M1, readmes only):
- `./bin/dev build`: succeeded with 0 errors and the same 15 TW0007 warnings (log `/tmp/task022-fix2-build.log`).
- Test files: none added or edited; the change is markdown only.
- `ganda repo audit --fix`: 45 passed, 0 failed, 0 warnings. It changed no files.

### Review disposition

Round 1 (effort 1, roster general) is not closed. One suggestion is open (M1): `readme.md` and `source/timewarp-contracts/readme.md` still name TimeWarp.Mediator 15.0.0-beta.11 while `Directory.Packages.props` pins 15.0.0-beta.13. Counts: suggestion 1 open, bug 0, nit 0. No wontfix. Fix pass 1 fixed M1: both readmes now say 15.0.0-beta.13 (the csproj comment about 15.0.0-beta.9 dropping net10.0 stays, as history). The host writes `review/round-1/`. The goal restatement matches the original task, so there is no misread.

## Review

- Round 1: Blocked — open M1

## Notes

- The test project still gets TimeWarp.Terminal 2.0.0-beta.8 indirectly, through TimeWarp.Jaribu 1.0.0-beta.23 and TimeWarp.Amuru 3.0.0-beta.15. Those packages set that version themselves, and the pin in this repo applies only to direct references (the dev CLI). That indirect version changes when Jaribu or Amuru ship a new release.

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 9d830547-2321-4292-80c2-f7a759d8f842, max-turns 500, Done — 2026-12-21T18:37:33Z
- Review oracle round 1: reviewer-grok (grok, effort 1, roster general), 2026-12-22. Head 7706919339ec80010880d4a41a01104fc458e034. One open suggestion (M1). Disposition waits on the fix pass.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a299e5-69ab-7193-bec9-6e81baf3f773, max-turns 80, artifacts verdict.json — 2026-12-21T18:44:33Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session a08469f1-0239-41ad-bf1f-d21a295eaaee, max-turns 500, Done — 2026-12-21T18:45:28Z
