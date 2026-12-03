# [Operation] carries the long description, so hosts need no XML doc comments

## Description

### Summary

Add one named property to `OperationAttribute` for the longer description of an operation, and
carry it on `OperationDescriptor` beside `Description`.

### Why

> Decision, Steven 2026-12-02: in C#, a comment is allowed only inside a file's Purpose,
> Design or Open Questions region. The rule is absolute. `///` XML doc comments are not an
> exception, in packed libraries or anywhere else. Text that a tool consumes (OpenAPI, CLI
> help, MCP tool lists) lives in an attribute, so there is one source of truth. Steven:
> "We don't want two sources of truth, we only want one." "yes make it absolute".
> The reader we optimize for is an agent that has the source. Purpose and Design say what a
> file is for and why it is the way it is. A comment beside a line is checked by nothing and
> can only match the code or be wrong.


Today `OperationAttribute.Description` is the one-line summary. The longer text that OpenAPI
calls the description has no place on the attribute, so timewarp-architecture's endpoint
generator reads it from `///` on the request class. That makes two sources for one operation's
text, and the generator needs a workaround to read XML docs from a referenced assembly. An
attribute value is on the type for a generator and for reflection, so HTTP, CLI and MCP hosts
all read the same string.

### What

- Add a nullable string property for the long description. Suggested name: `Details`. Null or
  whitespace means none, the same blank rule `Group` and `Title` use.
- Keep `Description` as the summary. Do not rename it.
- Copy the new value onto `OperationDescriptor` wherever `Description` and `Title` are copied.
- State in the Design region how the two map: `Description` is the summary hosts list, the new
  property is the long text (OpenAPI `description`, MCP tool description body, CLI long help).
- A multi-line value is a C# raw string literal. State how hosts treat line breaks.

## Goal (implementer restatement)

`[Operation]` needs one string for the long description, so HTTP, CLI, and MCP read that text from the attribute instead of from XML documentation on the request. `Description` stays the short summary hosts list. A new nullable `Details` property holds the long text. Null or whitespace means there is no long text, the same blank rule `Group` and `Title` already use. `OperationDescriptor` gets that value in every place this library copies `Description` and `Title`. The Design region says `Description` is the summary and `Details` is the OpenAPI description, the MCP tool description body, and CLI long help. A multi-line value is a C# raw string literal, and hosts keep the line breaks left in that literal instead of joining the lines. Tests cover a set value, a blank value, and an omitted value.

## Checklist

- [x] `OperationAttribute` has the new property with the blank rule
- [x] `OperationDescriptor` carries it
- [x] The Design region states the summary / long-description mapping
- [x] Tests cover set, blank, and unset

## Session

- Created: b4084b5f-e70f-48de-a646-6fb19da165f7 (2026-12-02)
- Implementation: implementer walk (2026-12-03). `Details` on `OperationAttribute` and `OperationDescriptor`. Package version `2.0.0-beta.36` because `2.0.0-beta.35` is already published.
- Audit fix: `ganda repo audit --fix` bumped dev and test pins in `Directory.Packages.props` (Nuru and Nuru.DevCli beta.19, Amuru and Amuru.Tools beta.12, Terminal beta.5, SourceGenerators beta.18, Jaribu.TestingPlatform beta.20). Build and the affected classes passed again.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-03T12:21:12Z
- Review oracle: claude (claude-opus-5-5), effort 2, roster general, turn cap 120, 1 round, disposition accepted-exceptions — 2026-12-03
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 0772e42e-1420-472f-aaf5-9ecee869d14c, max-turns 120, artifacts general.md, merged.md, disposition.md — 2026-12-03T12:22:45Z

## Results

`OperationAttribute.Details` is the long description of an operation, and `OperationDescriptor` carries that same value beside `Description`. Null or whitespace means there is no long text, the same blank rule as `Group` and `Title`. `Description` stays the one-line summary hosts list. A multi-line value is a C# raw string literal, and hosts keep the line breaks left in that literal for the OpenAPI description, the MCP tool description body, and CLI long help. The package version is `2.0.0-beta.36`, one prerelease above the published `2.0.0-beta.35`. `ganda repo audit --fix` also brought the dev and test package pins current.

### Gates

- `./bin/dev build` — passed, 0 warnings, 0 errors. Re-run after the pin bump: passed, 0 warnings, 0 errors.
- `dotnet run --file tests/timewarp-contracts-tests/operation-attribute-details-tests.cs` — not a standalone runfile (no `#if !JARIBU_MULTI` guard). File-based compile failed with CS0246 because the file belongs to the test project. CI runs the suite. Class execution: `dotnet tests/timewarp-contracts-tests/bin/Release/net11.0/timewarp-contracts-tests.dll --filter-class Details_Given_` passed, 7 succeeded, 0 failed (this file and `operation-catalog-details-tests.cs`). Repeated after the Jaribu.TestingPlatform bump to beta.20: passed, 7 succeeded.
- `dotnet run --file tests/timewarp-contracts-tests/operation-catalog-details-tests.cs` — not a standalone runfile (no `#if !JARIBU_MULTI` guard). File-based compile failed with CS0246. Covered by the `Details_Given_` class run above: passed.
- `dotnet run --file tests/timewarp-contracts-tests/operation-catalog-group-tests.cs` — not a standalone runfile (no `#if !JARIBU_MULTI` guard). File-based compile failed with CS0246. Class execution: `dotnet tests/timewarp-contracts-tests/bin/Release/net11.0/timewarp-contracts-tests.dll --filter-class Group_Given_` passed, 7 succeeded, 0 failed. Repeated after the Jaribu pin bump: passed, 7 succeeded.
- `dotnet run --file tests/timewarp-contracts-tests/operation-catalog-tool-hint-tests.cs` — not a standalone runfile (no `#if !JARIBU_MULTI` guard). File-based compile failed with CS0246. Class execution: `dotnet tests/timewarp-contracts-tests/bin/Release/net11.0/timewarp-contracts-tests.dll --filter-class ToolHints_Given_` passed, 4 succeeded, 0 failed. Repeated after the Jaribu pin bump: passed, 4 succeeded.
- `./bin/dev check-version` — source `2.0.0-beta.36`, NuGet latest `2.0.0-beta.35`, safe to release.
- `ganda repo audit` — the commit attest failed `package-pin-currency` (seven dev and test pins behind). `ganda repo audit --fix` bumped them. Re-run: pass, 43 passed, 0 failed, 0 warnings.

### Review disposition

- Rounds: 1. Effort 2, roster `general`.
- Final counts: bug 0, suggestion 0, nit 1 (wontfix). Open 0.
- Disposition: `accepted-exceptions`. M1 (nit) is wontfix. The new `Details` members keep `///` summaries to match every other member in both files. The task's What list does not ask for XML docs to be removed, so that is left to the repo-wide `///` removal.
- No misread: the implementer restatement matches the task.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

### How to validate

Smoke: `./bin/dev build`, then `dotnet tests/timewarp-contracts-tests/bin/Release/net11.0/timewarp-contracts-tests.dll --filter-class Details_Given_`.

Expect: the build has 0 warnings and 0 errors. The class run passes 7 tests: a set `Details` value stays, a blank or omitted value is null, a raw string keeps its line break, and the catalog copies that value beside `Description` and omits it from JSON when it is null. `./bin/dev check-version` reports source `2.0.0-beta.36` ahead of NuGet `2.0.0-beta.35`.

## Review

- Round 1: Done

## Notes

- timewarp-architecture task 562-002 reads the new property once a version with it is released.
- TimeWarp.Nuru's generator also reads `[Operation]`. Using the new property there is that
  repo's choice and is not part of this task.
