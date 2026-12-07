# Review framework — task 165

**Date:** 2026-12-07
**Host task:** kanban/in-progress/165-adopt-time-warp-source-generators-1-0-0-beta-21-with-twa0023-twa0053-and-twa0054-off-until-the-cleanup-task/
**Diff scope:** branch `task/165-adopt-time-warp-source-generators-1-0-0-beta-21` vs `master` (merge-base `3b9c845`), 196 lines. The branch is 3 ahead and 1 behind `master`. The master-only commit is `e3ce057` (`land kanban 165`) and is outside this product diff.
**Plan / brief:** Bump `TimeWarp.SourceGenerators` to 1.0.0-beta.21 (or newer if nuget.org has it), put the three TWA0023 / TWA0053 / TWA0054 `severity = none` lines that name task 166 in `.editorconfig`, leave those findings for task 166, and bump other stale pins when they build clean.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review oracle grok session `aa39504d-caf6-497c-838f-7ceac5354c84` (2026-12-07). Implementer session `b4e1a541-67ab-4492-948c-5d2fd7983351` is recorded on the task.

## Budget (by-diff)

- Lines changed: 196
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
