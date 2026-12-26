# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 3f9a5d0cc7251cf1c133a51a74057550af58c833..0c6a11103b9ba9a56248bd5d4b2c518f3334dfea
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: source/timewarp-contracts/readme.md:35

Opportunity (documentation drift introduced by this change). The new sentence says "The timewarp-architecture generators read [Destructive] and [OpenWorld] only when [Operation] has a nonblank name." That is not true of all of them. Trigger (produced: the readme ships in the package): the [ContractState] generator in timewarp-architecture reads [Destructive] from the request, then from the contract class, and never looks at [Operation] (source/analyzers/timewarp-architecture-analyzers/generators/contract-state-reader.cs:189 and :195-201). Only the contracts generator (contracts-collector.cs, which returns early on a blank name) and the endpoint metadata reader (endpoint-metadata.cs, ReadOperation) have the name check. The replaced text named just those two. Impact: an author is told that [Destructive] without a named [Operation] has no effect in timewarp-architecture, but the [ContractState] generator still emits a confirmation step for it. Fix: limit the sentence to the two readers that have the check, for example: "In timewarp-architecture, the contracts generator and the endpoint generator read [Destructive] and [OpenWorld] only when [Operation] has a nonblank name. The [ContractState] generator reads [Destructive] without that check." The second sentence is optional. Keep the Nuru sentence, which is correct. Recurrence: keep statements about other packages' behaviour in this readme to a minimum, as the RR-core-03 boundary review advised.

## Reviewer notes

Reviewed the full diff at 0c6a111 against the task card, the findings RR-core-03, RR-core-08 and RR-repo-05, and the implementer's restatement. The restatement matches the card.

RR-core-03: the obsolete CS0104 paragraph is gone. The Nuru sentence is correct: endpoint-extractor.cs:204 and :208 read both hints from the endpoint class with no [Operation] condition. The timewarp-architecture sentence is too broad, because the [ContractState] generator reads [Destructive] without checking [Operation] (M1).

RR-core-08: the Mediator version is gone from both readmes, the package names remain, and the outdated comment in source/Directory.Build.props is deleted. The Version value is unchanged. No other hand-copied package version remains in the readmes.

RR-repo-05: the root readme keeps the introduction, folders and commands, links to the package readme by a relative path that resolves, and adds the self-install command. dev.cs documents self-install as a shared endpoint from TimeWarp.Nuru.DevCli. The deleted root sections are covered by the package readme.

The recorded Results and How to validate cover a change with no production or test code. No gates were run in this review.
