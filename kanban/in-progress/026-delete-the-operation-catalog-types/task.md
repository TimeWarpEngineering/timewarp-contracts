# Delete the operation catalog types

## Description

The repository review found the problems below. This task fixes them together.

## Decisions

- The eight operation catalog types are deleted.

## Checklist

- [ ] **RR-core-01:** The operation catalog types have no producer and no consumer.

## What to do

1. First move the kind rule (`operation-kind.cs:6-9`) and the member rule (`operation-member.cs:5-13`) into the Design region
   of `operation-attribute.cs`. Nuru follows the member rule today, and that region is its only source.
2. Delete `operation-catalog.cs`, `operation-descriptor.cs`, `operation-member.cs`, `operation-kind.cs`,
   `operation-bindings.cs`, `http-operation-binding.cs`, `cli-operation-binding.cs`, `mcp-operation-binding.cs`, and
   `type-stem-identifier-attribute.cs`.
3. Delete the three `operation-catalog-*-tests.cs` files.
4. Remove the descriptor and catalog mentions from the Design regions of `operation-attribute.cs`,
   `destructive-attribute.cs` and `open-world-attribute.cs`.
5. In both readmes, remove the Catalog section and the catalog columns. Keep the Kind and Member derivation sections of the
   package readme, with a column heading that does not name `OperationKind`.

This removes 516 lines and 8 of the 13 public types. The package is on a prerelease version, so no stable API breaks.

**Done when:** no source, test, or readme names a deleted type. Search the org checkouts for the eight names again first,
because the claim that nobody uses them rests on a text search from 2026-12-23.

## Findings

### RR-core-01

- **Where:** `source/timewarp-contracts/operation-catalog.cs:13`, `operation-descriptor.cs:24`,
  `operation-member.cs:16`, `operation-kind.cs:14`, `operation-bindings.cs:12`,
  `http-operation-binding.cs:12`, `cli-operation-binding.cs:12`, `mcp-operation-binding.cs:13`
- **Fix:** Delete the eight types. `TypeStemIdentifierAttribute` goes with them, because its only uses are
  `operation-bindings.cs:14-20` and `operation-descriptor.cs:40,47`. Delete the three catalog test files. That
  is 215 source lines and 301 test lines. Also:
  - remove the descriptor references from the Design regions of `operation-attribute.cs`,
    `destructive-attribute.cs`, and `open-world-attribute.cs`
  - cut the readme's Catalog section and its catalog columns
  - keep the rule in `operation-kind.cs:6-9` (test `IIdempotentCommand` before `ICommand`), which hosts follow

  The alternative is to make Nuru emit these types and retire `CapabilitiesResponse`. That adds work in Nuru
  and changes a published wire format, so deletion is the smaller change. If the owner still wants one shared
  catalog, this is a `contested-choice` for the disposition step.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot c7ae2f169.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T2 of the repository review in task 024. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
