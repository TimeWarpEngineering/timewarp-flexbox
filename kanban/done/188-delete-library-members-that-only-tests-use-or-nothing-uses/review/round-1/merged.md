# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 91c3f8e87253e0168f2c87399f47a43d2e5b9cd2..b77fa69d9fa7b464a4923f38a2fb50645ec8dbbd
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 2 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-flexbox/numeric/Comparison.cs:103

Opportunity. This change leaves behind new members that only tests use, or nothing uses, which is what the task removes. Trigger (produced): LayoutResults.Equals was the only production caller of Comparison.InexactEquals(float[], float[]) at Comparison.cs:121, which is the only caller of the ReadOnlySpan<float> overload at line 103. Both are public, and now only four ComparisonTests cases call them. LayoutResults.Equals was also the only user of CachedMeasurement equality (node/CachedMeasurement.cs:35-74: IEquatable, Equals, GetHashCode, == and !=). A search of source and test finds no remaining caller. DefaultCachedMeasurement in the same struct (line 25) also has no caller; that was already true before this change. Impact: dead code stays, including two public overloads that task 190 would then put in the public API baseline. Fix: delete the two InexactEquals overloads and the four InexactEqualsArrays* tests (ComparisonTests.cs:125-151), the CachedMeasurement equality members and interface, and DefaultCachedMeasurement. Keep the float and double overloads, which layout uses. Recurrence: the public API baseline planned in task 190 covers the public overloads.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-flexbox/node/Node.cs:111

Opportunity. The rename of the public Node.GetChildCount() to ChildCount has a real org caller that the task record does not name. Trigger (produced): timewarp-terminal master, source/timewarp-terminal-layout/layout-engine.cs:310, has `int childCount = node.GetChildCount();`. Its Directory.Packages.props:17 pins TimeWarp.Flexbox 2.0.0-beta.5, so it works today and fails to compile when it moves to the version with this change. The rename is not in the task's deletion list, and task 174's recommendations.md says timewarp-terminal uses no member these tasks remove, so whoever does the bump would not expect it. Impact: an unexpected build break in the downstream bump. Fix: keep the rename, since CA1024 asks for a property and breaking changes are allowed. Name this caller, its file and line, and the one-line replacement `node.ChildCount` in ## Results of work.md, so the bump to the next beta includes the edit. No compatibility shim is needed. Recurrence: the public API baseline in task 190 makes a public rename visible in the diff.

## Reviewer summary

I reviewed task 188 at b77fa69 against the task, the implementer restatement, recommendation T16 and the four source findings. The requested deletions are complete, and the restatement matches the task, so there is no misread to record.

LayoutableChildren keeps the same traversal steps over Node, and its rewritten tests keep every iteration case on real trees. The deleted NodeTests cases are covered by DefaultValuesTests, DirtiedTests and the remaining NodeTests cases. Both Design statements are now correct, and the audit baselines only shrink.

Two suggestions are open:
- M1: removing LayoutResults equality leaves more unused code of the kind this task deletes. The public array and span overloads of Comparison.InexactEquals now have only test callers. CachedMeasurement equality now has no callers.
- M2: GetChildCount() became ChildCount, and timewarp-terminal calls the old name. It pins 2.0.0-beta.5, so nothing breaks today, but it will not compile when it moves to the next version. The task record does not name that caller.

I ran no build, tests or audit. The recorded Results cover the build, focused test filters and audit; the full suite is left to CI. I did not edit any files.

## Reviewer detail

fix pass needed for open findings M1 M2
