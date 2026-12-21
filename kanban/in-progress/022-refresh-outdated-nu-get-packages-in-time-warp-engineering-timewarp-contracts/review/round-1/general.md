# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 2aff5d6fc76ee81673887f24ab491825cbdff830..7706919339ec80010880d4a41a01104fc458e034
- Round: 1
- Axis: general
- Reviewer: reviewer-grok (grok-4.7)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: source/timewarp-contracts/readme.md:9

Opportunity. The packed readme and the repository readme still name TimeWarp.Mediator 15.0.0-beta.11. Trigger: this change pins TimeWarp.Mediator at 15.0.0-beta.13 in Directory.Packages.props and sets the package version to 2.0.0-beta.40, which packs source/timewarp-contracts/readme.md. Impact: the release states a dependency two betas behind the nuspec (project.assets.json resolves TimeWarp.Mediator/15.0.0-beta.13). Fix: change the dependency sentence in source/timewarp-contracts/readme.md:9 and readme.md:9 to 15.0.0-beta.13. Leave the csproj comment that 15.0.0-beta.9 dropped net10.0; that sentence is history. Recurrence: the sentence is the published form of the central pin, so a pack check that compares the readme version to the TimeWarp.Mediator PackageVersion would catch the next stale sentence.

## Reviewer notes

Reviewed the product diff (Directory.Packages.props and source/Directory.Build.props), the library and dev-cli package references, the recorded build log and restore assets, and the upstream package deltas for Mediator, SourceGenerators, Build.Tasks, and Terminal. The pins, the hyphen prerelease version, PrivateAssets placement, and the no-new-diagnostic record match the task. The implementer restatement matches the original task. The two readmes that state the Mediator dependency version were left at 15.0.0-beta.11, which is M1.
