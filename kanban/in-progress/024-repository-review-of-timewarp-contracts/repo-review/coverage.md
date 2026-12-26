# Coverage

One row per area. Each boundary unit adds its own rows. A boundary with no row here has not been reviewed yet.

| Area | Boundary | Status | Reason |
|------|----------|--------|--------|
| `source/**` | `core` | examined | read all 18 files |
| `tests/**` | `core` | examined | read all 11 files; the tests were not run |
| Consumer code in `timewarp-nuru`, `timewarp-architecture`, and `Roslynk` (outside the snapshot) | `core` | sampled | text search of local checkouts, then read only the files that use this package's types |
| `tools/dev-cli/**` | `dev-cli` | examined | read all 11 files; whether each entry in the `NoWarn` list is still needed is unverified |
| `.github/workflows/workflow.yml` | `dev-cli` | examined | read in full, with the logs of three recorded runs |
| `.tools/timewarp/dev-cli/dev.jsonc` | `dev-cli` | examined | read in full |
| `TimeWarp.Nuru.DevCli` 4.0.0-beta.28 compiled content (outside the snapshot) | `dev-cli` | sampled | read only the files this boundary calls or that define its release rules |
| Dev CLIs and workflows of sibling repositories (outside the snapshot) | `dev-cli` | sampled | text search of local checkouts, and a full diff of the `timewarp-dev-tools` release files |
| Root files (`.editorconfig`, `.envrc`, `.gitignore`, `BannedSymbols.txt`, `Directory.Build.props`, `Directory.Packages.props`, `global.json`, `glossary.md`, `readme.md`, `timewarp-contracts.slnx`) | `repo` | examined | read all 10 files; whether the code complies with the style rules is unverified, because that takes a build |
| `msbuild/**`, `.githooks/**`, `.tools/timewarp/ganda/**`, `.vscode/**` | `repo` | examined | read all 10 files; the hooks and `repository.props` were also compared with ganda's templates |
| `assets/**` | `repo` | sampled | the two SVG files were only searched for scripts and links; `logo.png` was checked for format and compared with ganda's template |
| `documentation/**`, `skills/**` | `repo` | examined | each holds only an empty `.gitkeep` |
| ganda templates and audit checks, and root files of sibling repositories (outside the snapshot) | `repo` | sampled | read only the checks and templates that govern this boundary, plus text searches of local checkouts |
| Cross-boundary checks in Nuru's operation extractor, ganda's workflow template and audit checks, sibling dev CLI settings, and the `setup-dotnet` v4 source (outside the snapshot) | `x` | sampled | read only the parts that decide whether a proposed fix works; consumer claims rest on text searches of 33 local checkouts |

Challenge round 1 re-read the cited locations for the 26 open findings and the neighbour files named by the five corrected fixes. No area row changed.

Challenge round 2 re-read the cited locations for RR-core-05 and RR-dev-cli-04. Disposition re-read parts of `timewarp-nuru` and `timewarp-ganda` (outside the snapshot) to see which fixes changed there. No area row changed.

Recommendations read more of `timewarp-nuru` and `timewarp-ganda` (outside the snapshot): the shared release pipeline, and the templates and audit checks the tasks touch. No area row changed.

- Coverage: complete
