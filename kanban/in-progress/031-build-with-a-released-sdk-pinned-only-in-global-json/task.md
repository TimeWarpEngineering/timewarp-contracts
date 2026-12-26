# Build with a released SDK, pinned only in `global.json`

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [x] **RR-dev-cli-09:** CI builds the published package with a release candidate SDK.

## What to do

Make both edits in one change. Moving only `global.json` breaks CI.

- In `global.json`, set the version to `11.0.100` and `allowPrerelease` to false.
- In the `setup-dotnet` step of `workflow.yml`, use `global-json-file: global.json` and delete `dotnet-version` and
  `dotnet-quality`.
- Recheck the RC2 workaround at `tools/dev-cli/Directory.Build.props:17-19`. Delete it if self-install works without it.

**Done when:** the CI log shows a released 11.0 SDK.

## Findings

### RR-dev-cli-09

- **Where:** `.github/workflows/workflow.yml:59-63`
- **Fix:** Use `global-json-file: global.json` in this step and delete the two version inputs. Move `global.json` to a
  released SDK in the same change. That file belongs to the `repo` boundary.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot c7ae2f169.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T7 of the repository review in task 024. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
