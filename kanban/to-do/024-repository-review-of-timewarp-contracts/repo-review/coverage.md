# Coverage

One row per area. Each boundary unit adds its own rows. A boundary with no row here has not been reviewed yet.

| Area | Boundary | Status | Reason |
|------|----------|--------|--------|
| `source/**` | `core` | examined | read all 18 files |
| `tests/**` | `core` | examined | read all 11 files; the tests were not run |
| Consumer code in `timewarp-nuru`, `timewarp-architecture`, and `Roslynk` (outside the snapshot) | `core` | sampled | text search of local checkouts, then read only the files that use this package's types |
