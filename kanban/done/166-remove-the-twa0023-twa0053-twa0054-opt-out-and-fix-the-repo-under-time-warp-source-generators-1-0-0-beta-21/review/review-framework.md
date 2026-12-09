# Review framework — task 166

**Date:** 2026-12-09
**Host task:** kanban/in-progress/166-remove-the-twa0023-twa0053-twa0054-opt-out-and-fix-the-repo-under-time-warp-source-generators-1-0-0-beta-21/
**Diff scope:** branch `task/166-remove-the-twa0023-twa0053-twa0054-opt-out-and-fix` vs `master` (merge-base `62fa953`). Commits `e41afa1`, `ceb7bc3`, `1b760a5`, `d0fe076`. 136 files, +34948 / −38968.
**Plan / brief:** Update the seven outdated dev-only packages first, then remove the TWA0023, TWA0053, and TWA0054 opt-out and fix what those rules and the newer analyzers report. CS1591 choice and any shipped public API renames go in Results.
**Effort:** 3 (general only)
**Reviewer roster:** general
**Session IDs:** review grok `01a25947-6f3f-7541-b913-188763a1d23a` (2026-12-09). Implementer session is on `task.md`.

## Budget (by-diff)

- Lines changed: 73916
- Effort: 3
- TCB hits: none
- Roster axes: general
- Turn cap: 200 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
