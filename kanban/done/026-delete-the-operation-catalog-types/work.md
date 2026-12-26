## Goal (implementer restatement)

- Delete the eight operation catalog types. RR-core-01 found no producer and no consumer.
- Check that each place still looks as described and search the org checkouts for the eight names again first.
- First move the kind rule and the member rule into the Design region of `operation-attribute.cs`. Test `IIdempotentCommand` before `ICommand`.
- Delete `operation-catalog.cs`, `operation-descriptor.cs`, `operation-member.cs`, `operation-kind.cs`, `operation-bindings.cs`, `http-operation-binding.cs`, `cli-operation-binding.cs`, `mcp-operation-binding.cs`, and `type-stem-identifier-attribute.cs`.
- Delete the three `operation-catalog-*-tests.cs` files.
- Remove the descriptor and catalog mentions from the Design regions of `operation-attribute.cs`, `destructive-attribute.cs` and `open-world-attribute.cs`.
- In both readmes, remove the Catalog section and the catalog columns.
- Keep the Kind and Member derivation sections of the package readme, with a column heading that does not name `OperationKind`.
- No source, test, or readme names a deleted type.
- Change only what this card names. Stop before a release.

## Session

- Task 026 implementation in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T17:34:25Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 56489c2e-0ed1-41dd-a556-1eeea5165640, max-turns 120, artifacts verdict.json — 2026-12-26T17:36:06Z

## Review

- Round 1: Done

## Notes

The org checkout search found no active C# producer or consumer. Nuru mentions the CLI binding in comments, Jenzi includes video stills, and analyzers use Roslyn's unrelated operation kind. Other repositories have their own internal type stem attributes. The only local uses of the marker were in the deleted descriptor and bindings.

## Results

Removed the eight unused public catalog types, their internal marker and three catalog test files from the prerelease package and its tests. Preserved the mediator kind precedence and member derivation rules in the operation attribute and package documentation. Both readmes now describe the remaining contracts directly.

### Review disposition

- Round 1, effort 2, roster `general`. Reviewed commit ea7a30fb66df7ed29772fe036973b02acef82eac.
- Disposition: `clean`. Findings: 0 bug, 0 suggestion, 0 nit.
- The restated goal matches the task. No misread.
- The review repeated the search of the org master checkouts and found no code that uses the eight types.
- Follow-up in other repositories, outside this card: prose still names the deleted types. The `tw-web-api-contracts` skill (`references/neutral-operations.md:57,70` in timewarp-architecture and timewarp-dev-tools-app) tells hosts how to fill `OperationCatalog`. Nuru names `CliOperationBinding` in `neutral-contracts.md:101`, `nuru-cli-binding-attribute.cs:6` and `operation-endpoint-extractor.cs:18`. The package page in timewarp-software also names deleted types.
- Files: `review/review-framework.md` and `review/round-1/`, written by the host.

### How to validate

- Smoke — Run `./bin/dev build`. Expect the package and test assembly to compile. Passed with zero errors and six TW0007 warnings in the surviving tests.
- Smoke — Search `source/`, `tests/` and both readmes for the nine deleted type names. Expect no matches. Passed. Check that the package readme still lists the idempotent interfaces before the command interfaces and retains the member table. Passed.
- The remaining tests under `tests/timewarp-contracts-tests/` lack the `#if !JARIBU_MULTI` guard. CI runs them as part of the test project.
- `operation-attribute-details-tests.cs` — CI only. Expect details normalization to pass.
- `operation-attribute-group-tests.cs` — CI only. Expect group normalization to pass.
- `operation-attribute-name-tests.cs` — CI only. Expect name validation to pass.
- `operation-attribute-title-tests.cs` — CI only. Expect title normalization to pass.
- `tool-hint-attribute-tests.cs` — CI only. Expect omitted and explicit hints to remain distinct.
- `ganda repo audit --fix` — 45 passed, zero failed. Four warnings covered build code style, a package project URL returning 404, workflow OIDC scope and one unmatched written path. The audit updated BannedSymbols.txt and lowered the suppression baseline from 39 to 37. The claim's existing CLI props change removes IL2026 and IL3050 and pins net11.0. It is included unchanged to match the audited baseline.
