# Fix the push filter, the wrong release error, and `dev build --clean`

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [ ] **RR-dev-cli-03:** The push filter skips CI on merges that `dev release` needs a run for.
- [ ] **RR-dev-cli-01:** Every check-version failure aborts with "version already released".
- [ ] **RR-dev-cli-02:** `dev build --clean` cleans Debug, then builds Release.

## What to do

- **Push filter.** In `.github/workflows/workflow.yml:11-20`, replace the `paths` list with
  `paths-ignore: ['kanban/**']`. `dev release` skips only kanban commits, so any other merge needs a CI run.
  The cost is one CI run for a merge that changes only documentation.
- **Release error.** In `workflow-release-command.cs:128-132`, pass `CheckVersionAbort.FormatAbortReason(...)` to
  `AbortPipeline` in place of the fixed "version already released" text. The pinned DevCli already has it. task 034 later deletes
  this code, but the fix is one line and task 034 has to wait.
- **`--clean`.** Delete the option from `build-command.cs`. It cleans Debug and then builds Release. ganda made the same
  choice for its template, and `dev clean` does the full job.

**Done when:** a merge that changes only `readme.md` gets a CI run, and a kanban-only merge does not. A failed nuget.org
lookup is reported as a lookup failure.

## Findings

### RR-dev-cli-03

- **Where:** `.github/workflows/workflow.yml:11-20`
- **Fix:** Replace the `paths` list with `paths-ignore: ['kanban/**']`. That matches the comment and the only
  prefix `dev release` exempts, and there is no list left to maintain. The cost is one CI run for a merge that
  changes only documentation.

### RR-dev-cli-01

- **Where:** `tools/dev-cli/endpoints/workflow-release-command.cs:128-132`
- **Fix:** Pass `CheckVersionAbort.FormatAbortReason(checkVersionHandler.LastCheckVersionOutcome,
  checkVersionHandler.GitHubPackageFeedUnreadableException)` to `AbortPipeline`. Nuru, state, terminal, and
  multiavatar already do.

### RR-dev-cli-02

- **Where:** `tools/dev-cli/endpoints/build-command.cs:65-68`; the Release build is at `:76-80`
- **Fix:** Add `.WithConfiguration("Release")` to the clean. Deleting the option also works, because `dev clean`
  does the full job.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot c7ae2f169.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T1 of the repository review in task 024. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
