# Split `workflow.yml` into a CI job and a release job

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [ ] **RR-dev-cli-10:** Constructed: every CI run can request a publishing token.
- [ ] **RR-dev-cli-11:** `workflow.yml` repeats the release condition and warns on every release.

## What to do

| Job | Runs for | Permissions |
|-----|----------|-------------|
| `ci` | pull requests, pushes, and dispatch with `mode=merge` | `contents: read` |
| `release` | published releases, and dispatch with `mode=release` or `mode=probe` | `contents: read`, `actions: read`, `id-token: write` |

- Keep the job name `ci`, in case branch protection names it. That setting was not read.
- Keep the break-glass confirmation as the first step of the release job.
- Pass the key as `NUGET_API_KEY` in the step's `env`, not as an argument. The push step already reads that variable.
- Leave the coverage step as ganda's policy wrote it, in the `ci` job.
- The release pipeline from task 034 needs `packages: read` if it queries GitHub Packages. The `workflow-packages-read` audit check
  says whether this repository does.

**Check on nuget.org:** the trusted-publishing policy was not read. If it names a GitHub environment, the release job must use
it. Run the probe after the merge.

## Findings

### RR-dev-cli-10

- **Where:** `.github/workflows/workflow.yml:48-51`
- **Fix:** Split the workflow into a build job without the permission and a release job with it.

### RR-dev-cli-11

- **Where:** `.github/workflows/workflow.yml:72`, `:87-95`, `:98-104`, `:108`
- **Fix:** Set `NUGET_API_KEY` in the step's `env`, which `PushPackagesAsync` already reads
  (`workflow-release-steps.cs:220`), and pass the dispatch mode through. One command line remains, and the key is no
  longer a process argument. Limit the coverage upload to runs that tested. If RR-dev-cli-10 is accepted, the
  split removes most of the repeated conditions.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot c7ae2f169.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T8 of the repository review in task 024. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
