# RR-dev-cli-04 by gpt-6.3-astra (reviewer-codex)

RR-dev-cli-04 Revise

The attestation gap is real. `.github/workflows/workflow.yml:65–95` permits confirmed manual releases and published GitHub Releases. `workflow-release-command.cs:29–117,207–245` checks tags, ancestry and package contents without verifying audit attestation. Successful CI for the same commit does not establish attestation.

The pinned DevCli beta.28 checks the selected target in `release-command.guards.cs:190–212`. That protects the normal `dev release` path. Neither alternate entry point invokes that guard. No historical unattested publication is established.

Corrected claim — Opportunity. The release workflow can promote an otherwise eligible artifact without verifying its commit’s audit attestation. Apply the release attestation policy to `HEAD` after ancestry checks, using `AttestationVerifyRunner.VerifyAsync` and the configured mode with `Require` as the default. Current Nuru implements this in `release-pipeline.cs:131–140` and `release-pipeline.gates.cs:234–258`. Test that both release entry points refuse missing or invalid attestations under `Require`.

ORACLE_RESULT: Done

Status: complete
