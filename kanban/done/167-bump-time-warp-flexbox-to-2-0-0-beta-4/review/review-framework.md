# Review framework — task 167

**Date:** 2026-12-09
**Host task:** kanban/in-progress/167-bump-time-warp-flexbox-to-2-0-0-beta-4/
**Diff scope:** branch `task/167-bump-time-warp-flexbox-to-2-0-0-beta-4` vs merge-base `e8078bf` (local `master`). Three commits. The product change is `<Version>` in `source/Directory.Build.props`. Kanban moves the card from `to-do/` to `in-progress/` and records Results.
**Plan / brief:** `## Goal (implementer restatement)` and the original task in `task.md`. Set `<Version>` to `2.0.0-beta.4`. Change no other product file. Do not cut the release; that waits for master after this merges.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review oracle `01a25a00-ee14-7261-b46a-76f022e569e5` (grok, reviewer-grok, grok-4.7). Implementer session `dd465347-d185-4629-a7d1-cee833e39ce2` (claude, implementer-claude).

## Budget (by-diff)

- Lines changed: 81
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/` and the task kitchen (`task.md` Results, Session, Learnings; `review/`)
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
