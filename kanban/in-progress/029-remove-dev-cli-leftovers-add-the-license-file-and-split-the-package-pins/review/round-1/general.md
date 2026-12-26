# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 3830d36280ebc42eb0a7d6b0d19dfc4356505f57..084739e27b5958348ed7cca0bd272e79c234c4d0
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: kanban/in-progress/029-remove-dev-cli-leftovers-add-the-license-file-and-split-the-package-pins/work.md:29

Violation. The recorded Results are false about the package pins, and the recorded build does not cover the pins that ship. Trigger (produced): commit cc4aa4c changes six versions in Directory.Packages.props: TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.28 to beta.31, TimeWarp.Amuru and TimeWarp.Amuru.Tools 3.0.0-beta.17 to beta.18, TimeWarp.Build.Tasks 2.0.1-beta.4 to beta.5, TimeWarp.Jaribu.TestingPlatform 1.0.0-beta.25 to beta.27. work.md line 29 says the split preserved all 13 versions, and line 37 says an XML comparison confirmed it. Timing: the project.assets.json files and built assemblies under source/ and tests/ date from 00:51:40-41 and resolve Build.Tasks beta.4, Jaribu beta.25 and Amuru beta.17, while Directory.Packages.props was last written at 00:52:06. So the recorded `./bin/dev build` ran on the old pins. bin/dev was rebuilt later, at 00:53:05, but the solution build has no recorded result on the new pins. Impact: the Results paragraph becomes the pull request summary, so the PR would hide six dependency bumps, and the new Build.Tasks and Jaribu versions have no recorded solution build. Fix: keep the bumps, because audit --fix output is policy. Rewrite lines 29 and 37 to list the six bumps and where they came from (most likely the package-pin-currency fixer of `ganda repo audit --fix`; confirm it). Run `./bin/dev build` on the committed tree and record that result. Recurrence: the gate order runs the build before `audit --fix`, so a pin bump always lands unbuilt; the implement gate could rerun the build when `--fix` changes Directory.Packages.props.

## Reviewer notes

Reviewed the full branch diff against its merge base with master, the task spec, the implementer restatement, the Results record, the CI workflow, the dev CLI entry point and props, the walk logs, and the restore output.

The five requested changes are correct. verify-samples-command.cs is gone, no reference to it remains outside the kanban folder except the audit setting, and that setting has a reason and the task id. The repository has no samples folder, so the setting is the task's own stated decision and not a silenced check. tools/dev-cli/source and its props file are gone. Both lambda parameters in dev.cs have the names the task gave, and every use inside the lambda was renamed. The root license holds the Unlicense text and matches the Unlicense expression in source/Directory.Build.props. The pins are one per line, and the BannedApiAnalyzers asset settings were dropped from the pin while its only reference, in the root Directory.Build.props, keeps them.

The restatement matches the task, so no misread was recorded. The branch is 12 commits behind master, and master's product changes since then (readme.md, source/Directory.Build.props, the package readme) do not touch the product files changed here.

The one problem is the record. Six package versions changed while Results says none did, and the recorded solution build predates the new pins (M1). The absence of TWA0023 in CI is still unconfirmed because no pull request exists yet; Results says so.
