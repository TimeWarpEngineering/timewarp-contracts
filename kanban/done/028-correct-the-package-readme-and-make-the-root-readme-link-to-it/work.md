## Session

- Implementation by Codex on 2026-12-27 in the task 028 claim.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T17:42:53Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 5b4585b8-a928-42c9-9ad7-de0e66fde3a5, max-turns 80, artifacts verdict.json — 2026-12-26T17:44:16Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T17:45:36Z

## Goal (implementer restatement)

Correct the package readme and make the root readme link to it.

- RR-core-03. In `source/timewarp-contracts/readme.md`, delete lines 71-74. Nuru removed the attributes they warn about.
- Correct lines 35-37. Only the timewarp-architecture generators need a named `[Operation]`. Nuru reads the hints on any endpoint class.
- RR-core-08. Remove the Mediator version from both readmes and keep the package names.
- Delete the outdated comment at `source/Directory.Build.props:7`.
- RR-repo-05. In the root `readme.md`, delete lines 21-64 and link to the package readme.
- Keep the introduction, the folders, and the commands.
- Add how to get `bin/dev` with `dotnet run --file tools/dev-cli/dev.cs -- self-install`.
- Nuru shows `Details` in CLI help and in MCP tool descriptions. The OpenAPI-only change does not apply.
- Check that each place still looks as described before changing it. Change only what this card names. Stop before a release.

## Spec corrections

- Original line from RR-core-03 in What to do — “only the timewarp-architecture generators need a named `[Operation]`.”
- M1 narrows that requirement to the contracts and endpoint generators. The `[ContractState]` generator reads `[Destructive]` without checking the operation name.

## Review

- Round 1: Blocked — open M1
- Round 2: Done
## Notes

Task 026 is done. Checked both readmes and the package metadata in this claim against the findings. The project packs the readme from its source directory.

## Results

The root readme now links to the packed package guide and shows how to install `bin/dev`. The guide explains that the contracts and endpoint generators in timewarp-architecture require a named operation and how Nuru reads hints on any endpoint class. Removed the obsolete Nuru ambiguity warning, copied Mediator versions, and stale package version comment.

### How to validate

- Smoke — Follow the package link from the root readme and read Tool hints, then check the setup commands in the root.
- Expect — The link opens the packed guide. The contracts and endpoint generators require a nonblank operation name for the hints. Nuru reads them on any endpoint class. The root retains the source and test folders and lists self-install before build and test.
- `./bin/dev build` passed with six TW0007 warnings in unchanged tests and zero errors.
- README smoke check passed using Python to resolve the link and verify the hint wording, version removal, and setup commands. No production or test code changed and M1 named no test files, so the fix pass reused the original build result.
- `ganda repo audit --fix` passed with 45 checks passed, zero failures and four warnings on the M1 fix pass. The report flagged build style, the project URL (404), OIDC scope, and written paths.

### Review

- Round 1, effort 1, roster `general`: 1 suggestion open (M1), 0 bugs, 0 nits. Fixed in the documentation pass for M1.
- M1: `source/timewarp-contracts/readme.md:35-36` previously said every timewarp-architecture generator needs a named `[Operation]`. The `[ContractState]` generator reads `[Destructive]` without it.
- Round 2, effort 1, roster `general`: M1 fixed, no new findings. Final count: 0 open, 1 suggestion fixed, 0 wontfix.
- Disposition: clean.
- Records are in `review/review-framework.md`, `review/round-1/`, and `review/round-2/`.
