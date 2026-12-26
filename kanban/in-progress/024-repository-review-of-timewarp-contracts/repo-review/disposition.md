# Disposition

- Author of every row: claude-opus-5-6 / 949a5415-b948-4ea2-9174-3e980c43fbfa
- Independence: this session neither raised nor challenged any finding. It runs on the same model as the session that
  raised them (claude-opus-5-6), so the independent check is the challenge, by grok-4.7 and gpt-6.3-astra.
- Snapshot: `c7ae2f169`. The source checkout is now at `b4b0926`, with no change outside `kanban/` since the snapshot.
- Basis: the host's `Verified` receipts in `state.md`. All 26 open findings have one. There are no verification gaps, so
  no finding is marked `unverified`.
- No build, test, or audit was run.

## Result

| Verdict | Count | IDs |
|---------|-------|-----|
| Accept | 19 | RR-core-02, RR-core-03, RR-core-04, RR-core-06, RR-core-07, RR-core-08, RR-dev-cli-01, RR-dev-cli-02, RR-dev-cli-03, RR-dev-cli-05, RR-dev-cli-06, RR-dev-cli-07, RR-dev-cli-08, RR-dev-cli-10, RR-dev-cli-12, RR-repo-04, RR-repo-05, RR-repo-06, RR-repo-07 |
| Revise | 7 | RR-core-01, RR-core-05, RR-dev-cli-04, RR-dev-cli-09, RR-dev-cli-11, RR-repo-01, RR-repo-02 |
| Reject | 0 | none |
| Escalate | 0 | none |

RR-repo-03 is merged into RR-dev-cli-09 and has no verdict of its own.

Challenge files are cited as **R1** (`challenge/round-1/grok-01a2a2d6-f110-7572-9400-11922f1820f4.md`) and **R2**
(`challenge/round-2/<id>.md`). Each has a section or file for the finding's ID.

## What changed in other repositories

Sibling repositories have changed since the boundary reviews and round 1. This session read their local `master`
checkouts on 2026-12-26: timewarp-nuru @ `1bd08a7dd` and timewarp-ganda @ `ef9c16e41`. The findings here still hold,
because this repository's code has not changed. Some fixes are now smaller.

These notes come from this session's reading. **No challenger has checked them**, except that R2 also cites the
attestation gate in Nuru's new pipeline.

| Change | Findings | Effect on the fix |
|--------|----------|-------------------|
| Nuru task 647 moved the release pipeline into `TimeWarp.Nuru.DevCli` as `ReleasePipeline`. It is opt-in and ships in the next release after `4.0.0-beta.31`. | RR-dev-cli-01, RR-dev-cli-04, RR-dev-cli-05, RR-dev-cli-06 | The shared pipeline now exists, so the work here is to adopt it. |
| ganda removed the Debug clean step from its build template (`74a4cc5a8`). | RR-dev-cli-02 | Delete the option here too. |
| ganda lets a repository switch off a required dev CLI command in `.editorconfig` (`d213619af`). | RR-dev-cli-07 | The stub can be deleted here without a ganda change. |
| ganda has a `build-code-style` audit check for `EnforceCodeStyleInBuild`. | RR-repo-01 | Half of the proposed check exists. None covers `TreatWarningsAsErrors`. |
| ganda has a `pull-request-id-token` audit check. | RR-dev-cli-10 | The proposed check exists for pull requests. It does not cover push runs. |
| ganda's required process ban now names `tw-amuru`. | RR-repo-07 | `ganda repo audit --fix` should correct the name here. The gap for `Process` remains. |

The installed `ganda` already contains all of the ganda changes above.

## Verdicts: `core`

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-core-01 | Revise | Nothing outside this repository's tests builds or reads the eight types. R1 upheld the corrected fix. **Corrected fix:** first move the kind rule (`operation-kind.cs:6-9`) and the member rule (`operation-member.cs:5-13`) into the Design region of `operation-attribute.cs`. Then delete the eight types, `TypeStemIdentifierAttribute`, and the three catalog test files. Keep the readme's Kind and Member derivation sections. Nuru still names `CliOperationBinding` in two comments and one guide. Deletion is the default. The alternative is an owner question below. |
| RR-core-02 | Accept | `shared-problem-details.cs:20-38` has no `JsonPropertyName`, although its Design region says it mirrors the framework type exactly. R1 confirmed the five framework names. The trigger is constructed: no org caller uses default options, so priority is low. |
| RR-core-03 | Accept | `readme.md:71-74` in the package warns about Nuru attributes that no longer exist. R1 upheld both edits. |
| RR-core-04 | Accept | `operation-attribute.cs:8` says `Details` is the MCP tool body and CLI long help. R1 found no Nuru code that reads it, and that is still true at `1bd08a7dd`. The default is for Nuru to read it. Limiting the text here to OpenAPI is the alternative, and it is an owner question below. |
| RR-core-05 | Revise | Both challengers agree that the setter alone does not fix the difference. **Corrected claim (R2):** hosts treat a blank `Description` differently. Architecture turns it into null (`contracts-collector.cs:159-160`), and Nuru keeps the raw value (`operation-endpoint-extractor.cs:94`). **Corrected fix:** state one blank rule for all four text members in the Design region, apply it where Nuru reads `Description`, give the property the same setter, and test both paths. Architecture's TWA0035 already reports a blank description on routed requests, so keep it. The trigger is constructed, so priority is low. |
| RR-core-06 | Accept | `timewarp-contracts.csproj:22` references `OneOf`, and no source file here uses it. R1 confirmed that Roslynk gets `OneOf` only through this package. Keep the reference and write the reason in the Design region of `SharedProblemDetails`. |
| RR-core-07 | Accept | R1 counted the same 15 file-level `using` lines. RR-core-01 removes nine of them. This must land before RR-repo-01. |
| RR-core-08 | Accept | The comment at `source/Directory.Build.props:7` is out of date, and both readmes copy the Mediator version by hand. R1 upheld deleting the copies. |

## Verdicts: `dev-cli`

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-dev-cli-01 | Accept | `workflow-release-command.cs:128-132` prints "version already released" for every failed version check. R1 confirmed that the one-line fix works with the pinned package. `ReleasePipeline` also contains the fix, but it is not released yet, so do not wait for it. |
| RR-dev-cli-02 | Accept | `build-command.cs:65-68` cleans the default configuration, and `:76-80` builds Release. R1 upheld both remedies: pass Release, or delete the option. ganda has since chosen deletion for its template, and `dev clean` still does the full job. |
| RR-dev-cli-03 | Accept | `workflow.yml:11-20` skips more than kanban-only merges, and `dev release` exempts only `kanban/`. R1 upheld `paths-ignore: ['kanban/**']`. ganda's template still omits `.editorconfig` and `assets/`, so it needs the same change. |
| RR-dev-cli-04 | Revise | Both challengers confirmed the gap and corrected the fix. **Corrected claim (R2):** a manual release or a hand-made GitHub Release can publish an otherwise eligible package without checking its commit's audit attestation. No past case is known. **Corrected fix:** after the ancestry check, verify `HEAD` with `AttestationVerifyRunner.VerifyAsync`, using the configured mode with `Require` as the default. Do not use `ReleaseAttestationGuard`, which needs two commit ids. `ReleasePipeline` already does this (`release-pipeline.cs:131-140`), so adopting it closes the finding. Test both release entry points. |
| RR-dev-cli-05 | Accept | R1 confirmed the hand-kept copy and its drift, but did not recount the 14 repositories. The boundary review marked the direction as a possible contested choice. Nuru task 647 has since built the shared pipeline, so no debate is needed. The remaining work here is to adopt it once it is released and delete the local copy. Packing stays here, because the shared pipeline does not pack. |
| RR-dev-cli-06 | Accept | R1 confirmed the two private version readers, the late failure on a missing version, and the unreachable checks. `ReleasePipeline` replaces the release half. `pack-command.cs:138-149` still needs `PropsVersionReader.Read`. |
| RR-dev-cli-07 | Accept | `verify-samples-command.cs:22-27` reports success without looking for a sample. R1 upheld an interim message, because deleting the command failed the audit then. ganda now accepts `dev-cli-capabilities.require-verify-samples = false`, so the smaller fix is to set that and delete the file. |
| RR-dev-cli-08 | Accept | R1 confirmed that MSBuild never imports `tools/dev-cli/source/Directory.Build.props`. ganda's scaffold still writes it (`dev-cli-operations.cs:388`), so it needs a change there too. |
| RR-dev-cli-09 | Revise | Includes the merged RR-repo-03. `workflow.yml:59-63` asks for a preview SDK, and `global.json:3-5` pins a release candidate. **Corrected fix (upheld by R1):** make both edits in one change. Point `setup-dotnet` at `global.json` and delete the two version inputs. Pin a released SDK with `allowPrerelease` false. Changing only `global.json` breaks CI. Recheck the RC2 workaround at `tools/dev-cli/Directory.Build.props:17-19` in the same change. |
| RR-dev-cli-10 | Accept | `workflow.yml:48-51` grants `id-token: write` to the only job, so pull request and push runs have it too. The trigger is constructed: no compromised dependency is known. R1 upheld splitting the job. |
| RR-dev-cli-11 | Revise | **Corrected scope (upheld by R1):** drop the coverage warning, which is deliberate ganda policy. The release condition written four times and the NuGet key passed as a process argument remain. Do this with the RR-dev-cli-10 split, which removes most of the conditions. `ReleasePipeline` takes the key as a parameter and does not read `NUGET_API_KEY`, so after adoption this repository's handler must read the variable. |
| RR-dev-cli-12 | Accept | `dev.cs:15-16` causes two TWA0023 warnings. R1 confirmed the new names, `nuruTelemetryOptions` and `serviceCollection`. This must land before RR-repo-01. |

## Verdicts: `repo`

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-repo-01 | Revise | No props file sets `EnforceCodeStyleInBuild` or `TreatWarningsAsErrors`. **Corrected fix (upheld by R1):** set both in the root file after RR-core-07 and RR-dev-cli-12. In the same change, add the `IDE` rules that a build of `dev.cs` reports to the dev CLI's `NoWarn`. How many rules that is stays unknown until a build is run. |
| RR-repo-02 | Revise | `.editorconfig` has 51 Roslynator severity lines, and Roslynator is not installed. **Corrected fix (upheld by R1):** delete those lines, and with them the `RCS1046` and `RCS1194` suppressions at `tools/dev-cli/Directory.Build.props:8`. In either case, delete the `globalusingsanalyzer` lines, the `TWA002` line, and the duplicate style options. Deletion is the default. Installing Roslynator is an owner question below. ganda's template still has the same lines. |
| RR-repo-04 | Accept | The root has no license file, and `source/Directory.Build.props:20` declares `Unlicense`. R1 upheld adding the text. |
| RR-repo-05 | Accept | `readme.md:21-64` repeats the package readme. R1 upheld replacing it with a link. Do it after RR-core-01, RR-core-03, and RR-core-04 settle the package readme. |
| RR-repo-06 | Accept | `Directory.Packages.props:7` holds all 13 pins on one line. R1 upheld one element per line. That ganda's fixer causes this is likely but not confirmed. |
| RR-repo-07 | Accept | `BannedSymbols.txt:3` names the wrong skill and does not ban `System.Diagnostics.Process`. R1 upheld both points. The name is now fixed in ganda's required rule. The missing ban still has to be added there (`audit-check-constants.cs:57`), or the audit would not carry it. |

## Routing

No debate or ballot is needed. No fact is disputed, and each open choice has a default that the evidence supports.

Open owner questions, which `recommendations.md` turns into its question table:

| ID | Question | Default used | If the owner chooses the other option |
|----|----------|--------------|---------------------------------------|
| RR-core-01 | Delete the operation catalog types, or have Nuru produce them and retire its own `CapabilitiesResponse`? | Delete | The deletion is withdrawn. The work moves to Nuru and changes a published wire format. |
| RR-core-04 | Should Nuru show `Details` in CLI help and MCP tool descriptions, or should this package promise it for OpenAPI only? | Nuru shows it | The fix becomes a text edit here, with no Nuru work. |
| RR-repo-02 | Delete the Roslynator rules, or install the Roslynator packages? | Delete | The rules start to run on this code and on the dev CLI's package source, with the same risk as RR-repo-01. |

RR-dev-cli-04 and RR-dev-cli-05 were also listed in the synthesis as likely owner decisions. Both are settled: the shared
release default is `Require`, and Nuru has built the shared pipeline.

Status: complete
