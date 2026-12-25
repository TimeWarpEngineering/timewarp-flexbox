# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 7e2d3ff28b5b5203b969d2d058a28150a4e513cf..2b23a6953da3fd15c4d63714cbd0e4dfb27dd07c
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: nit — Status: open

- Location: test/timewarp-flexbox-tests/algorithm/ScaleChangeTests.cs:8

Opportunity. The Design region says "Changing the point scale factor bumps the config version, so a differing config re-lays out while a functionally identical one reuses the cache." This change deletes Config.Version and makes PointScaleFactor init-only, so the mechanism it describes no longer exists. Trigger (produced): anyone reading this file's Design region, which counts as intent evidence, at the reviewed commit. Impact: it points readers to a version counter that is gone and hides the new rule that callers build a new config and call SetConfig on each affected node. Fix: replace the line with, for example, "Configs are fixed at construction. SetConfig with a different point scale factor or errata dirties the node, so it is laid out again; a functionally identical config reuses the cache." Recurrence: none worth adding; a search for the deleted member's name in Design regions finds this case.

## Reviewer notes

Reviewed the full diff against master, plus the code it reaches: Node.SetConfig, MarkDirtyAndPropagate, clone, reset and layout copy paths, the CalculateLayoutInternal cache check, logging and assertions, and uses in the readme, skill, samples and benchmarks.

Correctness: with init-only settings, a node's layout settings can change only through SetConfig. SetConfig compares the old and new settings and dirties the node and its owners when they differ. A dirty node is visited in the next layout pass, so the removed version comparison is not needed. This also closes RR-node-04, where two config changes could leave a cached layout in place. A compatible replacement leaves the node clean and keeps the cache. The places that clear the dirty flag outside a normal layout also reset the layout results, so they do not depend on the version. Config.Default can no longer be changed (RR-node-08), and the callbacks are typed (RR-node-09).

Callers: no use of the removed mutators or old callback signatures remains in the repository. The readme and skill examples already use object initializers.

Tests: the removed tests covered only deleted members. The scale and errata tests now build a new config and call SetConfig on every node, and their expected values are unchanged. The compatible-config test still expects one measure call.

Audit limits: every changed entry was lowered or removed.

Record: work.md covers the change with a build, class-filtered tests for all ten changed test files, and an audit. The goal restatement matches the task, so there is no misread to record.

Observation, not a finding: the Config(YogaLogHandler) constructor now overlaps the init property. It still has a use, because it sets the handler before PointScaleFactor is validated, so a fatal message reaches the custom logger whatever the initializer order.

Conclusion: sound change with one stale Design comment to fix (M1).
