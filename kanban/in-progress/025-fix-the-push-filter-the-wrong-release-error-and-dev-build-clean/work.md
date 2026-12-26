## Goal (implementer restatement)

Fix the push filter, the wrong release error, and `dev build --clean`.

- RR-dev-cli-03. Replace the push paths list with `paths-ignore: ['kanban/**']`. A merge that changes only `readme.md` gets a CI run, and a kanban-only merge does not.
- RR-dev-cli-01. Pass `CheckVersionAbort.FormatAbortReason(checkVersionHandler.LastCheckVersionOutcome, checkVersionHandler.GitHubPackageFeedUnreadableException)` to `AbortPipeline`. A failed nuget.org lookup is reported as a lookup failure.
- RR-dev-cli-02. Delete the option from `build-command.cs`. It cleans Debug and then builds Release. `dev clean` does the full job.
- Check that each place still looks as described before changing it. Change only what this card names. Stop before a release.

## Session

- Implementation by Codex in the task 025 claim on 2026-12-27. Confirmed all three findings before editing.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T17:35:15Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 881dc381-f14b-460a-b9c6-d48cd68c6645, max-turns 80, artifacts verdict.json — 2026-12-26T17:36:49Z

## Results

Push CI now skips only kanban-only changes on master and main, so documentation merges get the CI run required by release. The release workflow reports the actual version-check failure, including nuget.org lookup failures. The build command drops `--clean` and `-c` because they cleaned Debug before building Release. Use `dev clean` for a full clean.

### How to validate

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` succeeded with two existing TWA0023 warnings.
- `./bin/dev build` passed in Release with 15 TW0007 warnings in existing tests and zero errors.
- No test files changed or referenced BuildCommand, WorkflowCommand or CheckVersionAbort.
- Smoke check with `./bin/dev build --help` and `./bin/dev clean --help`. Expect only `--quiet,-q` on build and a standalone clean command. Both passed.
- Smoke check with PyYAML and fnmatch against the push filter. Expect README-only and mixed pushes to match and kanban-only pushes to be skipped. All three passed locally.
- Inspect the release abort call and the pinned DevCli 4.0.0-beta.28 formatter. Verified that NuGetOrgLookupFailed maps to “nuget.org lookup failed” and AlreadyReleased retains “version already released”. No release was run.
- `ganda repo audit --fix` passed with 45 checks, zero failures and four warnings (build code style, project URL 404, PR OIDC permissions and written paths). The audit lowered the suppression baseline to 37, matching the dev-cli props already present at claim startup, and updated the Amuru skill reference.

### Review disposition

- Round 1, effort 1, roster `general`, reviewed commit 6b98cf0. Disposition: `clean`.
- Findings: 0 bug, 0 suggestion, 0 nit. None open, none wontfix.
- The restatement matches the task. The `tools/dev-cli/Directory.Build.props` change is the current ganda dev-cli template text, not a hand edit outside the card.
- Review files: `review/review-framework.md` and `review/round-1/`.

## Review

- Round 1: Done
