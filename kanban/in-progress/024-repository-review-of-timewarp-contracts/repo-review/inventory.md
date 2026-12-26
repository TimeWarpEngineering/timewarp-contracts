# Inventory

Snapshot: `c7ae2f169`, branch `master`, clean checkout (see `scope.md`). Paths are relative to the
source checkout. Every tracked file outside `kanban/` was listed. All C#, project, props, workflow, and
JSON configuration files were read. `.editorconfig` was read only for its diagnostic severities, and one of
the six git hooks was read in full.

## Projects and packages

| Unit | Manifest | Packable | Role |
|------|----------|----------|------|
| `TimeWarp.Contracts` | `source/timewarp-contracts/timewarp-contracts.csproj` | yes, `2.0.0-beta.41` (`source/Directory.Build.props:8`) | The product. `net11.0` only (`:17`), AOT compatible (`:9`) |
| `timewarp-contracts-tests` | `tests/timewarp-contracts-tests/timewarp-contracts-tests.csproj` | no (`:6`) | Jaribu tests on Microsoft.Testing.Platform |
| `dev` (runfile) | `tools/dev-cli/dev.cs`, configured by `tools/dev-cli/Directory.Build.props` | no | Build, test, pack, and release CLI, published AOT to `bin/dev` |

- The solution `timewarp-contracts.slnx` holds the first two. The runfile is not in it, so
  `dev build` and `dev test` do not compile the dev CLI.
- `dev.cs` has no `#:project` or `#:package` lines. Its references and compile items come from
  `tools/dev-cli/Directory.Build.props:22-36`.
- Versions are central in `Directory.Packages.props:7` (13 packages). There are no non-.NET manifests.
- `tools/dev-cli/source/Directory.Build.props` holds package metadata (`1.0.0-beta.1`). No project
  or source file sits under that folder.
- The latest tag is `v2.0.0-beta.40`. The source version `2.0.0-beta.41` is untagged.

## Ownership

| Responsibility | Owner | Source |
|----------------|-------|--------|
| Operation name, summary, long text, group, title | `OperationAttribute` | Purpose and Design, `operation-attribute.cs:1-22` |
| Tri-state tool hints | `DestructiveAttribute`, `OpenWorldAttribute` | `destructive-attribute.cs:5-18`, `open-world-attribute.cs:5-12` |
| Catalog document and entries | `OperationCatalog`, `OperationDescriptor`, `OperationMember`, `OperationKind` | their Design regions |
| Transport bindings, filled by each host | `OperationBindings` and the Http, Cli, and Mcp bindings | `operation-bindings.cs:5-8` |
| Text rendering for CLI and MCP | `IResponseRenderer<TResponse>` | `i-response-renderer.cs:5-8` |
| Shared RFC 7807 problem type | `SharedProblemDetails`, in namespace `TimeWarp.Foundation.Types` | `shared-problem-details.cs:5-14` |
| Reading attributes, deriving kind and members, filling the catalog | not here: each host's generator | `operation-member.cs:6`, `operation-kind.cs:7-9` |
| CI, pack, and release pipeline | `WorkflowCommand` and `PackCommand` in the dev CLI | `workflow-command.cs:4-22`, `pack-command.cs:4-10` |
| Shared dev endpoints and the pull request build rule | not here: `TimeWarp.Nuru.DevCli`, compiled in as source | `dev.cs:7-9`, `workflow-command.cs:14-21` |

## Public surface

**Library, 13 public types.** Three attributes (`OperationAttribute`, `DestructiveAttribute`,
`OpenWorldAttribute`), four catalog types (`OperationCatalog`, `OperationDescriptor`, `OperationMember`,
and the `OperationKind` enum), four binding types (`OperationBindings`, `HttpOperationBinding`,
`CliOperationBinding`, `McpOperationBinding`), `IResponseRenderer<TResponse>`, and
`SharedProblemDetails`. `TypeStemIdentifierAttribute` is internal.

The library holds data and declarations. Its only behaviour is the blank-name guard
(`operation-attribute.cs:31`), blank-to-null normalization on `Details`, `Group`, and `Title`
(`:39-55`), and the `Extensions` default (`shared-problem-details.cs:41`).

**Metadata names are also a contract.** Nuru's generators match
`TimeWarp.Contracts.OperationAttribute`, `DestructiveAttribute`, and `OpenWorldAttribute` as strings,
and emit `global::TimeWarp.Contracts.IResponseRenderer<...>`.

**Dev CLI routes.** Local: `build`, `test`, `pack`, `verify-samples`, `workflow`. Compiled in from
`TimeWarp.Nuru.DevCli`: `audit`, `check-version`, `clean`, `doctor`, `release`, `self-install`, and the
benchmark commands `list` and `run`.

There are no HTTP endpoints and no templates.

**Consumers in the org** (sibling `master` checkouts, read 2026-12-23, not part of the snapshot):

| Repository | Reference | Pin |
|------------|-----------|-----|
| `timewarp-nuru` @ `61681cec1` | `source/timewarp-nuru/timewarp-nuru.csproj:64`; `source/timewarp-nuru-analyzers/timewarp-nuru-analyzers.csproj:45` (private); sample 17 | `2.0.0-beta.40` |
| `timewarp-architecture` @ `af31da695` | `source/foundation/foundation-contracts/foundation-contracts.csproj:8`; type forward in `types/shared-problem-details-type-forward.cs:10` | `2.0.0-beta.40` |
| `Roslynk` @ `819afe5` | `Morris.Roslynk.csproj:30`, `Morris.Roslynk.Cli.csproj:56` | `2.0.0-beta.31` |

## Generated output, generators, and analyzers

- This repository contains no source generator, analyzer, or template.
- Analyzers applied to every project: `Microsoft.CodeAnalysis.BannedApiAnalyzers`
  (`Directory.Build.props:5`) and `TimeWarp.SourceGenerators` (`:8`). `TimeWarp.Build.Tasks` (`:8`)
  stamps git metadata.
- The dev CLI uses Nuru's generator through interceptors (`tools/dev-cli/Directory.Build.props:15`).
- No emitted code is checked in, and this unit ran no build, so no emitted code was read.
- Analyzer suppressions are counted in `.tools/timewarp/ganda/audit/suppression-baseline.json`.

## Tests

29 test methods in 8 classes under `tests/timewarp-contracts-tests/`.

| Area | Tests | What they assert |
|------|-------|------------------|
| `OperationAttribute` | 12 | `Details`, `Group`, and `Title` values and blank handling; the full type name and assembly name |
| Hint attributes | 7 | True and false values, usage flags, metadata names, reflection reads |
| `OperationCatalog` JSON | 10 | `details`, `group`, and hint fields present or omitted; the CLI pattern |

The catalog tests build each descriptor with a private helper in the test file. No production code in
this repository copies an attribute to a descriptor.

Production code with no test here:

- `SharedProblemDetails` serialization and its `Extensions` round trip. The Results of task 002 say the
  foundation tests, including the type-forward test, stayed in `timewarp-architecture`.
- `OperationMember`, `HttpOperationBinding`, `McpOperationBinding`, `IResponseRenderer<TResponse>`
- The blank-name guard on `OperationAttribute`
- All of `tools/dev-cli/`

## Recorded results

No build, test, or audit was run by this unit. Task 023's `work.md` records `./bin/dev build` with 0
errors and 15 existing TW0007 warnings, and `ganda repo audit --fix` with 44 checks passed.

## Leads for the boundary reviewers

These are observations, not findings. No ID is assigned, and nothing here has been judged.

| Boundary | Observation |
|----------|-------------|
| `core` | `OneOf` is referenced (`timewarp-contracts.csproj:22`), but no `.cs` file under `source/` uses a `OneOf` type. |
| `core` | The package readme (`:71-74`) says Nuru has its own `[Destructive]` and `[OpenWorld]`. A search of Nuru's `source/` at `61681cec1` found no such classes. The released Nuru package was not checked. |
| `core` | The version comment (`source/Directory.Build.props:7`) names published `2.0.0-beta.37`. The latest tag is `beta.40`. |
| `dev-cli` | `ReadPropsVersion` appears in both `pack-command.cs:138` and `workflow-release-command.cs:259`. The compiled-in DevCli content already has `PropsVersionReader`. |
| `dev-cli` | `verify-samples` prints success and checks nothing (`verify-samples-command.cs:22-27`). There is no `samples/` folder. |
| `dev-cli` | The `push` path filter (`workflow.yml:12-20`) omits `msbuild/**` and `assets/logo.png`. The shared pull request rule and `dev.jsonc` treat both as build paths. |
| `repo` | The root `readme.md` and the package readme state many of the same rules separately. |
| `repo` | `msbuild/repository.props:8-10` defines paths for `samples/`, `benchmarks/`, and `runfiles/`, which do not exist. |

Status: complete
