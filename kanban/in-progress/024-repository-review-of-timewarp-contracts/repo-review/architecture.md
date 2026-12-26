# Architecture

Snapshot: `c7ae2f169`. Paths are relative to the source checkout. The proposed diagram is a later
output (`proposed-architecture.md`).

## Observed

```mermaid
flowchart TD
  subgraph repo[timewarp-contracts repository]
    Tests[timewarp-contracts-tests]
    Core[TimeWarp.Contracts]
    Dev[dev CLI runfile]
  end

  Tests -->|E1| Core
  Core -->|E2| Mediator[TimeWarp.Mediator]
  Tests -->|E3| Jaribu[TimeWarp.Jaribu.TestingPlatform]
  Dev -->|E4| Nuru[TimeWarp.Nuru]
  Dev -->|E5| DevCli[TimeWarp.Nuru.DevCli]
  Dev -->|E6| Amuru[TimeWarp.Amuru]
  Dev -->|E7| AmuruTools[TimeWarp.Amuru.Tools]
  Dev -->|E8| Terminal[TimeWarp.Terminal]
  Dev -.->|E9 transitive| Mediator
  repo -->|E10 private| SourceGenerators[TimeWarp.SourceGenerators]
  repo -->|E11 private| BuildTasks[TimeWarp.Build.Tasks]
  Nuru -->|E12 published package| Core
```

| Edge | From -> to | Evidence |
|------|------------|----------|
| E1 | tests -> `TimeWarp.Contracts` (project) | `tests/timewarp-contracts-tests/timewarp-contracts-tests.csproj:18` |
| E2 | `TimeWarp.Contracts` -> `TimeWarp.Mediator` | `source/timewarp-contracts/timewarp-contracts.csproj:21` |
| E3 | tests -> `TimeWarp.Jaribu.TestingPlatform` | `tests/timewarp-contracts-tests/timewarp-contracts-tests.csproj:13` |
| E4 | dev CLI -> `TimeWarp.Nuru` | `tools/dev-cli/Directory.Build.props:30` |
| E5 | dev CLI -> `TimeWarp.Nuru.DevCli` (compiled in as source) | `tools/dev-cli/Directory.Build.props:31` |
| E6 | dev CLI -> `TimeWarp.Amuru` | `tools/dev-cli/Directory.Build.props:32` |
| E7 | dev CLI -> `TimeWarp.Amuru.Tools` | `tools/dev-cli/Directory.Build.props:34` |
| E8 | dev CLI -> `TimeWarp.Terminal` | `tools/dev-cli/Directory.Build.props:35` |
| E9 | dev CLI uses `TimeWarp.Mediator` with no reference of its own | `tools/dev-cli/global-usings.cs:24`; it arrives through the `TimeWarp.Nuru` 4.0.0-beta.28 nuspec |
| E10 | every project -> `TimeWarp.SourceGenerators`, `PrivateAssets="all"` | `Directory.Build.props:8` |
| E11 | every project -> `TimeWarp.Build.Tasks`, `PrivateAssets="all"` | `Directory.Build.props:8` |
| E12 | `TimeWarp.Nuru` 4.0.0-beta.28 -> `TimeWarp.Contracts` 2.0.0-beta.40 | the published Nuru nuspec, outside this repository |

There are no `InternalsVisibleTo`, `#:project`, or `#:package` lines.

`OneOf` (`timewarp-contracts.csproj:22`) is third party, and its types appear in no public signature,
so it is left off the diagram. The other third-party references are `BannedApiAnalyzers`, `Shouldly`,
and `CodeCoverage`.

### Cycles and leaks

- **Project cycles:** none. E1 is the only project edge.
- **Package loop across releases:** E4 then E12. The repository's build tool uses a published
  Nuru, which uses an earlier published `TimeWarp.Contracts`. The dev CLI does not reference the project
  in `source/`, and the product package has no edge to Nuru. The versions differ, so this is a bootstrap
  loop, not a cycle in one build graph.
- **Transitive leaks:** none found in the library's public signatures. They use only framework types and
  this assembly's own types.
- **E9** is a transitive use inside a tool, not a public API leak.

## Intended

Rules come from Design regions, checks, and task kitchens, as the evidence policy requires.

| # | Rule | Intent source | Observed | Machine check |
|---|------|---------------|----------|---------------|
| I1 | `TimeWarp.Contracts` must not reference ASP.NET Core, because the browser client shares it | `shared-problem-details.cs:9-10` | holds | proposed: a `PackageConformance.Check` test on the package's edges |
| I2 | `TimeWarp.Contracts` must not reference the foundation HTTP types | `shared-problem-details.cs:6`, `http-operation-binding.cs:6` | holds | proposed: the same test |
| I3 | `TimeWarp.Contracts` references `TimeWarp.Mediator` so that consumers get the marker interfaces | task 003 Description, through `ganda why` on `timewarp-contracts.csproj:21` | holds (E2) | proposed: the same test |
| I4 | The package does not reflect over request classes | `operation-member.cs:6` | holds: no reflection under `source/` | none. A banned-symbol entry scoped to the project could enforce it |
| I5 | `TypeStemIdentifierAttribute` stays internal | `type-stem-identifier-attribute.cs:7` | holds | none |
| I6 | The three attribute metadata names are fixed | `destructive-attribute.cs:9-10`, `open-world-attribute.cs:8-9` | holds | existing: `operation-attribute-name-tests.cs:16`, `tool-hint-attribute-tests.cs:59-60` |
| I7 | `SharedProblemDetails` keeps the namespace `TimeWarp.Foundation.Types` | `shared-problem-details.cs:7-8` | holds | none here. Task 002 records a forward test in `timewarp-architecture` |
| I8 | `net11.0` is the only target | `timewarp-contracts.csproj:11-15` | holds | partial: pack requires `lib/net11.0` (`pack-command.cs:19-24`), but does not reject an extra target |
| I9 | The pull request build rule is not copied into this repository | `workflow-command.cs:19-21` | holds | partial: the audit check `dev-workflow-classifier` confirms the shared rule is called |
| I10 | A release publishes the tested CI artifact and does not rebuild | `workflow-command.cs:8-9` | holds: the release path calls no build or pack step | none |

No forbidden edge was observed.

### Evidence gaps

| Question | Sources checked | Where the rule would live |
|----------|-----------------|---------------------------|
| Why does the package reference `OneOf`? | No Design region states it. Task 002 fixes the dependency list as Mediator plus `OneOf` but gives no reason. | A comment beside the reference in `timewarp-contracts.csproj`, or a conformance test listing the allowed edges |
| May the dev CLI reference the product project, or must it stay on published packages? | `dev.cs`, `global-usings.cs`, and `Directory.Build.props` under `tools/dev-cli/` | The Design region of `dev.cs` |
| Should the dev CLI declare `TimeWarp.Mediator` directly (E9)? | `global-usings.cs:6` says where `ICommand` and `Unit` live, not how the package should arrive | The same Design region, or an explicit reference |

## Documentation compared with both diagrams

- Both readmes name the dependencies as `TimeWarp.Mediator` (15.0.0-beta.13) and `OneOf`
  (`readme.md:8-9`, `source/timewarp-contracts/readme.md:9`). This matches the manifests.
- Both readmes give `net11.0` as the only target. This matches.
- No document describes the dev CLI edges or the bootstrap loop (E4, E12).
- No drift from the diagrams was found. The other documentation leads are in `inventory.md`.

Status: complete
