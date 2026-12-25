# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 3394a21d6aeb7b8801843859b088422f345ebd38..2e2cf78ee6d42daa56f12631e7656ea8cfa7ab39
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 3 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-flexbox/algorithm/CalculateLayout.cs:10

Opportunity. No Design region says that Yoga's events are left out on purpose. Trigger (produced): someone porting a later Yoga fix compares this file with CalculateLayout.cpp, which still has the event publishes, layoutMarkerData and LayoutPassReason, while AGENTS.md says to preserve Yoga's logic. Impact: they may spend time on the difference or port the events back. Fix: add one Design line saying Yoga's events are not ported and that diagnostics, if wanted, use EventSource or ActivitySource. Recurrence: the Design line itself. Wontfix rationale: the events were internal, so no caller sees a difference, and tasks 174 (T11, RR-node-05) and 183 record the decision. Unchanged in round 2.

### M2 — Severity: nit — Status: wontfix

- Axis: general
- Location: .editorconfig:460

Opportunity. The TWA0038 line limit for FlexDistributionTests.cs is 554, but the file has 133 lines, and the comment above these entries says max_lines is the recorded count. Trigger (produced): the file grows past the normal 500-line cap. Impact: the build allows up to 554 lines. Fix: delete the entry so the default cap of 500 applies. Recurrence: an audit check that a max_lines entry equals the file's line count. Wontfix rationale: the entry was already out of date before this task (137 lines), and line-cap-baseline.json has no entry for this file, so the task's baseline rule is met. Unchanged in round 2.

### M3 — Severity: nit — Status: wontfix

- Axis: general
- Location: .editorconfig:448

Opportunity. The TWA0038 line limit for Node.cs is 950, but the merged file has 874 lines. The merge lowered line-cap-baseline.json to 874 and left .editorconfig alone, while the comment there says max_lines is the recorded count. Trigger (produced): Node.cs grows again after this merge. Impact: the build allows up to 76 more lines, so only the audit baseline records the exact limit. Fix: set the entry to 874. Recurrence: the same audit check proposed in M2, that a max_lines entry equals the file's line count. Wontfix rationale: task 182 left the same 76-line gap on master (954 against 878), this branch did not widen it, and the audit baseline this task must lower is exact.

## Reviewer summary

The merge of origin/master is correct and nothing is open. Round 2 covered only what changed since round 1: merge commit 1877249, which brings in task 182, and the kanban commit after it.

What I checked, by reading the diffs and searching the tree:
- The only conflict was the Node.cs entry in the audit line-cap baseline. It was resolved to 874, which is the merged file's real length.
- Against master, Node.cs differs only by the two removed event publishes, so task 182's attach and detach changes are intact. The merge changed no source or test file by hand.
- No reference to YogaEvent, LayoutData or LayoutPassReason remains outside the kanban and agent notes folders, and there are no conflict markers.
- The restated goal still matches the task.

There is one new nit, M3, recorded as wontfix: .editorconfig still allows 950 lines for Node.cs, which now has 874. Task 182 left the same gap on master. M1 and M2 are unchanged, so the disposition is accepted-exceptions with three nits.

I ran no build, tests or audit. After the merge, the implementer recorded a clean build, passing focused node and measurement tests, and a passing audit. The full suite is left to CI. CI on PR 42 (https://github.com/TimeWarpEngineering/timewarp-flexbox/pull/42) was still running on the merge commit when I checked, and GitHub reported the PR as mergeable. Master is two commits ahead, and both only touch kanban files.

I updated the review disposition in work.md and review/disposition.md and left both unstaged for the host.
