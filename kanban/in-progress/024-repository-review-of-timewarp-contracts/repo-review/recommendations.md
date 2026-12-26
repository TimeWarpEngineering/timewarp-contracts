# Recommendations

- Written by: claude-opus-5-6 / fcad0cc9-ba51-4e5a-a5c1-95414a76a317
- Snapshot: `c7ae2f169` (`scope.md`)
- Built from the 19 Accept and 7 Revise rows in `disposition.md`, using its corrected fixes. The full finding text is in
  the file that `findings.md` links for each ID.
- All 26 findings were checked by an independent challenger. None is waiting for a double-check or a confirmed correction.
- **This is a proposal.** Nothing is filed. T numbers are only labels.

## Summary

Thirteen tasks: ten here, one in timewarp-nuru, and two in timewarp-ganda.

- **Start with T1.** It fixes the three defects that happen in ordinary use, and two of them affect releases.
- **T5, T7 and T8 can also start now.** They need no answer and no other task.
- **T10 has to wait for a Nuru release.** The shared release pipeline is on Nuru's master, but no published package has it.
- **Three questions are open.** Each has a default, and the tasks are written for the defaults.

## Questions for the owner

| Question | Default | If you choose the other option | Recommendations |
|----------|---------|--------------------------------|-----------------|
| Should the eight operation catalog types be deleted, or should Nuru produce them and retire its own `CapabilitiesResponse`? | Delete them. Nothing outside this repository's tests uses them. | Turn down T2. T3 and T4 can then start without it, and T11 loses its comment cleanup. The Nuru work needs its own task, because it changes a published wire format. | T2 |
| Should Nuru show `Details` in CLI help and MCP tool descriptions, or should this package promise it for OpenAPI only? | Nuru shows it. | T4 also corrects the text here, and T11 loses its `Details` part. | T4, T11 |
| Should the Roslynator rules in `.editorconfig` be deleted, or should the Roslynator packages be installed? | Delete them. | T6 and T12 add the packages and keep the rules. Do T6 before T9, because the rules will then report on this code and on the dev CLI's package source. | T6, T12 |

## Candidate tasks

Every task comes after the ones it depends on. A title without a repository name is work in this repository.

| ID | Title | Findings | Depends on | Open questions |
|----|-------|----------|------------|----------------|
| T1 | Fix the push filter, the wrong release error, and `dev build --clean` | RR-dev-cli-03, RR-dev-cli-01, RR-dev-cli-02 | - | - |
| T2 | Delete the operation catalog types | RR-core-01 | - | Should the eight operation catalog types be deleted, or should Nuru produce them and retire its own `CapabilitiesResponse`? |
| T3 | Fix the gaps in the remaining contract types and clear the test warnings | RR-core-02, RR-core-05, RR-core-06, RR-core-07 | T2 | - |
| T4 | Correct the package readme and make the root readme link to it | RR-core-03, RR-core-08, RR-repo-05 | T2 | Should Nuru show `Details` in CLI help and MCP tool descriptions, or should this package promise it for OpenAPI only? |
| T5 | Remove dev CLI leftovers, add the license file, and split the package pins | RR-dev-cli-07, RR-dev-cli-08, RR-dev-cli-12, RR-repo-04, RR-repo-06 | - | - |
| T6 | Delete `.editorconfig` settings for analyzers that are not installed | RR-repo-02 | - | Should the Roslynator rules in `.editorconfig` be deleted, or should the Roslynator packages be installed? |
| T7 | Build with a released SDK, pinned only in `global.json` | RR-dev-cli-09 | - | - |
| T8 | Split `workflow.yml` into a CI job and a release job | RR-dev-cli-10, RR-dev-cli-11 | - | - |
| T9 | Enforce the code style in the build and fail on warnings | RR-repo-01 | T3, T5, T7 | - |
| T10 | Adopt Nuru's shared release pipeline once it is released, and delete the local copy | RR-dev-cli-04, RR-dev-cli-05, RR-dev-cli-06 | T8 | - |
| T11 | In timewarp-nuru: read `Details`, and treat a blank `Description` as missing | RR-core-04, RR-core-05, RR-core-01 | - | Should Nuru show `Details` in CLI help and MCP tool descriptions, or should this package promise it for OpenAPI only? |
| T12 | In timewarp-ganda: fix the templates and the pin writer behind five of these findings | RR-dev-cli-03, RR-dev-cli-08, RR-dev-cli-09, RR-repo-02, RR-repo-06 | - | Should the Roslynator rules in `.editorconfig` be deleted, or should the Roslynator packages be installed? |
| T13 | In timewarp-ganda: ban `System.Diagnostics.Process` in the required rules | RR-repo-07 | - | - |

T11, T12 and T13 belong on other boards, so file them there. Record each one in `decisions.md` as, for example,
`Filed as TimeWarpEngineering/timewarp-ganda#NNN`.

## Task details

### T1. Fix the push filter, the wrong release error, and `dev build --clean`

- **Push filter.** In `.github/workflows/workflow.yml:11-20`, replace the `paths` list with
  `paths-ignore: ['kanban/**']`. `dev release` skips only kanban commits, so any other merge needs a CI run.
  The cost is one CI run for a merge that changes only documentation.
- **Release error.** In `workflow-release-command.cs:128-132`, pass `CheckVersionAbort.FormatAbortReason(...)` to
  `AbortPipeline` in place of the fixed "version already released" text. The pinned DevCli already has it. T10 later deletes
  this code, but the fix is one line and T10 has to wait.
- **`--clean`.** Delete the option from `build-command.cs`. It cleans Debug and then builds Release. ganda made the same
  choice for its template, and `dev clean` does the full job.

**Done when:** a merge that changes only `readme.md` gets a CI run, and a kanban-only merge does not. A failed nuget.org
lookup is reported as a lookup failure.

### T2. Delete the operation catalog types

1. First move the kind rule (`operation-kind.cs:6-9`) and the member rule (`operation-member.cs:5-13`) into the Design region
   of `operation-attribute.cs`. Nuru follows the member rule today, and that region is its only source.
2. Delete `operation-catalog.cs`, `operation-descriptor.cs`, `operation-member.cs`, `operation-kind.cs`,
   `operation-bindings.cs`, `http-operation-binding.cs`, `cli-operation-binding.cs`, `mcp-operation-binding.cs`, and
   `type-stem-identifier-attribute.cs`.
3. Delete the three `operation-catalog-*-tests.cs` files.
4. Remove the descriptor and catalog mentions from the Design regions of `operation-attribute.cs`,
   `destructive-attribute.cs` and `open-world-attribute.cs`.
5. In both readmes, remove the Catalog section and the catalog columns. Keep the Kind and Member derivation sections of the
   package readme, with a column heading that does not name `OperationKind`.

This removes 516 lines and 8 of the 13 public types. The package is on a prerelease version, so no stable API breaks.

**Done when:** no source, test, or readme names a deleted type. Search the org checkouts for the eight names again first,
because the claim that nobody uses them rests on a text search from 2026-12-23.

### T3. Fix the gaps in the remaining contract types and clear the test warnings

- **`SharedProblemDetails`.** Add `[JsonPropertyName]` for `type`, `title`, `status`, `detail` and `instance`, and a
  round-trip test with default `JsonSerializerOptions`. No org code hits the gap today.
- **Blank text.** Give `Description` the same setter as `Details`, `Group` and `Title`, and add a test. In the Design region
  of `operation-attribute.cs`, state one blank rule for all four. Also say that generators read the attribute as metadata, so
  each generator must apply the rule itself.
- **`OneOf`.** Keep the reference. In the Design region of `SharedProblemDetails`, give the reason: handlers return
  `OneOf<TSuccess, SharedProblemDetails>`, so this package carries `OneOf` for its consumers. Roslynk gets it only this way.
- **Test usings.** Move the file-level `using` lines in the test files to `global-usings.cs`.

**Why it needs T2:** T2 removes 9 of the 15 `using` lines and edits the same Design region. If T2 is turned down, move all 15.

**Done when:** the build reports no TW0007 warning.

### T4. Correct the package readme and make the root readme link to it

- In `source/timewarp-contracts/readme.md`, delete lines 71-74. Nuru removed the attributes they warn about.
- Correct lines 35-37: only the timewarp-architecture generators need a named `[Operation]`. Nuru reads the hints on any
  endpoint class.
- Remove the Mediator version from both readmes, and the outdated comment at `source/Directory.Build.props:7`.
- In the root `readme.md`, delete lines 21-64 and link to the package readme. Keep the introduction, the folders, and the
  commands. Add how to get `bin/dev`: `dotnet run --file tools/dev-cli/dev.cs -- self-install`.

**If the answer is OpenAPI only:** also correct the `Details` text in the package readme (line 19) and in the Design region
at `operation-attribute.cs:8`. Do that after T3, which edits the same region.

Line numbers are from the snapshot. T2 will have moved some of them.

### T5. Remove dev CLI leftovers, add the license file, and split the package pins

- **`verify-samples`.** Set `dev-cli-capabilities.require-verify-samples = false` under `[ganda.audit]` in `.editorconfig`,
  with a reason and the task ID. This repository has no such section yet. Then delete `verify-samples-command.cs`.
- **Unused props file.** Delete `tools/dev-cli/source/Directory.Build.props` and its folder.
- **`dev.cs:15-16`.** Rename the two lambda parameters to `nuruTelemetryOptions` and `serviceCollection`.
- **License.** Add a root `license` file with the Unlicense text.
- **Package pins.** Put each `PackageVersion` in `Directory.Packages.props` on its own line, and drop the asset settings from
  the `BannedApiAnalyzers` pin. Split `Directory.Build.props:8` the same way.

**Done when:** a CI run shows no TWA0023 warning, and the audit passes without `verify-samples`.

### T6. Delete `.editorconfig` settings for analyzers that are not installed

- Delete the Roslynator settings and their comments (`.editorconfig:130-132` and `:341-412`), the three `globalusingsanalyzer` lines
  (`:416-418`), and the `TWA002` lines (`:423-424`).
- Keep `TW0007.filename` at `:421`. The installed analyzer reads it, and the audit requires it.
- Delete the style options that are set twice, and keep the value that is in force today, which is the later one.
- Remove `RCS1046` and `RCS1194` from `NoWarn` in `tools/dev-cli/Directory.Build.props:8`, and the comment that explains them.
- Run `ganda repo audit --fix` to lower the suppression baseline.

### T7. Build with a released SDK, pinned only in `global.json`

Make both edits in one change. Moving only `global.json` breaks CI.

- In `global.json`, set the version to `11.0.100` and `allowPrerelease` to false.
- In the `setup-dotnet` step of `workflow.yml`, use `global-json-file: global.json` and delete `dotnet-version` and
  `dotnet-quality`.
- Recheck the RC2 workaround at `tools/dev-cli/Directory.Build.props:17-19`. Delete it if self-install works without it.

**Done when:** the CI log shows a released 11.0 SDK.

### T8. Split `workflow.yml` into a CI job and a release job

| Job | Runs for | Permissions |
|-----|----------|-------------|
| `ci` | pull requests, pushes, and dispatch with `mode=merge` | `contents: read` |
| `release` | published releases, and dispatch with `mode=release` or `mode=probe` | `contents: read`, `actions: read`, `id-token: write` |

- Keep the job name `ci`, in case branch protection names it. That setting was not read.
- Keep the break-glass confirmation as the first step of the release job.
- Pass the key as `NUGET_API_KEY` in the step's `env`, not as an argument. The push step already reads that variable.
- Leave the coverage step as ganda's policy wrote it, in the `ci` job.
- The release pipeline from T10 needs `packages: read` if it queries GitHub Packages. The `workflow-packages-read` audit check
  says whether this repository does.

**Check on nuget.org:** the trusted-publishing policy was not read. If it names a GitHub environment, the release job must use
it. Run the probe after the merge.

### T9. Enforce the code style in the build and fail on warnings

- Set `EnforceCodeStyleInBuild` and `TreatWarningsAsErrors` in the root `Directory.Build.props`.
- Build the solution, then `dev.cs`. The root file also reaches the dev CLI, which compiles DevCli source that nobody can edit
  here. Add only the `IDE` rules reported on that package source to `NoWarn` in `tools/dev-cli/Directory.Build.props`.
- Fix what the build reports on this repository's own code. How much that is stays unknown until a build is run.

**Why it needs T3 and T5:** their 17 known warnings would become errors. **Why it needs T7:** the exceptions should be
measured with the SDK that CI uses.

**What this costs:** a DevCli update that adds a warning will stop CI until it is handled. Twelve sibling repositories already
work this way.

### T10. Adopt Nuru's shared release pipeline

**Waits for:** the first `TimeWarp.Nuru.DevCli` release after `4.0.0-beta.31`. A release needs an explicit request in
timewarp-nuru. No task there is missing: Nuru task 647 is done.

- Update the Nuru and DevCli pins, and compile the package's `release` sources into the dev CLI.
- Call `ReleasePipeline.RunAsync` from `workflow-command.cs`, and delete `workflow-release-command.cs` and
  `workflow-release-steps.cs` (573 lines).
- Read `NUGET_API_KEY` in this repository's handler. The shared pipeline takes the key only as a parameter.
- Leave the attestation mode unset, so the release default `Require` applies.
- Keep `pack-command.cs`, because the shared pipeline does not pack. Replace its private version reader (`:138-149`) with
  `PropsVersionReader.Read`.

**Why it needs T8:** T8 decides how the key arrives and which permissions the release job has.

**Done when:** a manual release and a GitHub Release both refuse a commit without a valid attestation. Until this lands, both
can publish such a commit. No past case is known.

### T11. In timewarp-nuru: read `Details`, and treat a blank `Description` as missing

- Read `Details` from `[Operation]` and use it for CLI long help and the MCP tool description. Today it is dropped without a
  diagnostic.
- Treat a blank `Description` as missing in `operation-endpoint-extractor.cs:94`, as the architecture generators do.
- Add a generator test whose `[Operation]` sets every named argument and checks that each one reaches the output.
- If T2 goes ahead, reword the three mentions of `CliOperationBinding`: `operation-endpoint-extractor.cs:18`,
  `nuru-cli-binding-attribute.cs:6`, and `documentation/user/features/neutral-contracts.md:101`.

Keep architecture's TWA0035, which already reports a blank description on routed requests.

### T12. In timewarp-ganda: fix the templates and the pin writer

| Finding | Change |
|---------|--------|
| RR-dev-cli-03 | In the workflow template, replace the push `paths` list with `paths-ignore: ['kanban/**']` |
| RR-dev-cli-09 | In the same template, drop `dotnet-quality: 'preview'` and read the SDK from `global.json` |
| RR-dev-cli-08 | Stop scaffolding `tools/dev-cli/source/Directory.Build.props` (`dev-cli-operations.cs:388`) |
| RR-repo-02 | In `editorconfig.template`, delete the same lines as T6 |
| RR-repo-06 | In `package-operations.cs`, write each added element on its own line. Reproduce this first: the cause is likely, not confirmed |

ganda has already fixed three related points, so they are not in this task: the `--clean` step in its template, the option to
drop `verify-samples`, and the skill name in the process ban.

### T13. In timewarp-ganda: ban `System.Diagnostics.Process`

Add `T:System.Diagnostics.Process` to `ExpectedBannedSymbolsRules` (`audit-check-constants.cs:54-58`), with the same message
as `ProcessStartInfo`. Today `Process.Start("git")` is not reported.

This rule reaches every org repository, and it fails the build where warnings are errors. Search the org for uses first, and
decide what they should do.

No task is needed here. The next `ganda repo audit --fix` corrects the skill name, and adds the new line once T13 ships.

## Order of work

1. **Now:** T1, T5, T7 and T8. In timewarp-ganda, T13.
2. **After the owner's answers:** T2, T6, T11 and T12.
3. **After T2:** T3 and T4. T4 also needs the answer about `Details`.
4. **After T3, T5 and T7:** T9.
5. **After T8 and the Nuru release:** T10.

**Tasks that edit the same files.** Run these one after another to avoid merge conflicts:

- `.github/workflows/workflow.yml`: T1, T7, T8
- `.editorconfig`: T5, T6
- `tools/dev-cli/Directory.Build.props`: T6, T7, T9, T10
- `Directory.Build.props`: T5, T9
- `Directory.Packages.props`: T5, T10
- `operation-attribute.cs`: T2, T3, and T4 if the answer is OpenAPI only
- both readmes: T2, T4

## Prevention ideas not proposed as tasks

The reviews suggest more audit checks: a push filter that ignores only `kanban/**`, a prerelease SDK pin, a missing license
file, `TreatWarningsAsErrors`, and `id-token: write` on push runs. They are left out because T12 fixes the shared templates,
and the remaining cases are rare or have not caused a failure. The ideas stay on record in the boundary files.

Status: complete
