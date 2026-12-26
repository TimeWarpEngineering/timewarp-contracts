# Use Nuru's shared release pipeline and delete the local copy

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 032

This waits for the next release of `TimeWarp.Nuru.DevCli`, which has the shared release pipeline (TimeWarpEngineering/timewarp-nuru#647). Steven decides about releases.

## Checklist

- [ ] **RR-dev-cli-04:** The release job does not verify the attestation that `dev release` assumes it does.
- [ ] **RR-dev-cli-05:** The release pipeline is a hand-kept copy of code in 14 repositories.
- [ ] **RR-dev-cli-06:** The version is read by a duplicate reader, three times, with unreachable checks.

## What to do

**Waits for:** the first `TimeWarp.Nuru.DevCli` release after `4.0.0-beta.31`. A release needs an explicit request in
timewarp-nuru. No task there is missing: Nuru task 647 is done.

- Update the Nuru and DevCli pins, and compile the package's `release` sources into the dev CLI.
- Call `ReleasePipeline.RunAsync` from `workflow-command.cs`, and delete `workflow-release-command.cs` and
  `workflow-release-steps.cs` (573 lines).
- Read `NUGET_API_KEY` in this repository's handler. The shared pipeline takes the key only as a parameter.
- Leave the attestation mode unset, so the release default `Require` applies.
- Keep `pack-command.cs`, because the shared pipeline does not pack. Replace its private version reader (`:138-149`) with
  `PropsVersionReader.Read`.

**Why it needs task 032:** task 032 decides how the key arrives and which permissions the release job has.

**Done when:** a manual release and a GitHub Release both refuse a commit without a valid attestation. Until this lands, both
can publish such a commit. No past case is known.

## Findings

### RR-dev-cli-04

- **Where:** `tools/dev-cli/endpoints/workflow-release-command.cs:29-117`, the gate step
- **Fix:** Call `AttestationVerifyRunner` and `ReleaseAttestationGuard` in step 1, as
  `timewarp-nuru/tools/dev-cli/endpoints/workflow-command.release.cs` does. If break-glass is meant to skip it, say so in
  the Design region.

### RR-dev-cli-05

- **Where:** `tools/dev-cli/endpoints/workflow-release-command.cs` (275 lines),
  `workflow-release-steps.cs` (298), `workflow-command.cs` (167), and `pack-command.cs` (151)
- **Fix:** Move the release steps, their outcome types, and the pack and verify steps into
  `TimeWarp.Nuru.DevCli`, next to `CiRunPromotion`, `TagAssertion`, and `NupkgLayoutCheck`, which they already
  call. This repository keeps what is its own: the required package entries (`pack-command.cs:19-24`) and the
  step order. Up to about 700 lines leave this repository. The work belongs in timewarp-nuru.

### RR-dev-cli-06

- **Where:** `tools/dev-cli/endpoints/pack-command.cs:138-149`;
  `tools/dev-cli/endpoints/workflow-release-command.cs:259-270`, `:55-58`, `:210-214`;
  `tools/dev-cli/endpoints/workflow-release-steps.cs:213-218`
- **Fix:** Call `PropsVersionReader.Read`, stop the release at once when it returns null, and pass the version to
  `PushPackagesAsync`. Delete both private readers and the later checks.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot c7ae2f169.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T10 of the repository review in task 024. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
