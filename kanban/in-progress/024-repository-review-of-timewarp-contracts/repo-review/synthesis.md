# Synthesis

- Boundaries: `core`, `dev-cli`, `repo`
- Author: claude-opus-5-6 / ce916f36-c9a0-4df0-baa3-f68fadc2bcc3
- Snapshot: `c7ae2f169`. Paths are relative to the source checkout.
- Independence: the same model wrote all three boundary reviews and this synthesis, in separate sessions.
  Agreement between them is not independent confirmation.
- Neighbours read, read-only: the local `master` checkouts of sibling repositories, and the compiled content
  of `TimeWarp.Nuru.DevCli` 4.0.0-beta.28 (`DevCli/` below). Neighbour paths start with the repository name.
- No build, test, or audit was run.

## Result

The three reviews raised 27 findings. One is merged, which leaves 26 open: 4 Violations (one constructed) and
22 Opportunities. No finding is dropped, and no new `RR-x` finding is raised.

Five fixes need a correction because of something in another boundary. They are listed under
**Corrections to proposed fixes**. The challenger should test the corrected fix, not only the boundary text.

Three results matter most:

1. **The release path has three small defects that can be fixed here now:** RR-dev-cli-03, RR-dev-cli-01, and
   RR-dev-cli-02.
2. **Eight of the 13 public types have no user** (RR-core-01). Deleting them removes 516 lines and settles part of
   four other findings.
3. **Much of the repository is copied from a shared source.** Ten findings also need a change in timewarp-ganda or
   timewarp-nuru, or the defect stays in other repositories.

## Merged

| Merged | Survivor | Why |
|--------|----------|-----|
| RR-repo-03 | RR-dev-cli-09 | One root cause: the SDK version is stated in both `global.json` and `workflow.yml`, and both allow a release candidate. RR-dev-cli-09 survives because `dev-cli` comes before `repo` in the boundary order. |

Evidence carried over from RR-repo-03: the pin at `global.json:3-5`, its `rollForward` and `allowPrerelease`
settings, and the count of sibling repositories already on a released SDK. RR-dev-cli-09 left open whether an
audit check covers the SDK pin. `ganda repo audit --list-checks` shows none, so that check is proposed.

Two pairs overlap but stay separate:

- **RR-core-08 and RR-repo-05** both touch `readme.md:9`. RR-core-08 is about version numbers copied by hand.
  RR-repo-05 is about the whole file being a second copy.
- **RR-core-07 and RR-dev-cli-12** are the warnings that RR-repo-01 lets through. Each has its own edit, and both must
  land before RR-repo-01.

## Root causes

Each finding is in one group.

| Group | Root cause | Findings |
|-------|------------|----------|
| A | The package describes what hosts do, but the hosts do something else | RR-core-01, RR-core-03, RR-core-04 |
| B | The release pipeline is a hand-kept copy, so fixes made elsewhere do not arrive | RR-dev-cli-05, RR-dev-cli-01, RR-dev-cli-04, RR-dev-cli-06 |
| C | The build does not enforce the written code policy | RR-repo-01, RR-repo-02, RR-core-07, RR-dev-cli-12 |
| D | One workflow job and one hand-kept path list serve every kind of run | RR-dev-cli-03, RR-dev-cli-10, RR-dev-cli-11 |
| E | One fact has two owners | RR-dev-cli-09 (with RR-repo-03), RR-repo-05, RR-core-08 |
| F | ganda's scaffold or audit fixer writes the defect | RR-dev-cli-02, RR-dev-cli-07, RR-dev-cli-08, RR-repo-06, RR-repo-07 |
| G | Separate gaps with no shared cause | RR-core-02, RR-core-05, RR-core-06, RR-repo-04 |

## Findings whose fix also belongs in another repository

A change made only here leaves the same defect in other repositories. For RR-repo-07 it would also fail the audit.

| Finding | Owner | What the owner holds |
|---------|-------|----------------------|
| RR-dev-cli-02 | timewarp-ganda | `templates/dev-cli/endpoints/build-command.cs.txt` |
| RR-dev-cli-03 | timewarp-ganda | The push filter in `templates/repo-baseline/github/workflows/workflow.yml.template` |
| RR-dev-cli-07 | timewarp-ganda | The `dev-cli-capabilities` check and the `verify-samples` stub |
| RR-dev-cli-08 | timewarp-ganda | The scaffold that writes the file |
| RR-dev-cli-09 | timewarp-ganda | `dotnet-quality: 'preview'` at line 82 of the same workflow template |
| RR-repo-02 | timewarp-ganda | `editorconfig.template`, which is byte-identical to this repository's file |
| RR-repo-06 | timewarp-ganda | The fixer that writes package pins (likely cause, not confirmed by running it) |
| RR-repo-07 | timewarp-ganda | The exact line that the `banned-symbols` check requires |
| RR-dev-cli-05 | timewarp-nuru | `TimeWarp.Nuru.DevCli`, where the shared pipeline would live |
| RR-core-04 | timewarp-nuru | The generator that ignores `Details` |

## Corrections to proposed fixes

The boundary files are frozen. These corrections replace the matching part of the Fix there.

### RR-core-01: the deletion must also move two rules

The finding holds. A new search of the 33 local `master` checkouts found the same users as before: comments in Nuru
and copied files in `timewarp-jenzi`. Other matches for `OperationKind` are the Roslyn type of that name.

The fix keeps the kind rule from `operation-kind.cs`, but it misses the member rules:

- The Design region of `operation-member.cs:5-13` states how `Required` and the default value are derived. Nuru
  follows that rule today
  (`timewarp-nuru/source/timewarp-nuru-analyzers/generators/extractors/operation-endpoint-extractor.bindings.cs:184`).
- Deleting the type therefore deletes the only source region that states a rule in use.

Corrected fix: before deleting, move both rules to the Design region of `operation-attribute.cs`, or to Nuru's
extractor if the owner prefers the rule beside its only reader. Keep the readme's Kind and Member derivation
sections, without the `OperationKind` column heading. Nuru also needs a small cleanup, because
`operation-endpoint-extractor.cs:18`, `nuru-cli-binding-attribute.cs:6`, and
`documentation/user/features/neutral-contracts.md:101` name `CliOperationBinding`.

### RR-repo-01: the root settings also reach the dev CLI

`tools/dev-cli/Directory.Build.props:2` imports the root file, so both properties would apply to the dev CLI too. That
CLI compiles DevCli source from the NuGet package folder, where this repository's `.editorconfig` does not apply
(the comment at `:5-7` says so). Two effects follow:

- **`EnforceCodeStyleInBuild`** can report `IDE` rules on package source that nobody here can edit. Siblings that set
  both properties carry extra `NoWarn` entries for this. For example, `timewarp-flexbox` adds seven `IDE` rules in
  `tools/dev-cli/Directory.Build.props:10`.
- **`TreatWarningsAsErrors`** lets a DevCli version bump break CI. Every CI run, including a release, starts by
  compiling `dev.cs`, so a new warning there stops the run before the pipeline begins.

Corrected fix: set both properties in the root file, and add the needed `IDE` entries to the dev CLI's `NoWarn` in the
same change. One build of the solution and one of `dev.cs` will show which entries are needed.

This also replaces the Recurrence lines of RR-core-07 and RR-dev-cli-12. They ask for TW0007 and TWA0023 to be raised
to error one at a time. `TreatWarningsAsErrors` covers both rules with one setting.

Added intent evidence: the shared build rule treats `.editorconfig` as a build path because "warnings are errors"
(`DevCli/services/pull-request-build-classifier.cs`, Design region). In this repository they are not.

### RR-repo-02: the dev CLI has Roslynator leftovers too

`tools/dev-cli/Directory.Build.props:5-8` suppresses `RCS1046` and `RCS1194` and explains why in a comment. With option 2
(delete the `RCS` lines), remove these as well. With option 1 (add the Roslynator packages), the rules would also run
on the DevCli package source, so the change has the same dev CLI risk as RR-repo-01.

### RR-dev-cli-09: the two edits must land together

With `rollForward: latestFeature`, `setup-dotnet` v4 reads only the major and minor version from `global.json` and
installs the newest release in that channel (`getVersionFromGlobalJson` in the action's source).

- **Both edits together:** CI installs a released SDK that satisfies the pin.
- **Only `global.json` moved to `11.0.100` or later:** the workflow still installs a release candidate, as the recorded
  run did (`rc.3`). That version is lower than the pin, so `dotnet` would refuse to run unless the runner image already
  has a newer SDK.

The same change should recheck the workaround at `tools/dev-cli/Directory.Build.props:17-19`. Its comment says it exists
because of a failure on .NET 11 RC2.

### RR-dev-cli-11: the coverage warning is deliberate

The finding calls the "No files were found" warning meaningless. ganda's coverage policy chose it: `if-no-files-found`
is `warn` "so a release or a path-skipped run does not fail the job"
(`timewarp-ganda/source/timewarp-ganda-audit/ci-code-coverage-policy.cs`, Design region).

Corrected scope: drop the coverage step from this finding. Limiting that step to runs that tested is still
reasonable, but it is a ganda choice and not a defect here. The repeated release condition and the key passed as a
process argument remain. If RR-dev-cli-10 is accepted, splitting the job removes most of the repeated conditions.

## Other checks made here

- **RR-dev-cli-03.** Confirmed: GitHub has no run for merge `ecb3031`. The filter is also an older, shorter copy of ganda's
  template, which already lists `msbuild/**` and `BannedSymbols.txt`. The template still omits `.editorconfig` and
  `assets/`. DevCli's release guard knows that the filters skip more than `kanban/` and leaves that alone on purpose
  (`DevCli/services/release-guard.cs`, Design region), so the filter is the right place for the fix. No existing audit
  check forbids `paths-ignore` on `push`.
- **RR-dev-cli-01.** Confirmed: `CheckVersionAbort`, `LastCheckVersionOutcome`, and
  `GitHubPackageFeedUnreadableException` are all in the pinned DevCli version, so the fix needs no package bump.
- **RR-core-02.** Still constructed. Every direct serialization of this type found in the sibling checkouts passes
  shared contract options, and Nuru's generated JSON context also sets camelCase
  (`timewarp-nuru/source/timewarp-nuru-build/GenerateNuruJsonContextTask.cs:177`).
- **RR-core-03.** Confirmed by Nuru's own guide: importing both namespaces in one file compiles
  (`timewarp-nuru/documentation/user/features/neutral-contracts.md:87`).
- **RR-repo-07.** Banning `System.Diagnostics.Process` is safe for the dev CLI. Neither this repository's dev CLI nor the
  pinned DevCli source uses that type.
- **Locations.** `readme.md:28-29` is added to RR-core-04 and `readme.md:8-9` to RR-core-08 in `findings.md`. The `repo` review
  found that the root readme repeats both statements.

## Ranking

Violations with a produced trigger come first. The rest are ordered by how much code or risk they remove, so the
constructed Violation is ranked by its effect today.

| Rank | ID | Kind | Finding | Why here |
|------|----|------|---------|----------|
| 1 | RR-dev-cli-03 | Violation | Push filter skips CI on merges a release needs | Blocks a release. It has skipped one merge already |
| 2 | RR-dev-cli-01 | Violation | Every version-check failure says "already released" | Gives the wrong remedy during a failed release |
| 3 | RR-dev-cli-02 | Violation | `dev build --clean` cleans Debug, builds Release | The option does not do what it says. CI is unaffected |
| 4 | RR-core-01 | Opportunity | The catalog types have no users | Removes 516 lines and most of the public API |
| 5 | RR-dev-cli-05 | Opportunity | The release pipeline is copied in 14 repositories | Removes up to about 700 lines here and the cause of group B |
| 6 | RR-dev-cli-04 | Opportunity | The release job does not verify the attestation | A manual release can publish an unattested commit |
| 7 | RR-dev-cli-09 | Opportunity | The package is built with a release candidate SDK | Affects every published build |
| 8 | RR-repo-01 | Opportunity | The build does not enforce the code policy | Lets every other warning through |
| 9 | RR-core-04 | Opportunity | `Details` promises text that no CLI or MCP host shows | Authors' text is dropped silently |
| 10 | RR-dev-cli-06 | Opportunity | Duplicate version reader and unreachable checks | Small deletion in release code |
| 11 | RR-repo-02 | Opportunity | `.editorconfig` configures analyzers that are not installed | 34 rules look active and check nothing |
| 12 | RR-core-02 | Violation, constructed | `SharedProblemDetails` lacks the framework's JSON names | Loses data silently, but no org code triggers it |
| 13 | RR-core-03 | Opportunity | Package readme describes removed Nuru attributes | Wrong advice ships in the package |
| 14 | RR-repo-05 | Opportunity | Root readme copies the package readme | Every contract change needs two edits |
| 15 | RR-repo-04 | Opportunity | No license file | The public source shows no license terms |
| 16 | RR-core-06 | Opportunity | Nothing says why `OneOf` is referenced | A cleanup could break Roslynk |
| 17 | RR-core-07 | Opportunity | Test usings cause 15 warnings | Must land before rank 8 |
| 18 | RR-dev-cli-12 | Opportunity | `dev.cs` causes two warnings | Must land before rank 8 |
| 19 | RR-dev-cli-07 | Opportunity | `verify-samples` checks nothing | Reports success falsely, but nothing calls it |
| 20 | RR-repo-07 | Opportunity | Process ban names the wrong skill and has a gap | No code here hits it |
| 21 | RR-dev-cli-08 | Opportunity | A props file applies to nothing | Deletes one file |
| 22 | RR-repo-06 | Opportunity | All package pins are on one line | Hard to read diffs and avoidable conflicts |
| 23 | RR-dev-cli-10 | Opportunity, constructed | Every CI run can request a publishing token | No known case. Org-wide change |
| 24 | RR-dev-cli-11 | Opportunity | `workflow.yml` repeats the release condition | Smaller after the correction above |
| 25 | RR-core-08 | Opportunity | Versions copied by hand | Two small deletions |
| 26 | RR-core-05 | Opportunity | `Description` lacks the blank rule | No blank value is known |

## Dependencies between fixes

| Do first | Then | Reason |
|----------|------|--------|
| RR-core-01 | RR-core-07 | Deleting the catalog tests removes 9 of the 15 warnings |
| RR-core-01 | RR-core-06 | The deleted descriptor holds the only mention of the `OneOf` result shape |
| RR-core-01, RR-core-03, RR-core-04 | RR-repo-05 | Settle what the package readme says before the root readme links to it |
| RR-core-07, RR-dev-cli-12 | RR-repo-01 | Otherwise the new settings fail the build on known warnings |
| RR-dev-cli-10 | RR-dev-cli-11 | Splitting the job removes most of the repeated conditions |

RR-dev-cli-01 should not wait for RR-dev-cli-05. It is a one-line fix to a release defect, and the shared pipeline needs
an org decision first.

## Likely owner decisions

These are for disposition, after the challenge:

- **RR-core-01:** delete the catalog, or make Nuru produce it.
- **RR-dev-cli-05:** one shared release pipeline, or a copy in each repository.
- **RR-repo-02:** install Roslynator, or delete its rules.
- **RR-dev-cli-04:** whether a manual release may skip the attestation check.

## Cross-boundary edges

The edges in `architecture.md` were followed. None gives a new finding:

- **E4 and E12** (the dev CLI uses a published Nuru, which uses a published `TimeWarp.Contracts`): Nuru's source uses none of
  the types RR-core-01 deletes, so the deletion does not affect the dev CLI.
- **E9** (the dev CLI uses `TimeWarp.Mediator` without its own reference): this stays the evidence gap recorded in
  `architecture.md`. No failure was found.
- **E10 and E11** (shared build packages reach every project): this is why the RR-repo-01 and RR-repo-02 fixes also affect the
  dev CLI.

## For the challenger

- The findings were raised by sessions 0d067058 (`core`), 05b249e1 (`dev-cli`), and 75a10cce (`repo`), all on
  claude-opus-5-6. This session, ce916f36, revised the fix or scope of RR-core-01, RR-repo-01, RR-repo-02,
  RR-dev-cli-09, and RR-dev-cli-11, so it cannot challenge those five. A different model is preferred for all 26.
- The claims that rest most on text search of local checkouts are RR-core-01, RR-core-04, and RR-dev-cli-05.
- Claims that no one has run: the default-options result in RR-core-02, the `IDE` rule count in RR-repo-01, and the cause named
  in RR-repo-06.

Status: complete
