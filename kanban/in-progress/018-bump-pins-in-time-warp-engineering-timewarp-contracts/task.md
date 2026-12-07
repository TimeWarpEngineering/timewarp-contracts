# Bump pins in TimeWarpEngineering/timewarp-contracts

## Description

Bump pins in TimeWarpEngineering/timewarp-contracts.
An upstream repo released these packages in this wave, and the central pin is behind that version:
- TimeWarp.Mediator 15.0.0-beta.10 -> 15.0.0-beta.11 (library: source/timewarp-contracts/timewarp-contracts.csproj has no PrivateAssets=all)
Move each pin to the released version.

Version: set <Version> in source/Directory.Build.props from 2.0.0-beta.36 to 2.0.0-beta.37 in this pull request. The prerelease suffix is -beta.N, never +beta.N. The wave releases it after merge.

## Goal (implementer restatement)

Move the central `TimeWarp.Mediator` pin in `Directory.Packages.props` from 15.0.0-beta.10 to
the newly released 15.0.0-beta.11, and bump the package version in
`source/Directory.Build.props` from 2.0.0-beta.36 to 2.0.0-beta.37 (hyphen prerelease form).

Acceptance criteria:
- `Directory.Packages.props` pins `TimeWarp.Mediator` at 15.0.0-beta.11.
- `source/Directory.Build.props` has `<Version>2.0.0-beta.37</Version>`.
- Docs that name the Mediator version match the new pin.
- `./bin/dev build` passes, the tests covering the library pass, and `./bin/dev deps check` passes.

## Session

- Minted by ganda task wave run 20261206T211935Z-5dd746
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 28e598a1-99d8-4137-838f-9273f405d82a, max-turns 500, Done — 2026-12-07T05:15:53Z
- Review oracle: grok, effort 1, roster general, round 1, 2026-12-07. No separate vendor session id on this launch.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7), session 810ee2d1-cce0-4239-a433-57da7a8135df, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-07T05:19:25Z

## Results

Moves the central `TimeWarp.Mediator` pin in `Directory.Packages.props` from 15.0.0-beta.10 to
15.0.0-beta.11, the version released upstream in wave 20261206T211935Z-5dd746, and bumps the
TimeWarp.Contracts package version in `source/Directory.Build.props` from 2.0.0-beta.36 to
2.0.0-beta.37 so the wave can release it after merge. The two readmes that name the Mediator
dependency version (`readme.md`, `source/timewarp-contracts/readme.md`) now say 15.0.0-beta.11.
No source code changed; the library built and its tests passed against the new Mediator.

### How to validate

Smoke: `./bin/dev build`, then run the test project (CI runs `./bin/dev test`).
Expect: build succeeds with 0 errors; `project.assets.json` for `timewarp-contracts` resolves
`TimeWarp.Mediator/15.0.0-beta.11`; all 29 tests in `timewarp-contracts-tests` pass; the packed
version is 2.0.0-beta.37.

Gate record:
- `./bin/dev build` — passed (0 errors, 15 existing TW0007 warnings in tests).
- `tests/timewarp-contracts-tests` — not standalone runfiles (no `#if !JARIBU_MULTI` guard; a
  csproj test project), and this dev CLI's `test` takes no file arguments. Ran the already-built
  test app `tests/timewarp-contracts-tests/bin/Release/net11.0/timewarp-contracts-tests` — passed,
  29/29. CI runs the full `./bin/dev test`.
- `./bin/dev deps check` — not available in this repo's dev CLI; skipped.

Review disposition: clean. Round 1, effort 1, roster general. Counts: bug 0 open / 0 fixed / 0 wontfix, suggestion 0, nit 0. Final open count 0. No wontfix and no escalation. Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

## Learnings

- Misread: `## Goal (implementer restatement)` adds an acceptance line the original task does not contain. It says `./bin/dev deps check` must pass. The original task only moves the `TimeWarp.Mediator` pin to 15.0.0-beta.11 and sets `<Version>` to `2.0.0-beta.37`. This repo's dev CLI has no `deps` command. The gate record says that command was skipped. The product diff still matches the original task. Review did not file a finding.

## Review

- Round 1: Done
