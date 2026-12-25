# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 8718f22a6af7286d7219c933999837bd0719ed0a..59e06988a8873d0c7986b747fe04e91be6811216
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-flexbox/algorithm/CalculateLayout.cs:10

Opportunity. No Design region says that Yoga's events are left out on purpose. Trigger (produced): someone porting a later Yoga fix compares this file with CalculateLayout.cpp, which still has the event publishes, layoutMarkerData and LayoutPassReason, while AGENTS.md says to preserve Yoga's logic. Impact: they may spend time on the difference or port the events back. Fix: add one Design line saying Yoga's events are not ported and that diagnostics, if wanted, use EventSource or ActivitySource. Recurrence: the Design line itself. Wontfix rationale: the events were internal, so no caller sees a difference, and tasks 174 (T11, RR-node-05) and 183 record the decision.

### M2 — Severity: nit — Status: wontfix

- Location: .editorconfig:460

Opportunity. The TWA0038 line limit for FlexDistributionTests.cs is 554, but the file has 133 lines, and the comment above these entries says max_lines is the recorded count. Trigger (produced): the file grows past the normal 500-line cap. Impact: the build allows up to 554 lines. Fix: delete the entry so the default cap of 500 applies. Recurrence: an audit check that a max_lines entry equals the file's line count. Wontfix rationale: the entry was already out of date before this task (137 lines), and line-cap-baseline.json has no entry for this file, so the task's baseline rule is met.

## Reviewer notes

Reviewed the whole diff from 8718f22a to 59e06988: seven algorithm files, Node.cs, the deleted Event.cs and EventTests.cs, three edited test files, .editorconfig and the line-cap baseline. Also read task 174 recommendation T11 and finding RR-node-05.

Correctness: the removed statements only published events or updated LayoutData counters. In CalculateLayoutInternal, the cache lookup, the measurement cache wrap-around, the generation count and the return value are unchanged. The removed layoutType calculation had no side effects. Both layout delegates and all their call sites dropped the same two parameters in the same positions.

Completeness: a search found no remaining event types in source, tests, samples, benchmarks or tools. The roadmap's planned 'event system' is about Razor component callbacks, not this code.

Tests: the measure-once assertions in FlexBasisTests and MeasureNodeTests now count calls directly and are as strict as before. The deleted null-argument and pass-reason tests covered only removed parameters.

Baselines: all five lowered limits equal the current file lengths, and none grew.

Record: the build, 54 focused tests and the audit are recorded as passing. The full suite is left to CI, and the record says so. No speed gain is claimed.

The goal restatement matches the task. Conclusion: approve, with two nits recorded as wontfix.
