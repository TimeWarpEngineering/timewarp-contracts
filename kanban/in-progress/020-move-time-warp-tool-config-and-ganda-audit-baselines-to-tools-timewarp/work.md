# Work: task 020

## Goal (implementer restatement)

- Move this repository's TimeWarp tool config and Ganda audit baselines from `.timewarp/` to `.tools/timewarp/`, following the TimeWarp tooling path migration specification, revision 2 (timewarp-flow blob `cfcfe8af0b830cce7e33a44af5bdc19ac3c87198`).
- Follow its Procedure in the claimed worktree: save the pinned `tools-timewarp-path-migration.sh` outside the checkout, run pre-checks P1 to P9, `ttp plan`, `ttp apply`, `ttp refs` and `ttp triggers` with only the edits its Allowed updates table permits, one commit, then post-checks Q1 to Q9 on it. Record Q10 (host) and Q11 (after merge) by kind.
- Move only the six mapped files, with unchanged bytes and mode. Change no key, value, or baseline entry.
- Leave Git hooks, `core.hooksPath`, every other `.timewarp/` file, the flat pilot paths, and every path ADR-0015 keeps where they are.
- On a `divergent`, `unreadable`, or `flat-pilot` row, a `paths-ignore` filter that `ttp triggers` stops on, a failed pre-check, or a stopping match under Allowed updates, change nothing and end Blocked, naming each path.
- When every row is `missing` or `migrated`, record `No product change: already current under repo change spec tools-timewarp-paths`.
- No package bump and no release.
- Under `## Results`, write a `### Migration evidence` section: the plan lines, then one line per check id with its kind (ran, source review, host, after merge) and its result.
- Done when, on the merged default branch, `.timewarp/dev.jsonc`, `.timewarp/ganda.jsonc`, `.timewarp/suppression-baseline.json`, `.timewarp/line-cap-baseline.json`, `.timewarp/source-comments-baseline.json` and `.timewarp/region-annotations-baseline.json` are missing.
- Recheck first: test those conditions in the claimed worktree before changing anything.

## Results

Moves this repository's TimeWarp tool config and Ganda audit baseline from `.timewarp/` to the ADR-0015 canonical `.tools/timewarp/` paths, following the tools-timewarp-paths repo change spec, revision 2. `ttp apply` renamed three tracked files with unchanged bytes and mode: `.timewarp/dev.jsonc` to `.tools/timewarp/dev-cli/dev.jsonc`, `.timewarp/ganda.jsonc` to `.tools/timewarp/ganda/ganda.jsonc`, and `.timewarp/suppression-baseline.json` to `.tools/timewarp/ganda/audit/suppression-baseline.json`. The other three mapping rows were `missing`, so no file was created for them. The only other edit is the one Allowed updates permits: the Design-region comment in `tools/dev-cli/endpoints/workflow-command.cs` now names the canonical `dev.jsonc` path. No key, value or baseline entry changed. Git hooks, `.gitignore` (`/.timewarp/signals/`), workflow filters, package versions and releases are unchanged. Ganda and DevCli read the canonical files from the root, a nested directory, a linked worktree and a clean clone, with no conflict warning. The audit counts match before and after the move.

Migration commit: `d0f5b13` (moves + one comment edit only). The kitchen `work.md` is committed separately.

### Migration evidence

Spec: tools-timewarp-paths revision 2, sha256 1f9d7f453f3db99d3a0913feef6f1dd1ca35f7bbe73192802b8f5ae5082f5161 (page blob `cfcfe8af0b830cce7e33a44af5bdc19ac3c87198`, procedure blob `0e503cd45e4fc1e161820052f57c73676cb2a9af`)
Plan:
```text
plan .timewarp/dev.jsonc -> .tools/timewarp/dev-cli/dev.jsonc: legacy-only => move
plan .timewarp/ganda.jsonc -> .tools/timewarp/ganda/ganda.jsonc: legacy-only => move
plan .timewarp/suppression-baseline.json -> .tools/timewarp/ganda/audit/suppression-baseline.json: legacy-only => move
plan .timewarp/line-cap-baseline.json -> .tools/timewarp/ganda/audit/line-cap-baseline.json: missing => none
plan .timewarp/source-comments-baseline.json -> .tools/timewarp/ganda/audit/source-comments-baseline.json: missing => none
plan .timewarp/region-annotations-baseline.json -> .tools/timewarp/ganda/audit/region-annotations-baseline.json: missing => none
```
`ttp apply`: `result: moved 3, removed 0 identical legacy copies` (exit 0).

Checks:
- Recheck ran: before any change, `.timewarp/dev.jsonc`, `.timewarp/ganda.jsonc` and `.timewarp/suppression-baseline.json` were tracked, so the task needed the change.
- P1 ran: ganda 1.0.0-beta.40+22ec1a3cceac; `merge-base --is-ancestor 23859d8d 22ec1a3c` exit 0
- P2 ran: `Directory.Packages.props` pins `TimeWarp.Nuru.DevCli` 4.0.0-beta.26; `tools/dev-cli/Directory.Build.props` uses the central pin
- P3 ran: origin/HEAD `9ea836e` tracks `.timewarp/dev.jsonc` 100644 dc111abedf89, `.timewarp/ganda.jsonc` 100644 0d425cae87db, `.timewarp/suppression-baseline.json` 100644 3b7395592fb3; nothing under `.tools`
- P4 ran: `Config file:` `.timewarp/ganda.jsonc` from the root and from `source/` (legacy-only state); strategy not set (git-tag), packages not set; no conflict warning
- P5 ran: pull_request `assets/logo.png` probe `Build path changed: assets/logo.png. Full build.` => build (dev.jsonc `buildPaths` read; the default rule treats assets/ as non-build); `kanban/`-only probe => skip; `kanban/`-only as push => build; each from the root and `source/`; no `exist and differ`, no `could not be read`
- P6 ran: `ganda repo audit --verbose` passes (43 passed, 1 advisory warning `vscode-window-icon`, an ignored local file); analyzer-suppressions 39, none above the baseline; source-file-line-cap pass; source-comments skip (not enabled); region-annotations pass
- P7 ran: `ttp refs` one match, `tools/dev-cli/endpoints/workflow-command.cs:21` (Design-region comment naming `.timewarp/dev.jsonc`)
- P8 ran: `ttp triggers` exit 0; workflow.yml pull_request runs for every legacy path (no-filter); workflow.yml push skips every legacy path (paths filter has no `.timewarp/`), so no `=> needs .tools/**` line
- P9 source review: workflow-command.cs:21 is a code comment (replace with the canonical path); the dev-cli reads config only through DevCli `IRepoConfigService`, no code reads a legacy path; `.gitignore` `/.timewarp/signals/` left alone; `ganda.jsonc` declares no `worktree.onCreate`
- Q1 ran: `ttp check` => `check: pass` (three canonical files keep mode 100644 and their origin/HEAD blobs)
- Q2 ran: `git diff -M --stat origin/HEAD...HEAD` shows the three renames at 100%, the one-line comment edit, and the kanban kitchen (`task.md` landed on master, `work.md`); the migration commit alone holds only the renames and the comment edit
- Q3 ran: `Config file:` `.tools/timewarp/ganda/ganda.jsonc` from the root and `source/timewarp-contracts`; same strategy and packages as P4
- Q4 ran: same decisions as P5 at the migration commit (logo => build naming `assets/logo.png`; kanban pull_request => skip; kanban push => build), root and `source/`, no conflict warning
- Q5 ran: Q3 and Q4 above ran in the claimed linked worktree (Q4 probes in scratch detached worktrees); Q3 in a `git clone --no-local` of the branch names `.tools/timewarp/ganda/ganda.jsonc` from the root and `source/`; clone removed
- Q6 ran: `ganda repo audit --verbose` passes (45 passed); analyzer-suppressions 39, source-file-line-cap pass, source-comments skip, region-annotations pass, equal to P6; ratchet probe `#pragma warning disable CA1822` appended to `source/timewarp-contracts/cli-operation-binding.cs` fails analyzer-suppressions and names `.tools/timewarp/ganda/audit/suppression-baseline.json`; reverted with `git checkout --`, tree clean. No line-cap baseline (n/a)
- Q7 ran: base `7d60194`..apply-only commit `58183a2` as pull_request => build (`Build path changed: .timewarp/dev.jsonc`) and as push => build; migration commit..probe changing only `.tools/timewarp/dev-cli/dev.jsonc` => build (`Build path changed: .tools/timewarp/dev-cli/dev.jsonc`), and only `.tools/timewarp/ganda/ganda.jsonc` => build naming that path
- Q8 ran: `ttp triggers` exit 0; pull_request runs for every canonical path, as it did for the legacy paths; push decisions equal P8 (skips both namespaces)
- Q9 n/a: `worktree.onCreate` is not declared in `ganda.jsonc`
- Q10 host: see the walk's audit and attest step and the pull request checks
- Q11 after merge: Flow 273. P8 and Q8 show no push run for the moved paths alone; the merge commit also changes `tools/dev-cli/endpoints/workflow-command.cs` (`tools/**`), so the push run starts for it

### Gates

- `./bin/dev build` — succeeded (pre-existing TW0007 warnings in tests/, untouched)
- Test files: none added or edited; the only code change is a comment in the dev-cli tool, which no test covers
- `ganda repo audit --fix` — pass, 45 passed, 0 failed, 0 warnings; no tracked file changed

### How to validate

Smoke:
- `git diff -M --summary origin/master...HEAD -- .timewarp .tools`
- `ganda config repo check-version` from the root
- `ganda repo audit`

Expect:
- three renames at 100%: `.timewarp/dev.jsonc` => `.tools/timewarp/dev-cli/dev.jsonc`, `.timewarp/ganda.jsonc` => `.tools/timewarp/ganda/ganda.jsonc`, `.timewarp/suppression-baseline.json` => `.tools/timewarp/ganda/audit/suppression-baseline.json`; no `.timewarp/` mapped file remains
- `Config file:` names `.tools/timewarp/ganda/ganda.jsonc`
- the audit passes with 39 analyzer suppressions, none above the baseline
- pull request CI runs its build jobs (the PR touches `tools/dev-cli/`)

### Review disposition

Round 1 (general, effort 1) was clean. No bugs, suggestions or nits were raised. All status counts are zero. The three renames preserve blob IDs and modes, and the comment points to the moved DevCli config. The recorded discovery, classification and ratchet probes cover the migration. Q10 and Q11 remain with the host and Flow 273 respectively.

See [framework](review/review-framework.md), [merged review](review/round-1/merged.md) and [verdict](review/round-1/verdict.json).

## Checklist additions

None.

## Refactor proposal

None.

## Spec corrections

None.

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session fc7a5430-89c0-4a35-bef1-264d62e614dd, max-turns 500, Done — 2026-12-21T08:49:42Z
- Review oracle round 1 — Codex general reviewer, effort 1, session 01a297cb-300b-7bc2-9669-639dc78ee95c, uncapped. Search helper /root/search checked tracked references.
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-21T08:50:53Z

## Review

- Round 1: Done
