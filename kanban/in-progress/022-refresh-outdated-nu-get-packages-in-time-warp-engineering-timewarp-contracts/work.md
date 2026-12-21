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

This change bumps the four outdated TimeWarp packages in `Directory.Packages.props`: TimeWarp.Terminal 2.0.0-beta.8 → 2.0.0-beta.9, TimeWarp.SourceGenerators 1.0.0-beta.22 → 1.0.0-beta.23, TimeWarp.Build.Tasks 2.0.1-beta.3 → 2.0.1-beta.4, and TimeWarp.Mediator 15.0.0-beta.12 → 15.0.0-beta.13. It also sets `<Version>` in `source/Directory.Build.props` from 2.0.0-beta.39 to 2.0.0-beta.40, so the wave can release one package that carries all four. The bump adds no new diagnostic ids. The only warnings in the build are 15 TW0007 warnings in `tests/timewarp-contracts-tests`, and task 016 already recorded those as existing before its change. `ganda repo fix TW0007 --dry-run` reports no code fix for them and changes 0 files. They are not new, so this task leaves them alone.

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

Gates (one tree, recorded once):
- `./bin/dev build`: succeeded with 0 errors and 15 warnings, all TW0007 and all existing before this change (log `/tmp/task022-build.log`).
- Diagnostics: `ganda repo fix TW0007 --dry-run` found no code fix in the analyzer packages and would change 0 files. There are no new ids, so nothing was fixed.
- Test files: none were added or edited, and no production code changed. The files in `tests/timewarp-contracts-tests/*.cs` cannot run on their own (they have no `#if !JARIBU_MULTI` guard), and `./bin/dev test` has no `files` parameter. CI runs the suite on the pull request.
- Dev CLI: `dotnet run --file tools/dev-cli/dev.cs -- self-install` succeeded, so the dev CLI compiles against TimeWarp.Terminal 2.0.0-beta.9.
- `ganda repo audit --fix`: 45 passed, 0 failed, 0 warnings. It changed no files.
- `ganda nuget outdated`: all packages up to date.

## Notes

- The test project still gets TimeWarp.Terminal 2.0.0-beta.8 indirectly, through TimeWarp.Jaribu 1.0.0-beta.23 and TimeWarp.Amuru 3.0.0-beta.15. Those packages set that version themselves, and the pin in this repo applies only to direct references (the dev CLI). That indirect version changes when Jaribu or Amuru ship a new release.

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 9d830547-2321-4292-80c2-f7a759d8f842, max-turns 500, Done — 2026-12-21T18:37:33Z
