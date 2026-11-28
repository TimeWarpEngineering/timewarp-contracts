# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-contracts

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-contracts.
Filter: TimeWarp.*
Outdated:
  TimeWarp.Terminal 2.0.0-beta.2 -> 2.0.0-beta.3 (dev-only: tools/dev-cli/Directory.Build.props)
Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
Edit Directory.Packages.props in this repo only.

## Goal (implementer restatement)

The only outdated TimeWarp pin in this repo is TimeWarp.Terminal, held at 2.0.0-beta.2 while 2.0.0-beta.3 is current. The dev CLI is the only consumer (`tools/dev-cli/Directory.Build.props` references the package with no version); the pin itself lives in this repo's `Directory.Packages.props`.

Acceptance:
- Set `TimeWarp.Terminal` to `2.0.0-beta.3` in `Directory.Packages.props` and leave every other pin alone.
- Do not change `<Version>` in `source/Directory.Build.props` (still `2.0.0-beta.35`). This wave merges the task and does not release the contracts package.
- Do not edit package files in any other repository.
- The dev CLI still compiles against the new pin, and the product build still succeeds.

## Session

- Minted by ganda task wave run 20261128T223459Z-6b848e
- Boy-scout: `vscode-window-icon` was a non-blocking advisory (missing gitignored `.vscode/settings.json`). `ganda repo audit --fix` wrote that local file. Nothing tracked to commit.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-11-28T23:37:40Z
- Review oracle: claude-opus-5-5 (Claude Code, headless), session id not exposed, effort 1, roster general, turn cap 80 — disposition clean, 2026-11-29
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 84a4682f-a022-4fc6-8b32-28b2355df9fa, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-11-28T23:38:44Z

## Results

- `Directory.Packages.props`: TimeWarp.Terminal `2.0.0-beta.2` → `2.0.0-beta.3`. No other pin moved.
- `source/Directory.Build.props` `<Version>` stays `2.0.0-beta.35`. This wave merges and does not release TimeWarp.Contracts.
- The dev CLI is the only consumer (`tools/dev-cli/Directory.Build.props` has an unversioned `PackageReference`). `dotnet run --file tools/dev-cli/dev.cs -- --help` restored TimeWarp.Terminal 2.0.0-beta.3, compiled, and printed the command list.
- Product test files were not added or edited. They do not reference TimeWarp.Terminal, and none is a standalone runfile (no `#if !JARIBU_MULTI` guard). CI runs them.

### Gates

- `./bin/dev build` — passed (0 warnings, 0 errors).
- No test file was added or edited, and no product type changed, so no test file was run.
- `ganda repo audit` — exit 0, 42 passed, 0 failed, 1 advisory warning (`vscode-window-icon`). After `ganda repo audit --fix`: 43 passed, 0 failed, 0 warnings.

### Review

- Rounds: 1. Effort 1, roster: general.
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix).
- Disposition: **clean**. No findings and no wontfix.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

### How to validate

Smoke:

```bash
grep 'TimeWarp.Terminal' Directory.Packages.props
grep '<Version>' source/Directory.Build.props
dotnet run --file tools/dev-cli/dev.cs -- --help
```

Expect: the Terminal pin is `2.0.0-beta.3`, `<Version>` is still `2.0.0-beta.35`, and the dev CLI help lists `build`, `pack`, `test`, `workflow`, and `self-install`.

## Review

- Round 1: Done
