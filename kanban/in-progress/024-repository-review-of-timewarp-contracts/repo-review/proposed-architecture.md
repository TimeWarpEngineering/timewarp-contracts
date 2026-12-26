# Proposed architecture

- Written by: claude-opus-5-6 / fcad0cc9-ba51-4e5a-a5c1-95414a76a317
- Snapshot: `c7ae2f169`. Edge numbers and rules are those in `architecture.md`.
- The diagram assumes the default answers in `recommendations.md`.

**No dependency edge is added or removed.** The review found no forbidden edge, no cycle, and no leak. What changes is which
part owns the release pipeline, the SDK version, and the operation output.

## Proposed

```mermaid
flowchart TD
  subgraph repo[timewarp-contracts repository]
    Tests[timewarp-contracts-tests]
    Core["TimeWarp.Contracts<br/>attributes, IResponseRenderer, SharedProblemDetails<br/>no catalog types (T2)"]
    Dev["dev CLI runfile<br/>build, test, pack, workflow<br/>no release steps of its own (T10)"]
  end

  Tests -->|E1| Core
  Core -->|E2| Mediator[TimeWarp.Mediator]
  Tests -->|E3| Jaribu[TimeWarp.Jaribu.TestingPlatform]
  Dev -->|E4| Nuru["TimeWarp.Nuru<br/>owns the capabilities output<br/>reads Details (T11)"]
  Dev -->|E5| DevCli["TimeWarp.Nuru.DevCli<br/>owns the release pipeline"]
  Dev -->|E6| Amuru[TimeWarp.Amuru]
  Dev -->|E7| AmuruTools[TimeWarp.Amuru.Tools]
  Dev -->|E8| Terminal[TimeWarp.Terminal]
  Dev -.->|E9 transitive| Mediator
  repo -->|E10 private| SourceGenerators[TimeWarp.SourceGenerators]
  repo -->|E11 private| BuildTasks[TimeWarp.Build.Tasks]
  Nuru -->|E12 published package| Core
```

## What changes

| Responsibility | Today | Proposed | Tasks |
|----------------|-------|----------|-------|
| Description of all operations | Eight types here that nothing uses, and Nuru's `CapabilitiesResponse` | Nuru's `CapabilitiesResponse` only | T2 |
| Kind and member rules | Design regions of two catalog types | Design region of `operation-attribute.cs` | T2 |
| Release steps | A copy in this dev CLI | `ReleasePipeline` in `TimeWarp.Nuru.DevCli` | T10 |
| Attestation check on release | `dev release` only | Every release path | T10 |
| Publishing permission | The one job that runs everything | The release job only | T8 |
| SDK version | `global.json` and `workflow.yml` | `global.json` | T7 |
| Code style | Editor only | The build, with warnings as errors | T9 |
| Contract documentation | Two readmes | The package readme | T4 |

## Rules

Rules I1 to I10 hold today and stay as they are.

- **I10** (a release publishes the tested CI artifact) moves with the pipeline. The shared pipeline also has no rebuild step.
- **I1 to I3** could be enforced by one `PackageConformance.Check` test that allows only `TimeWarp.Mediator` and `OneOf`. It
  would also protect the `OneOf` reference from RR-core-06. No rule is broken today, so this is not a proposed task.

## Evidence gaps that remain

No finding depends on these two questions, so neither has a task. The Design region of `dev.cs` is the place to answer them.

- May the dev CLI reference the project in `source/`, or must it use published packages?
- Should the dev CLI reference `TimeWarp.Mediator` directly (E9)?

T3 closes the third gap in `architecture.md`, the reason for the `OneOf` reference.

Status: complete
