# Fix the gaps in the remaining contract types and clear the test warnings

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 026

## Checklist

- [x] **RR-core-02:** Constructed: `SharedProblemDetails` does not carry the framework type's JSON names.
- [x] **RR-core-05:** `Description` is the only text member without the blank rule.
- [x] **RR-core-06:** Evidence gap: nothing says why the package references `OneOf`.
- [x] **RR-core-07:** Test usings cause all 15 recorded build warnings.

## What to do

- **`SharedProblemDetails`.** Add `[JsonPropertyName]` for `type`, `title`, `status`, `detail` and `instance`, and a
  round-trip test with default `JsonSerializerOptions`. No org code hits the gap today.
- **Blank text.** Give `Description` the same setter as `Details`, `Group` and `Title`, and add a test. In the Design region
  of `operation-attribute.cs`, state one blank rule for all four. Also say that generators read the attribute as metadata, so
  each generator must apply the rule itself.
- **`OneOf`.** Keep the reference. In the Design region of `SharedProblemDetails`, give the reason: handlers return
  `OneOf<TSuccess, SharedProblemDetails>`, so this package carries `OneOf` for its consumers. Roslynk gets it only this way.
- **Test usings.** Move the file-level `using` lines in the test files to `global-usings.cs`.

**Why it needs task 026:** task 026 removes 9 of the 15 `using` lines and edits the same Design region. If task 026 is turned down, move all 15.

**Done when:** the build reports no TW0007 warning.

## Findings

### RR-core-02

- **Where:** `source/timewarp-contracts/shared-problem-details.cs:20-38`; the claim is at `:11-13`
- **Fix:** Add the five `[JsonPropertyName]` attributes. The names on the wire do not change for any current
  caller, because camelCase already produces them.

### RR-core-05

- **Where:** `source/timewarp-contracts/operation-attribute.cs:37`; compare `:39-55`
- **Fix:** Give `Description` the same setter, and state one blank rule for all four members in the Design region.

### RR-core-06

- **Where:** `source/timewarp-contracts/timewarp-contracts.csproj:22`
- **Fix:** Keep the reference. State the reason where `SharedProblemDetails` is defined, in its Design region:
  the handler result shape is `OneOf<TSuccess, SharedProblemDetails>`, so the package carries `OneOf` for its
  consumers. RR-core-01 deletes the descriptor that holds today's only mention.

### RR-core-07

- **Where:** `tests/timewarp-contracts-tests/global-usings.cs:5-6` and the 8 test files beside it
- **Fix:** Move the namespaces to `global-usings.cs` and delete the 15 lines. RR-core-01 would remove nine of
  them with the catalog tests.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot c7ae2f169.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T3 of the repository review in task 024. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
