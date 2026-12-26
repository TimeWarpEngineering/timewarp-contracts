# Delete `.editorconfig` settings for analyzers that are not installed

## Description

The repository review found the problems below. This task fixes them together.

## Decisions

- The Roslynator rules in `.editorconfig` are deleted.

## Checklist

- [ ] **RR-repo-02:** `.editorconfig` configures analyzers that are not installed.

## What to do

- Delete the Roslynator settings and their comments (`.editorconfig:130-132` and `:341-412`), the three `globalusingsanalyzer` lines
  (`:416-418`), and the `TWA002` lines (`:423-424`).
- Keep `TW0007.filename` at `:421`. The installed analyzer reads it, and the audit requires it.
- Delete the style options that are set twice, and keep the value that is in force today, which is the later one.
- Remove `RCS1046` and `RCS1194` from `NoWarn` in `tools/dev-cli/Directory.Build.props:8`, and the comment that explains them.
- Run `ganda repo audit --fix` to lower the suppression baseline.

## Findings

### RR-repo-02

- **Where:** `.editorconfig:130-132`, `:341-412`, `:414-418`, `:423-424`;
  `.tools/timewarp/ganda/audit/suppression-baseline.json:6-24`
- **Fix:** Choose one:
  1. Add the three Roslynator packages, as nuru, terminal, and jaribu do. This suits a published package, and it
     works best together with RR-repo-01.
  2. Delete the `RCS` lines.

  In both cases delete the `globalusingsanalyzer` and `TWA002` lines and the duplicates, then let
  `ganda repo audit --fix` lower the baseline.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot c7ae2f169.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T6 of the repository review in task 024. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
