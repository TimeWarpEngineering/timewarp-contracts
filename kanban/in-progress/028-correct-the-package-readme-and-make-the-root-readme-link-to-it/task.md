# Correct the package readme and make the root readme link to it

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 026

## Decisions

- Nuru shows `Details` in CLI help and in MCP tool descriptions.

## Checklist

- [x] **RR-core-03:** Documentation drift: the package readme describes Nuru hint attributes that were removed.
- [x] **RR-core-08:** Package versions are copied by hand into a comment and the readme.
- [x] **RR-repo-05:** The root readme is a second copy of the package readme.

## What to do

- In `source/timewarp-contracts/readme.md`, delete lines 71-74. Nuru removed the attributes they warn about.
- Correct lines 35-37: only the timewarp-architecture generators need a named `[Operation]`. Nuru reads the hints on any
  endpoint class.
- Remove the Mediator version from both readmes, and the outdated comment at `source/Directory.Build.props:7`.
- In the root `readme.md`, delete lines 21-64 and link to the package readme. Keep the introduction, the folders, and the
  commands. Add how to get `bin/dev`: `dotnet run --file tools/dev-cli/dev.cs -- self-install`.

**If the answer is OpenAPI only:** also correct the `Details` text in the package readme (line 19) and in the Design region
at `operation-attribute.cs:8`. Do that after task 027, which edits the same region.

Line numbers are from the snapshot. task 026 will have moved some of them.

## Findings

### RR-core-03

- **Where:** `source/timewarp-contracts/readme.md:71-74` and `:35-37`
- **Fix:** Delete lines 71-74. In lines 35-37, limit the statement to the timewarp-architecture generators and
  add that Nuru reads the hints on any endpoint class.

### RR-core-08

- **Where:** `source/Directory.Build.props:7`; `source/timewarp-contracts/readme.md:9`
- **Fix:** Delete the comment. Drop the version number from the readme sentence and keep the package names. The
  root `readme.md:9` has the same copy and belongs to the `repo` boundary.

### RR-repo-05

- **Where:** `readme.md:21-64`, `readme.md:8-9`; the other copy is `source/timewarp-contracts/readme.md`
- **Fix:** Delete `readme.md:21-64` and the dependency versions. Keep the introduction, link to the package readme, and
  keep the repository facts: folders and commands. In the same edit, add how to get `bin/dev`
  (`dotnet run --file tools/dev-cli/dev.cs -- self-install`). Task 017's review left that line for a later readme pass.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot c7ae2f169.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T4 of the repository review in task 024. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
