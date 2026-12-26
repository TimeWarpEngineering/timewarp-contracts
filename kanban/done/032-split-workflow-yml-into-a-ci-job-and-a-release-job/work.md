## Session

- 2026-12-27, implementer-codex, task 032, uncapped.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:06:32Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session a0ff10c4-6e55-4df4-ba62-c1fb52e24370, max-turns 80, artifacts verdict.json — 2026-12-26T18:07:53Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T18:10:19Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T18:12:36Z
- Conflict: verify found origin/master (7efac0d74) conflicting in .github/workflows/workflow.yml; implement merges that commit and resolves (try 1 of 2) — 2026-12-26T18:10:23Z

## Goal (implementer restatement)

- Split `workflow.yml` into a CI job and a release job.
- RR-dev-cli-10 – Fix every CI run being able to request a publishing token.
- RR-dev-cli-11 – Remove the repeated release condition and coverage warning on every release.
- Keep the job name `ci` for pull requests, pushes, and dispatch with `mode=merge`, with `contents: read`.
- Run `release` for published releases and dispatch with `mode=release` or `mode=probe`, with `contents: read`, `actions: read`, `id-token: write`.
- Keep the break-glass confirmation as the first step of the release job.
- Pass the key as `NUGET_API_KEY` in the step's `env` and pass the dispatch mode through.
- Leave the coverage step as ganda's policy wrote it, in the `ci` job.
- Check `workflow-packages-read` for GitHub Packages access.
- Check whether the nuget.org trusted-publishing policy names a GitHub environment. Run the probe after the merge.
- Check each place against the review snapshot before changing it. Change only what this card names. Stop before a release.
- M1 – Use `global-json-file: global.json` in both Setup .NET 11 steps and preserve task 031’s released SDK selection.
- Resolve the workflow conflict with origin/master (7efac0d74) so both changes stand and run the checks covering the workflow.

## Review

- Round 1: Blocked — open M1
- Round 2: Done
## Notes

- Confirmed the shared job permissions, repeated conditions and unconditional successful-run coverage upload. PushPackagesAsync already reads NUGET_API_KEY.
- The nuget.org policy page redirected to sign-in. GitHub lists zero repository environments and release run 50873994754 succeeded with the existing workflow. Preserve the existing environment selection and verify with the post-merge probe.

## Results

Split CI and release so pull requests, pushes and merge dispatches have only read access to contents. The release job checks manual confirmation before checkout or login, keeps probes separate from promotion, and supplies the temporary NuGet key only through the promotion step's environment. Coverage and package uploads stay in CI. Both jobs install the released .NET SDK specified by global.json.

### How to validate
- Merge fix for 7efac0d74 – `./bin/dev build` passed with zero warnings and errors. No test files changed or were named. PyYAML confirmed both SDK steps match master, CI retains coverage and read-only permissions, and release checks confirmation first and has no upload steps. The workflow matches the previously linted task version.
- Merge fix audit – `ganda repo audit --fix` passed 46 checks with zero failures and the same three warnings.

- M1 fix pass – `dotnet --version` selected 11.0.101 and `./bin/dev build` passed with zero warnings and errors. No test files changed or were named in M1.
- PyYAML verified exactly one setup-dotnet step per job with only `global-json-file: global.json`. The SDK file matches origin/master byte for byte. The host opens the PR later. Check its ci setup log for a released 11.0 SDK.
- `ganda repo audit --fix` passed 46 checks with zero failures and the same three warnings as the initial run.

Initial implementation checks

- `./bin/dev build` passed with zero warnings and errors. No test files or executable C# changed. The dev CLI comment now describes the key source and `dotnet run --file tools/dev-cli/dev.cs -- self-install` succeeded.
- `actionlint .github/workflows/workflow.yml` passed with v1.7.12. A local PyYAML check verified both permission sets, unchanged coverage configuration and seven routing cases.
- Smoke by inspecting a PR, push or merge dispatch. Expect only ci to run, with no OIDC login. In the local condition checks, published releases and confirmed release dispatches reached promotion, while missing confirmation stopped at step one.
- After merge, dispatch workflow.yml with mode=probe. Expect only release to run, with successful NuGet login and no promotion or uploads. No live release or probe was started here.
- `ganda repo audit --fix` passed 46 checks with zero failures. workflow-packages-read confirmed the default nuget.org feed needs no packages permission. Three advisories cover build code style, the project URL returning 404 and an unmatched _Imports.cs editorconfig pattern.

### Review disposition

- Round 1, effort 1, roster `general`, reviewed commit f0cf3c719c65c27560d6f3442de823d3401aa285.
- Findings: 1 bug open (M1), 0 suggestion, 0 nit. M1 addressed in the fix pass by copying the SDK settings from origin/master and updating both jobs without merging.
- M1: the branch merges with current master without a conflict, but the `ci` job keeps `dotnet-version: '11.0.x'` with `dotnet-quality: preview`, which undoes task 031 there. Only the `release` job gets `global-json-file: global.json`.
- The restated goal matches the task.
- Round 2, effort 2, roster `general`, reviewed commit 5554b696cb47a116fa8fda6f7d49cc57ed79c1f2, delta since round 1.
- Round 2 findings: M1 fixed, no new findings. Both jobs use only `global-json-file: global.json`, and the branch merges with origin/master (8e4b68b) without a conflict or a change to `workflow.yml`.
- Final counts: 1 bug fixed, 0 open, 0 wontfix. Disposition: clean after 2 rounds.
- Files: `review/review-framework.md`, `review/round-1/` and `review/round-2/`.
