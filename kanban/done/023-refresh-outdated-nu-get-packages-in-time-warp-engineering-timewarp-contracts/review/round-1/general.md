# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 30c324d9fe5f837ce76c01fc80e9e1d5f164bdb0..145b4425518f1f63d4481688d8ed8a4eee819fa7
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: tools/dev-cli/dev.cs:15

Opportunity. The validation record does not cover the dev CLI. Trigger (produced): `./bin/dev build` builds timewarp-contracts.slnx, which holds only the source and test projects, while Nuru, Nuru.DevCli, Amuru, Amuru.Tools and Terminal are referenced only by tools/dev-cli. Impact: the Results statement that no new diagnostic IDs appeared was not shown for five of the six bumps. Targeted command, run to check for unreported diagnostics from the bump: `dotnet build tools/dev-cli/dev.cs --no-incremental`. It compiled with 2 TWA0023 warnings, on `options` (line 15) and `services` (line 16). Fix: record the dev CLI compile or self-install under How to validate, as task 019 did, and rename the two lambda parameters in separate cleanup work. Recurrence: have `dev build` also compile dev.cs. Wontfix rationale: the dev CLI compiles on the new pins. TWA0023 ships in TimeWarp.SourceGenerators 1.0.0-beta.23, which this task did not bump, and dev.cs is unchanged, so the warnings are attributed to earlier work (the old pins were not built to compare). The result is now recorded in work.md, and CI runs dev.cs.

## Reviewer notes

Reviewed the product diff (Directory.Packages.props and source/Directory.Build.props), the consumers of each bumped package, the release triggers in .github/workflows/workflow.yml, the task 019 precedent, and the implementer's Results and How to validate. All six pins match task.md, no other pin changed, and no stale copy of the old versions remains outside kanban. The Nuru beta.28 package requires Amuru 3.0.0-beta.17 and Terminal 2.0.0-beta.10, which the new pins meet. The goal restatement matches the task. The <Version> move to 2.0.0-beta.41 departs from the task wording but is forced by the released-version audit check, disclosed under Spec corrections, and publishes nothing on merge, so it is not a finding. No check was silenced or weakened. The one gap is that the recorded build does not compile the dev CLI (M1, nit, wontfix). A targeted compile of dev.cs succeeded, with 2 TWA0023 warnings from an analyzer package this task did not bump. No test run is recorded for the Jaribu.TestingPlatform bump; the record leaves that to CI. Conclusion: approve with one accepted exception.
