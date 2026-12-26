## Session

- Implementation: 01a2b370-927e-78e1-aeb2-f40d85515a5f (2026-12-27)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T17:42:36Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 79f7d2d0-9621-436f-aef3-daf72dfd236b, max-turns 80, artifacts verdict.json, disposition.md — 2026-12-26T17:43:59Z

## Goal (implementer restatement)

Fix the gaps in the remaining contract types and clear the test warnings

- **`SharedProblemDetails`.** Add `[JsonPropertyName]` for `type`, `title`, `status`, `detail` and `instance`, and a round-trip test with default `JsonSerializerOptions`. No org code hits the gap today.
- **Blank text.** Give `Description` the same setter as `Details`, `Group` and `Title`, and add a test. In the Design region of `operation-attribute.cs`, state one blank rule for all four. Also say that generators read the attribute as metadata, so each generator must apply the rule itself.
- **`OneOf`.** Keep the reference. In the Design region of `SharedProblemDetails`, give the reason: handlers return `OneOf<TSuccess, SharedProblemDetails>`, so this package carries `OneOf` for its consumers. Roslynk gets it only this way.
- **Test usings.** Move the file-level `using` lines in the test files to `global-usings.cs`.
- The build reports no TW0007 warning.

## Review

- Round 1: Done

## Notes

Task 026 already removed nine imports. Six remained across five test files. Confirmed the missing JSON names, the Description auto-property and the OneOf package reference before editing.

## Results

SharedProblemDetails now binds all five standard fields to their lowercase JSON names with default serializer options. OperationAttribute treats blank descriptions as absent and preserves nonblank text. New tests cover both behaviors. The Design notes explain how generators handle blank text and why consumers need the transitive OneOf reference. Moving the remaining test imports into global-usings.cs cleared TW0007.

### How to validate

- Smoke — Build the solution and run the contracts test project in CI.
- Expect — No TW0007 warnings. The five standard fields round-trip without entering Extensions. Blank descriptions clear the summary, and nonblank descriptions retain their spacing.
- `./bin/dev build` passed with zero warnings and zero errors after correcting two TWA0023 names in the new tests.

`./bin/dev --capabilities` lists no test files parameter. The following files compiled in the build and lack the `#if !JARIBU_MULTI` standalone guard.

- `tests/timewarp-contracts-tests/global-usings.cs` — project only, execution deferred to CI.
- `tests/timewarp-contracts-tests/operation-attribute-description-tests.cs` — project only, execution deferred to CI.
- `tests/timewarp-contracts-tests/operation-attribute-details-tests.cs` — project only, execution deferred to CI.
- `tests/timewarp-contracts-tests/operation-attribute-group-tests.cs` — project only, execution deferred to CI.
- `tests/timewarp-contracts-tests/operation-attribute-name-tests.cs` — project only, execution deferred to CI.
- `tests/timewarp-contracts-tests/operation-attribute-title-tests.cs` — project only, execution deferred to CI.
- `tests/timewarp-contracts-tests/shared-problem-details-tests.cs` — project only, execution deferred to CI.
- `tests/timewarp-contracts-tests/tool-hint-attribute-tests.cs` — project only, execution deferred to CI.

- `ganda repo audit --fix` passed with 45 checks passed, zero failures and four warnings (build-code-style, package-project-link, pull-request-id-token and written-paths).

### Review disposition

- Round 1, effort 1, roster general. Reviewed commit c4a981b700913dcca2af0bdc34420d4e715cabd3.
- Final counts: 0 open, 0 fixed, 1 wontfix (nit M1). Disposition: accepted-exceptions.
- M1: both readme files state the blank rule for `Details`, `Group` and `Title` but not for `Description`. Left as is because the card limits the change to what it names, and the Design region states the rule for all four.
- The restated goal matches the task. No misread.
- Files: `review/review-framework.md`, `review/round-1/merged.md`, `review/disposition.md`.
