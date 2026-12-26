## Session

- 2026-12-27 · Implementer in the task 031 claim.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:02:58Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 48bc16ff-0ec7-4689-9400-80fa9fbdeee5, max-turns 80, artifacts verdict.json — 2026-12-26T18:04:13Z

## Goal (implementer restatement)

- Build with a released SDK, pinned only in `global.json`.
- RR-dev-cli-09: CI builds the published package with a release candidate SDK.
- Check that each place still looks as described before changing it. The review read snapshot c7ae2f169.
- Make both edits in one change. Moving only `global.json` breaks CI.
- In `global.json`, set the version to `11.0.100` and `allowPrerelease` to false.
- In the `setup-dotnet` step of `workflow.yml`, use `global-json-file: global.json` and delete `dotnet-version` and `dotnet-quality`.
- Recheck the RC2 workaround at `tools/dev-cli/Directory.Build.props:17-19`. Delete it if self-install works without it.
- Done when the CI log shows a released 11.0 SDK.
- Change only what this card names. Stop before a release.

## Results

CI now installs the released .NET 11 SDK specified in `global.json`. The SDK baseline is 11.0.100 with prereleases disabled. The dev CLI published successfully without the RC2 XML documentation workaround, so the override was removed.

### How to validate

- Smoke — Run `dotnet --version` in the checkout. Expect a released 11.0 SDK. The existing `latestFeature` policy selected 11.0.101 locally.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed without the override. Two TWA0023 naming warnings appeared in unchanged dev.cs.
- `./bin/dev build` passed with zero warnings and zero errors.
- No production types or test files changed. No targeted test files apply.
- Smoke — Inspect the PR workflow's Setup .NET 11 log. Expect a released 11.0 SDK from global.json. Hosted confirmation awaits the host's PR step.
- `ganda repo audit --fix` passed 45 checks with no failures and four warnings covering build code style, the package project URL (404), PR OIDC permissions and an unmatched path.

### Review disposition

- Round 1, effort 1, roster `general` (Claude Code, claude-opus-5-6), reviewed commit c9e98c96b6b08a2714d57b91a0ca2661329fb502.
- Findings: 0 bug, 0 suggestion, 0 nit. Disposition: `clean`.
- The restated goal matches the task. The hosted CI log is still to be checked once the PR runs.
- Files: `review/review-framework.md` and `review/round-1/`.

## Review

- Round 1: Done
