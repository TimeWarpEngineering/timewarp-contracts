# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 3830d36280ebc42eb0a7d6b0d19dfc4356505f57..084739e27b5958348ed7cca0bd272e79c234c4d0
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: kanban/in-progress/029-remove-dev-cli-leftovers-add-the-license-file-and-split-the-package-pins/work.md:29

Violation. The recorded Results are false about the package pins, and the recorded build does not cover the pins that ship. Trigger (produced): commit cc4aa4c changes six versions in Directory.Packages.props: TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.28 to beta.31, TimeWarp.Amuru and TimeWarp.Amuru.Tools 3.0.0-beta.17 to beta.18, TimeWarp.Build.Tasks 2.0.1-beta.4 to beta.5, TimeWarp.Jaribu.TestingPlatform 1.0.0-beta.25 to beta.27. work.md line 29 says the split preserved all 13 versions, and line 37 says an XML comparison confirmed it. Timing: the project.assets.json files and built assemblies under source/ and tests/ date from 00:51:40-41 and resolve Build.Tasks beta.4, Jaribu beta.25 and Amuru beta.17, while Directory.Packages.props was last written at 00:52:06. So the recorded `./bin/dev build` ran on the old pins. bin/dev was rebuilt later, at 00:53:05, but the solution build has no recorded result on the new pins. Impact: the Results paragraph becomes the pull request summary, so the PR would hide six dependency bumps, and the new Build.Tasks and Jaribu versions have no recorded solution build. Fix: keep the bumps, because audit --fix output is policy. Rewrite lines 29 and 37 to list the six bumps and where they came from (most likely the package-pin-currency fixer of `ganda repo audit --fix`; confirm it). Run `./bin/dev build` on the committed tree and record that result. Recurrence: the gate order runs the build before `audit --fix`, so a pin bump always lands unbuilt; the implement gate could rerun the build when `--fix` changes Directory.Packages.props.

## Reviewer summary

All five requested changes are in the diff and match the task. One bug is open, and it is in the recorded results, not the code.

Six TimeWarp pins changed version in cc4aa4c:
- Nuru and Nuru.DevCli: beta.28 to beta.31
- Amuru and Amuru.Tools: beta.17 to beta.18
- Build.Tasks: beta.4 to beta.5
- Jaribu.TestingPlatform: beta.25 to beta.27

work.md says twice that all 13 versions were preserved. The bumps most likely came from `ganda repo audit --fix`, so they are wanted and should stay. The first Results paragraph becomes the pull request summary, so the false statement would be published.

The recorded solution build also ran before the bump. The restore files and assemblies date from 00:51:40-41 and resolve the old Build.Tasks, Jaribu and Amuru versions. `Directory.Packages.props` was written at 00:52:06. `bin/dev` was rebuilt later, at 00:53:05.

The fix pass needs to correct the Results text and record a `./bin/dev build` on the committed tree. No product code change is expected.

I ran no build, test or audit; I read the diff, the kitchen, the walk logs, file timestamps and restore output. I added a Review section to work.md. The task's "no TWA0023 in CI" condition can only be confirmed once the pull request exists; no PR is open yet.

## Reviewer detail

fix pass needed for open findings M1
