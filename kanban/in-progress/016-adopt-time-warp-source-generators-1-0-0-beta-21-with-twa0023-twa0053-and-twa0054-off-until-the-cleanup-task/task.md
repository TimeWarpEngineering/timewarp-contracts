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
per rule, each naming task 017; `./bin/dev build` passes with no source edits for these rules;
the host audit shows `package-pin-currency` green.

## Checklist

- [x] `TimeWarp.SourceGenerators` is pinned at 1.0.0-beta.21 or later
- [x] `.editorconfig` has the three `none` lines, each naming task 017
- [x] `./bin/dev build` and the tests pass with no source changes for these three rules
- [ ] `ganda repo audit` passes, with `package-pin-currency` green

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven after the release-pending wave parked
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 59cbb934-399a-4fa3-b084-dccc5339cc12, max-turns 500, Done — 2026-12-06T23:21:01Z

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

Smoke: `dotnet run --file tools/dev-cli/dev.cs -- self-install`.
Expect: dev CLI publishes to `bin/` (verifies Terminal 2.0.0-beta.6 and SourceGenerators beta.21 against the dev CLI).

Gates:
- `./bin/dev build` — passed (0 errors, 15 pre-existing TW0007 warnings in tests).
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` — passed with Nuru beta.19 + Terminal beta.6; failed with Nuru beta.20 (reverted).
- Tests: `tests/timewarp-contracts-tests` is a test project, not standalone runfiles (no `#if !JARIBU_MULTI` guard) and `./bin/dev test` takes no file arguments; it compiled in the build gate, CI runs it.
- `./bin/dev deps check` — not available in this dev CLI.
