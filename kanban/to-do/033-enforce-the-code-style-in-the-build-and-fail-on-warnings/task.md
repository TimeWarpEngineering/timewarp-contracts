# Enforce the code style in the build and fail on warnings

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 027
- 029
- 031

## Checklist

- [ ] **RR-repo-01:** The build does not enforce the code style, and no warning fails it.

## What to do

- Set `EnforceCodeStyleInBuild` and `TreatWarningsAsErrors` in the root `Directory.Build.props`.
- Build the solution, then `dev.cs`. The root file also reaches the dev CLI, which compiles DevCli source that nobody can edit
  here. Add only the `IDE` rules reported on that package source to `NoWarn` in `tools/dev-cli/Directory.Build.props`.
- Fix what the build reports on this repository's own code. How much that is stays unknown until a build is run.

**Why it needs task 027 and task 029:** their 17 known warnings would become errors. **Why it needs task 031:** the exceptions should be
measured with the SDK that CI uses.

**What this costs:** a DevCli update that adds a warning will stop CI until it is handled. Twelve sibling repositories already
work this way.

## Findings

### RR-repo-01

- **Where:** `Directory.Build.props:1-8`; the rules are in `.editorconfig:102-166` and `BannedSymbols.txt:2-3`
- **Fix:** Fix RR-core-07 and RR-dev-cli-12, then set both properties in the root `Directory.Build.props`. Of the sibling
  checkouts, 12 set both and 5 more set only `TreatWarningsAsErrors`. How many `IDE` diagnostics would
  appear here is unknown. One build with `EnforceCodeStyleInBuild` set would answer that.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot c7ae2f169.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T9 of the repository review in task 024. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
