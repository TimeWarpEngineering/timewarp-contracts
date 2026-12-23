# Repository review scope

- Trigger: ganda repo review (comprehensive), 2026-12-23
- Repository: TimeWarpEngineering/timewarp-contracts
- Source checkout: /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-contracts/master (branch master)
- Host task: 024 (kanban/to-do/024-repository-review-of-timewarp-contracts)

## Snapshot identity

- Reviewed revision: c7ae2f1697b37ceb6bdb27d3e2391295b37bc033
- Local change identity: e69de29bb2d1d6434b8b29ae775ad8c2e48c5391
- Excluded host folder: kanban/to-do/024-repository-review-of-timewarp-contracts
- Host checkout (not the reviewed snapshot): /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-contracts/task-024-repository-review-of-timewarp-contracts at 50104e56b838a904d6c92a08846a4f8bf3fdb44d

Identity and changed paths are the Flow 253 identity and per-path commands, run in the source
checkout with `<sha>` = the reviewed revision and `<host>` = the excluded host folder.

## Changed paths

- none

## What is in the snapshot

- 67 tracked files outside `kanban/`. The three boundaries below cover all of them.
- No uncommitted or untracked files. The local change identity is the hash of empty input.
- The source checkout's `HEAD` is `50104e5`, one commit after the reviewed revision. That commit
  adds only this host's `task.md`, which is in the excluded host folder.
- `kanban/` is not a boundary. It is read as history (`ganda why`), not reviewed.

## Boundaries

Paths are relative to the source checkout. Order is risk order, and it is the unit order for the
`boundary-review` phase.

| # | Slug | Paths | Files | Why this rank |
|---|------|-------|-------|---------------|
| 1 | `core` | `source/**`, `tests/**` | 29 | The published package and the only code with outside consumers. Its tests are in the same boundary, so one reviewer judges the contract and its coverage together. |
| 2 | `dev-cli` | `tools/dev-cli/**`, `.github/workflows/workflow.yml`, `.tools/timewarp/dev-cli/dev.jsonc` | 13 | Builds, packs, gates, and publishes the package. No tests cover it. |
| 3 | `repo` | root files (`.editorconfig`, `.envrc`, `.gitignore`, `BannedSymbols.txt`, `Directory.Build.props`, `Directory.Packages.props`, `global.json`, `glossary.md`, `readme.md`, `timewarp-contracts.slnx`), `msbuild/**`, `.githooks/**`, `.tools/timewarp/ganda/**`, `.vscode/**`, `assets/**`, `documentation/**`, `skills/**` | 25 | Shared build settings, analyzer policy, and documentation. |

`x` is reserved for findings that span boundaries.

Neighbours a reviewer may read, read-only:

- `core`: `Directory.Build.props`, `Directory.Packages.props`, and consumer code in the sibling
  `timewarp-nuru`, `timewarp-architecture`, and `Roslynk` checkouts that uses the public types.
- `dev-cli`: `source/Directory.Build.props`, root props, and the compiled content of
  `TimeWarp.Nuru.DevCli` 4.0.0-beta.28 (`~/.nuget/packages/timewarp.nuru.devcli/4.0.0-beta.28/content/any/`).
- `repo`: every project file that imports a root file, and `source/timewarp-contracts/readme.md`
  for comparison with the root `readme.md`.

## Budgets

The limits in `state.md` stand as seeded. Three boundary reviews are planned out of the limit of 6.
The largest boundary has 29 files, under the limit of 40 per reviewer, so each review can read every
file. The unused boundary reviews allow a second reviewer on `core`, but none is planned.

Status: complete
