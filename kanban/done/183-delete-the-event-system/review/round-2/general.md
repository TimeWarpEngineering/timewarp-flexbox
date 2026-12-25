# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 3394a21d6aeb7b8801843859b088422f345ebd38..2e2cf78ee6d42daa56f12631e7656ea8cfa7ab39
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-flexbox/algorithm/CalculateLayout.cs:10

Opportunity. No Design region says that Yoga's events are left out on purpose. Trigger (produced): someone porting a later Yoga fix compares this file with CalculateLayout.cpp, which still has the event publishes, layoutMarkerData and LayoutPassReason, while AGENTS.md says to preserve Yoga's logic. Impact: they may spend time on the difference or port the events back. Fix: add one Design line saying Yoga's events are not ported and that diagnostics, if wanted, use EventSource or ActivitySource. Recurrence: the Design line itself. Wontfix rationale: the events were internal, so no caller sees a difference, and tasks 174 (T11, RR-node-05) and 183 record the decision. Unchanged in round 2.

### M2 — Severity: nit — Status: wontfix

- Location: .editorconfig:460

Opportunity. The TWA0038 line limit for FlexDistributionTests.cs is 554, but the file has 133 lines, and the comment above these entries says max_lines is the recorded count. Trigger (produced): the file grows past the normal 500-line cap. Impact: the build allows up to 554 lines. Fix: delete the entry so the default cap of 500 applies. Recurrence: an audit check that a max_lines entry equals the file's line count. Wontfix rationale: the entry was already out of date before this task (137 lines), and line-cap-baseline.json has no entry for this file, so the task's baseline rule is met. Unchanged in round 2.

### M3 — Severity: nit — Status: wontfix

- Location: .editorconfig:448

Opportunity. The TWA0038 line limit for Node.cs is 950, but the merged file has 874 lines. The merge lowered line-cap-baseline.json to 874 and left .editorconfig alone, while the comment there says max_lines is the recorded count. Trigger (produced): Node.cs grows again after this merge. Impact: the build allows up to 76 more lines, so only the audit baseline records the exact limit. Fix: set the entry to 874. Recurrence: the same audit check proposed in M2, that a max_lines entry equals the file's line count. Wontfix rationale: task 182 left the same 76-line gap on master (954 against 878), this branch did not widen it, and the audit baseline this task must lower is exact.

## Reviewer notes

Reviewed the delta since round 1 (59e06988 to 2e2cf78e): the merge of origin/master at 3394a21, the CI conflict fix recorded in work.md, and the kanban commits.

Merge resolution: git's remerge diff shows only two files edited by hand, line-cap-baseline.json and this task's work.md. The Node.cs baseline value of 874 is master's 878 minus the four lines this task removes, and it equals the real file length. The other baseline entries this task lowered also still match their files.

Code: compared with master, Node.cs differs only by the two removed PublishNodeAllocation calls and their blank lines. Task 182's AttachChild, DetachChild, HasContentsChildren and IsReferenceBaseline changes came through unchanged, as did its tests. Task 182 does not touch the layout algorithm files, so the two tasks overlap only in Node.cs. A search found no leftover event types and no conflict markers.

Record: work.md records a clean build, the NodeTests, NodeChildTests and MeasureTests filters passing, and a passing audit, all after the merge. That covers the files the merge touched. The full suite is left to CI, which was still running when checked.

Earlier findings: M1 and M2 still apply as recorded and stay wontfix. One new nit, M3, notes the loose .editorconfig limit for Node.cs, which came from master.

The goal restatement matches the task. Conclusion: approve, with nothing open.
