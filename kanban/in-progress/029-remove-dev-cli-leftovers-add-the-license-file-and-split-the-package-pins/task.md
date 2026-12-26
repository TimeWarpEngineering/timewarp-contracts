# Remove dev CLI leftovers, add the license file, and split the package pins

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [x] **RR-dev-cli-07:** `verify-samples` reports success and checks nothing.
- [x] **RR-dev-cli-08:** `tools/dev-cli/source/Directory.Build.props` applies to nothing.
- [x] **RR-dev-cli-12:** `dev.cs` causes two TWA0023 warnings in every CI run.
- [x] **RR-repo-04:** The public repository has no license file.
- [x] **RR-repo-06:** All 13 package pins are on one line.

## What to do

- **`verify-samples`.** Set `dev-cli-capabilities.require-verify-samples = false` under `[ganda.audit]` in `.editorconfig`,
  with a reason and the task ID. This repository has no such section yet. Then delete `verify-samples-command.cs`.
- **Unused props file.** Delete `tools/dev-cli/source/Directory.Build.props` and its folder.
- **`dev.cs:15-16`.** Rename the two lambda parameters to `nuruTelemetryOptions` and `serviceCollection`.
- **License.** Add a root `license` file with the Unlicense text.
- **Package pins.** Put each `PackageVersion` in `Directory.Packages.props` on its own line, and drop the asset settings from
  the `BannedApiAnalyzers` pin. Split `Directory.Build.props:8` the same way.

**Done when:** a CI run shows no TWA0023 warning, and the audit passes without `verify-samples`.

## Findings

### RR-dev-cli-07

- **Where:** `tools/dev-cli/endpoints/verify-samples-command.cs:22-27`
- **Fix:** In timewarp-ganda, require the command only when a repository has `samples/`, and stop scaffolding the
  stub. Then delete this file. Until then, make the command print "No samples in this repository", and fail if a
  `samples/` folder exists.

### RR-dev-cli-08

- **Where:** `tools/dev-cli/source/Directory.Build.props:1-20`
- **Fix:** Delete the file and its folder.

### RR-dev-cli-12

- **Where:** `tools/dev-cli/dev.cs:15` and `:16`
- **Fix:** Rename the lambda parameters to `nuruTelemetryOptions` and `serviceCollection`.

### RR-repo-04

- **Where:** repository root; the license is declared only at `source/Directory.Build.props:20`
- **Fix:** Add a root `license` file with the Unlicense text. 21 sibling checkouts have a license file.

### RR-repo-06

- **Where:** `Directory.Packages.props:7`; `Directory.Build.props:8` has the same problem
- **Fix:** Put each `PackageVersion` on its own line. Also drop the asset settings from the `BannedApiAnalyzers` pin, because
  `Directory.Build.props:5` already sets them on the only reference.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot c7ae2f169.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T5 of the repository review in task 024. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
