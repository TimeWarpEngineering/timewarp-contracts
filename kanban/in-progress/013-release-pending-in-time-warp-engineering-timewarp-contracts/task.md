# Release pending in TimeWarpEngineering/timewarp-contracts

## Description

Release pending in TimeWarpEngineering/timewarp-contracts.
State: needs-release
shipping commits on the default branch since v2.0.0-beta.34
The version is not already ahead of the feed. Plan one bump for this change. Do not bump twice.

Version: set <Version> in source/Directory.Build.props from 2.0.0-beta.34 to 2.0.0-beta.35 in this pull request. The prerelease suffix is -beta.N, never +beta.N. The wave releases it after merge.

## Goal (implementer restatement)

The default branch has shipping commits after the v2.0.0-beta.34 release, and the package version in source is still that same number. This pull request raises `<Version>` in `source/Directory.Build.props` once, from `2.0.0-beta.34` to `2.0.0-beta.35`, so the wave can publish that prerelease after merge.

Acceptance criteria:

- [x] `source/Directory.Build.props` `<Version>` is `2.0.0-beta.35`, with a hyphen prerelease suffix (`-beta.35`).
- [x] The version moves once. No second bump in this pull request.
- [x] `./bin/dev build` and `ganda repo audit` pass.

## Results

- `source/Directory.Build.props`: `<Version>` 2.0.0-beta.34 → 2.0.0-beta.35 (hyphen, one bump). `<Version>` was not bumped again.
- `./bin/dev check-version`: source `2.0.0-beta.35`, NuGet latest `2.0.0-beta.34`, one prerelease increment ahead, safe to release. Package checked: TimeWarp.Contracts.
- Boy-scout: `vscode-window-icon` was a non-blocking advisory (missing gitignored `.vscode/settings.json`). `ganda repo audit --fix` wrote that local file. Nothing tracked to commit.
- Boy-scout: the commit hook's `ganda repo attest` failed `package-pin-currency` (5 dev-only pins behind nuget.org). `ganda repo audit --fix` bumped `Directory.Packages.props`: TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.17 → 4.0.0-beta.18, TimeWarp.Amuru and TimeWarp.Amuru.Tools 3.0.0-beta.10 → 3.0.0-beta.11, TimeWarp.Build.Tasks 2.0.1-beta.1 → 2.0.1-beta.2. It also dropped the UTF-8 BOM on that file. No other pins moved.
- `dotnet run --file tools/dev-cli/dev.cs -- --help` compiled the dev CLI against those pins and printed the command list.

### Gates

- `./bin/dev build` — passed after the pin bump (0 warnings, 0 errors). The build before the pin bump also passed (0 warnings, 0 errors).
- No test file covers `<Version>` or the dev-only pins. Tests do not mention the package version, and this change added or edited no test file.
- `ganda repo audit` — first run exit 0 with 1 advisory (`vscode-window-icon`). After the attest failure, `ganda repo audit --fix` bumped the five pins and passed: 43 passed, 0 failed, 0 warnings.

### How to validate

Smoke:

```bash
grep '<Version>' source/Directory.Build.props
./bin/dev check-version
```

Expect: `<Version>2.0.0-beta.35</Version>`. `check-version` reports source `2.0.0-beta.35`, NuGet latest `2.0.0-beta.34`, and "Version in source is new — safe to release."

### Review disposition

- Rounds: 1. Effort 1, roster: general.
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix).
- Disposition: **clean**. No wontfix entries and no escalations.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

## Session

- Minted by ganda task wave run 20261128T201439Z-9785fe
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-11-28T20:50:16Z
- Review oracle: reviewer (claude, model claude-opus-5-5), session not reported, max-turns 80 (effort 1), round 1 general, disposition clean — 2026-11-29
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 0a4edecb-b491-4142-b70e-9cfc58c11c1a, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-11-28T20:51:23Z

## Review

- Round 1: Done
