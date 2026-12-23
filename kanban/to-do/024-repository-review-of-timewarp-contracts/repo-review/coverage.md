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
