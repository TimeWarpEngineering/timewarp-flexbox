# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 8718f22a6af7286d7219c933999837bd0719ed0a..59e06988a8873d0c7986b747fe04e91be6811216
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 2 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-flexbox/algorithm/CalculateLayout.cs:10

Opportunity. No Design region says that Yoga's events are left out on purpose. Trigger (produced): someone porting a later Yoga fix compares this file with CalculateLayout.cpp, which still has the event publishes, layoutMarkerData and LayoutPassReason, while AGENTS.md says to preserve Yoga's logic. Impact: they may spend time on the difference or port the events back. Fix: add one Design line saying Yoga's events are not ported and that diagnostics, if wanted, use EventSource or ActivitySource. Recurrence: the Design line itself. Wontfix rationale: the events were internal, so no caller sees a difference, and tasks 174 (T11, RR-node-05) and 183 record the decision.

### M2 — Severity: nit — Status: wontfix

- Axis: general
- Location: .editorconfig:460

Opportunity. The TWA0038 line limit for FlexDistributionTests.cs is 554, but the file has 133 lines, and the comment above these entries says max_lines is the recorded count. Trigger (produced): the file grows past the normal 500-line cap. Impact: the build allows up to 554 lines. Fix: delete the entry so the default cap of 500 applies. Recurrence: an audit check that a max_lines entry equals the file's line count. Wontfix rationale: the entry was already out of date before this task (137 lines), and line-cap-baseline.json has no entry for this file, so the task's baseline rule is met.

## Reviewer summary

The event system is fully removed and the layout logic is unchanged. I found no bugs, and nothing is open.

What I checked, by reading the diff and searching the tree:
- `event/Event.cs`, `EventTests.cs`, all nine publish calls, and the two event-only parameters are gone. No reference to `YogaEvent`, `LayoutData` or `LayoutPassReason` remains in source or tests.
- The deleted code only fed the event counters. Cache lookup, cache writes, dirty handling and return values are the same as before.
- The five lowered line limits match the real file lengths in both `.editorconfig` and the audit baseline.
- The two surviving tests that relied on event counters now count calls directly and still expect exactly one. The deleted tests covered only the removed types and parameters.
- The implementer's restated goal matches the task.

Two nits are recorded as wontfix, so the disposition is accepted-exceptions:
- M1: no Design region says Yoga's events are left out on purpose.
- M2: `.editorconfig` has an out-of-date line limit for `FlexDistributionTests.cs`, which predates this task.

I ran no build, tests or audit. The implementer recorded a clean build, 54 passing focused tests and a passing audit. They did not run the full test suite, so CI is the first full run of this change. The branch is 8 commits behind master, but those commits only touch kanban files and a trial merge had no conflicts.
