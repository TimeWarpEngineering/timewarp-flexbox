# Task 169 work

## Goal (implementer restatement)

- Move this repository's TimeWarp tool config and Ganda audit baselines from `.timewarp/` to `.tools/timewarp/`, following the TimeWarp tooling path migration specification, revision 2 (timewarp-flow blob `cfcfe8af0b830cce7e33a44af5bdc19ac3c87198`).
- Follow its Procedure in the claimed worktree: save `tools-timewarp-path-migration.sh` (blob `0e503cd45e4fc1e161820052f57c73676cb2a9af`) outside the checkout, run pre-checks P1 to P9, `ttp plan`, `ttp apply`, `ttp refs` and `ttp triggers` with only the edits its Allowed updates table permits, one commit, then post-checks Q1 to Q9 on it. Record Q10 (host) and Q11 (after merge) by kind.
- Move only the six mapped files, with unchanged bytes and mode. Change no key, value, or baseline entry.
- Leave Git hooks, `core.hooksPath`, every other `.timewarp/` file, the flat pilot paths, and every path ADR-0015 keeps where they are.
- On a `divergent`, `unreadable`, or `flat-pilot` row, a `paths-ignore` filter that `ttp triggers` stops on, a failed pre-check, or a stopping match under Allowed updates, change nothing and end Blocked, naming each path.
- When every row is `missing` or `migrated`, record `No product change: already current under repo change spec tools-timewarp-paths`.
- No package bump and no release.
- Under `## Results`, write a `### Migration evidence` section: the plan lines, then one line per check id with its kind (ran, source review, host, after merge) and its result.
- Done when, on the merged default branch, `.timewarp/dev.jsonc`, `.timewarp/ganda.jsonc`, `.timewarp/suppression-baseline.json`, `.timewarp/line-cap-baseline.json`, `.timewarp/source-comments-baseline.json` and `.timewarp/region-annotations-baseline.json` are missing.
- Recheck first: test those conditions again before changing anything.

## Review

- Round 1: Done

## Notes

- Recheck (2026-12-21, HEAD 02d9811, origin/HEAD a256eaa): `.timewarp/dev.jsonc`, `.timewarp/line-cap-baseline.json` and `.timewarp/suppression-baseline.json` are tracked, so the task is not already current. `.timewarp/ganda.jsonc`, `source-comments-baseline.json` and `region-annotations-baseline.json` are absent. `.tools/` does not exist.
- The `[ganda.audit]` comments in `.editorconfig` (lines 429 and 436) named `.timewarp/line-cap-baseline.json`. The Allowed updates table lets an `.editorconfig` comment that names a moved path take the canonical path. Scope keeps the `[ganda.audit]` section's keys as they are. Only the two comment lines changed; no key or value in that section changed.
- `ttp apply` leaves an empty `.timewarp/` directory on disk. Git does not track empty directories, so the commit holds no trace of it.

## Results

This moves the repository's TimeWarp tool config and Ganda audit baselines from `.timewarp/` to `.tools/timewarp/` under repo change spec tools-timewarp-paths, revision 2. The commit holds three moves. `.timewarp/dev.jsonc` goes to `.tools/timewarp/dev-cli/dev.jsonc`. `.timewarp/suppression-baseline.json` and `.timewarp/line-cap-baseline.json` go to `.tools/timewarp/ganda/audit/`. Each is a 100% rename with the same bytes and mode. Two `.editorconfig` comments and one `workflow-command.cs` comment named a moved file and now name its new path. No key, value, baseline entry, workflow filter, hook or package version changed. DevCli still classifies pull requests the same way, and the audit ratchets now read the canonical baselines.

### How to validate

Smoke:

- `git show -M --summary HEAD~1`: three renames at 100% plus the three comment lines.
- `ls .timewarp` shows no tracked file. `git ls-files .tools` lists the three canonical files.
- `bash -c 'source /tmp/ttp-timewarp-flexbox.sh && ttp check'` (script from timewarp-flow blob `0e503cd45e4fc1e161820052f57c73676cb2a9af`) prints `check: pass`.
- `ganda repo audit --verbose` passes with 90 analyzer suppressions, none above the baseline.

Expect: CI on the pull request runs the full build. The classifier prints `Build path changed: .timewarp/dev.jsonc. Full build.` and does not skip it as docs-only.

Gates (run once on the committed tree):

- `./bin/dev build`: exit 0, 0 warnings, 0 errors.
- Test files: none. The change touches no test file. The one code edit is a comment in `tools/dev-cli/endpoints/workflow-command.cs`, and no test file names `WorkflowCommand`, so no test file covers it. CI runs the full suite.
- `ganda repo audit --fix`: exit 0, `pass: 46 passed, 0 failed, 0 warnings`. It changed no tracked file.

### Migration evidence

```text
Spec: tools-timewarp-paths revision 2, sha256 1f9d7f453f3db99d3a0913feef6f1dd1ca35f7bbe73192802b8f5ae5082f5161
Plan:
plan .timewarp/dev.jsonc -> .tools/timewarp/dev-cli/dev.jsonc: legacy-only => move
plan .timewarp/ganda.jsonc -> .tools/timewarp/ganda/ganda.jsonc: missing => none
plan .timewarp/suppression-baseline.json -> .tools/timewarp/ganda/audit/suppression-baseline.json: legacy-only => move
plan .timewarp/line-cap-baseline.json -> .tools/timewarp/ganda/audit/line-cap-baseline.json: legacy-only => move
plan .timewarp/source-comments-baseline.json -> .tools/timewarp/ganda/audit/source-comments-baseline.json: missing => none
plan .timewarp/region-annotations-baseline.json -> .tools/timewarp/ganda/audit/region-annotations-baseline.json: missing => none
Checks:
- P1 ran: ganda 1.0.0-beta.40+22ec1a3cceac32d267826486346bf9ffc28bad68; merge-base --is-ancestor 23859d8d exit 0
- P2 ran: Directory.Packages.props pins TimeWarp.Nuru.DevCli 4.0.0-beta.26
- P3 ran: origin/HEAD a256eaa tracks .timewarp/dev.jsonc 100644 b6ed6029, .timewarp/line-cap-baseline.json 100644 eaa99de5, .timewarp/suppression-baseline.json 100644 04882841; nothing under .tools
- P4 n/a: ganda.jsonc is not tracked at either path
- P5 ran: scratch detached worktree at 0f8aa25, DEV=claimed bin/dev, from root and source/: readme.md pull_request build (buildPaths entry read), test/ file pull_request build (buildPaths entry read), kanban-only pull_request skip, kanban-only push build; no conflict warning, no "could not be read"; dev.jsonc declares no nonBuildPaths
- P6 ran: ganda repo audit --verbose passes (44 passed, 1 vscode-window-icon warning); analyzer-suppressions 90, none above baseline; source-file-line-cap pass; source-comments skip (off until [ganda.audit] source-comments.include); region-annotations pass
- P7 ran: ttp refs: .editorconfig:429 and :436 (comments naming .timewarp/line-cap-baseline.json); tools/dev-cli/endpoints/workflow-command.cs:19 (comment naming .timewarp/dev.jsonc)
- P8 ran: ttp triggers exit 0; workflow.yml pull_request runs for every legacy path (no-filter); workflow.yml push skips every legacy path (paths filter lists neither namespace)
- P9 source review: .editorconfig:429, :436 and workflow-command.cs:19 are comments (replace with canonical path); no => needs .tools/** line; no stopping match; ganda.jsonc not tracked, so no worktree.onCreate (audit: worktree.onCreate is not declared)
- Q1 ran: ttp check: three canonical files keep mode and blob from origin/HEAD; check: pass
- Q2 ran: git diff -M --stat origin/HEAD...HEAD: three renames at 100% (0 line changes), .editorconfig 2 comment lines, workflow-command.cs 1 comment line; kanban task.md and work.md from the task's own kanban commits
- Q3 n/a: ganda.jsonc is not tracked
- Q4 ran: scratch detached worktree at the migration commit d98c0b3, from root and source/: the same decisions as P5 (readme build, test build, kanban skip, kanban push build); no conflict warning
- Q5 ran: Q4 ran in a linked scratch worktree from root and source/; in a `git clone --no-local` of the branch, readme.md pull_request build from root and kanban-only pull_request skip from source/; clone removed afterwards. The Q3 part is n/a (no ganda.jsonc)
- Q6 ran: ganda repo audit --verbose passes (46 passed); analyzer-suppressions 90, none above baseline; source-file-line-cap pass; source-comments skip; region-annotations pass (equal to P6); suppression probe (#pragma warning disable CA1822 appended to YGEnums.cs) fails analyzer-suppressions naming .tools/timewarp/ganda/audit/suppression-baseline.json; line-cap probe (10 lines appended to YGEnums.cs) fails source-file-line-cap "516 lines, baseline 506"; each probe reverted, git status clean
- Q7 ran: origin/HEAD a256eaa -> commit holding only the ttp apply result: pull_request build ("Build path changed: .timewarp/dev.jsonc"), push build; migration commit -> probe changing only .tools/timewarp/ganda/audit/suppression-baseline.json: pull_request build ("Build path changed: .tools/timewarp/ganda/audit/suppression-baseline.json")
- Q8 ran: ttp triggers exit 0; workflow.yml pull_request runs for every canonical path, push skips every canonical path; legacy decisions equal P8
- Q9 n/a: worktree.onCreate is not declared
- Q10 host: see the walk's audit and the pull request checks
- Q11 after merge: Flow 273. Push skips the moved paths in both namespaces (Q8), so a merge commit that changes only them starts no push run
```

### Review disposition

Round 1, general, effort 1 — accepted-exceptions. Zero bugs, zero suggestions, one nit (M1, wontfix), zero open or fixed. The three moves preserve bytes and modes. The remaining product edits only update comments.

M1 is accepted because Q1 and Q2 already establish the moves. The host added a commit, so the smoke command's relative revision now selects the results commit. Use `git show -M --stat --patch d98c0b3` to see the renames and changed comments directly.

See `review/review-framework.md`, `review/round-1/merged.md` and `review/round-1/verdict.json`.

## Session

- General review, round 1, effort 1, Codex session 01a297d2-78e0-7b32-9a69-60b09649b686, uncapped. The references helper checked active path references.

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 17e83d38-886d-45a6-97a6-51737bf35447, max-turns 500, Done — 2026-12-21T08:57:42Z
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-21T08:58:57Z
