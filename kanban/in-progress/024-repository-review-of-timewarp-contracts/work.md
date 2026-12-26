# Work: 024 Repository review of timewarp-contracts

Review state: `repo-review/state.md`

Proposed tasks and owner questions: `repo-review/recommendations.md`

## Session

- 2026-12-23 inventory unit: claude-opus-5-6, session b4677666-9312-4c6b-808e-f3c0eaa8cf61
- 2026-12-23 boundary `core` unit: claude-opus-5-6, session 0d067058-0713-427d-a8f5-0a1088068aa3
- 2026-12-23 boundary `dev-cli` unit: claude-opus-5-6, session 05b249e1-2661-4028-8de2-dddf0432ce57
- 2026-12-23 boundary `repo` unit: claude-opus-5-6, session 75a10cce-e574-4ed0-9501-551d8f598df4
- 2026-12-23 synthesis unit: claude-opus-5-6, session ce916f36-c9a0-4df0-baa3-f68fadc2bcc3
- 2026-12-23 challenge round 1: grok-4.7, session 01a2a2d6-f110-7572-9400-11922f1820f4
- 2026-12-23 challenge round 2 parked: grok-4.7, session 01a2a2e1-d471-7b31-aeab-8f28aba99c98
- 2026-12-26 disposition unit: claude-opus-5-6, session 949a5415-b948-4ea2-9174-3e980c43fbfa
- 2026-12-26 recommendations unit: claude-opus-5-6, session fcad0cc9-ba51-4e5a-a5c1-95414a76a317

## Owner questions

### Owner question

| Should the eight operation catalog types be deleted, or should Nuru produce them and retire its own `CapabilitiesResponse`? | Delete them. Nothing outside this repository's tests uses them. | Turn down T2. T3 and T4 can then start without it, and T11 loses its comment cleanup. The Nuru work needs its own task, because it changes a published wire format. | T2 |

Answer: The eight operation catalog types are deleted. (suggested answer, taken on Steven's request of 2026-12-26)

### Owner question

| Should Nuru show `Details` in CLI help and MCP tool descriptions, or should this package promise it for OpenAPI only? | Nuru shows it. | T4 also corrects the text here, and T11 loses its `Details` part. | T4, T11 |

Answer: Nuru shows `Details` in CLI help and in MCP tool descriptions. (suggested answer, taken on Steven's request of 2026-12-26)

### Owner question

| Should the Roslynator rules in `.editorconfig` be deleted, or should the Roslynator packages be installed? | Delete them. | T6 and T12 add the packages and keep the rules. Do T6 before T9, because the rules will then report on this code and on the dev CLI's package source. | T6, T12 |

Answer: The Roslynator rules in `.editorconfig` are deleted. (suggested answer, taken on Steven's request of 2026-12-26)

## Blocked

waiting on Steven: decisions recorded, ready to close
