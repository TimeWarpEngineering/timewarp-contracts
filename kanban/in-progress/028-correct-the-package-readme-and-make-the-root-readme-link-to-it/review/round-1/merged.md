# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 3f9a5d0cc7251cf1c133a51a74057550af58c833..0c6a11103b9ba9a56248bd5d4b2c518f3334dfea
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-contracts/readme.md:35

Opportunity (documentation drift introduced by this change). The new sentence says "The timewarp-architecture generators read [Destructive] and [OpenWorld] only when [Operation] has a nonblank name." That is not true of all of them. Trigger (produced: the readme ships in the package): the [ContractState] generator in timewarp-architecture reads [Destructive] from the request, then from the contract class, and never looks at [Operation] (source/analyzers/timewarp-architecture-analyzers/generators/contract-state-reader.cs:189 and :195-201). Only the contracts generator (contracts-collector.cs, which returns early on a blank name) and the endpoint metadata reader (endpoint-metadata.cs, ReadOperation) have the name check. The replaced text named just those two. Impact: an author is told that [Destructive] without a named [Operation] has no effect in timewarp-architecture, but the [ContractState] generator still emits a confirmation step for it. Fix: limit the sentence to the two readers that have the check, for example: "In timewarp-architecture, the contracts generator and the endpoint generator read [Destructive] and [OpenWorld] only when [Operation] has a nonblank name. The [ContractState] generator reads [Destructive] without that check." The second sentence is optional. Keep the Nuru sentence, which is correct. Recurrence: keep statements about other packages' behaviour in this readme to a minimum, as the RR-core-03 boundary review advised.

## Reviewer summary

I reviewed the task 028 diff (root readme, package readme, source/Directory.Build.props) against the task card, the implementer's restatement, and the code in timewarp-nuru and timewarp-architecture that reads the hint attributes. All three card items are done, and the restatement matches the task, so there is no misread to record.

One finding is open. The reworded hints paragraph in the package readme now says the timewarp-architecture generators read [Destructive] only when [Operation] has a nonblank name. That is too broad: the [ContractState] generator reads [Destructive] with no [Operation] check. The old text named only the two readers that do have the check. The card's own wording led to this, and the fix is one sentence.

I ran no build, test or audit. The recorded results cover this docs and comment change: the build passed with 0 errors, the audit passed with 0 failures, and a readme smoke check passed. I added the round 1 review status to work.md under Results and left it unstaged.

## Reviewer detail

fix pass needed for open findings M1
