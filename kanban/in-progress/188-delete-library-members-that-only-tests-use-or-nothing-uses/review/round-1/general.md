# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 91c3f8e87253e0168f2c87399f47a43d2e5b9cd2..b77fa69d9fa7b464a4923f38a2fb50645ec8dbbd
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: source/timewarp-flexbox/numeric/Comparison.cs:103

Opportunity. This change leaves behind new members that only tests use, or nothing uses, which is what the task removes. Trigger (produced): LayoutResults.Equals was the only production caller of Comparison.InexactEquals(float[], float[]) at Comparison.cs:121, which is the only caller of the ReadOnlySpan<float> overload at line 103. Both are public, and now only four ComparisonTests cases call them. LayoutResults.Equals was also the only user of CachedMeasurement equality (node/CachedMeasurement.cs:35-74: IEquatable, Equals, GetHashCode, == and !=). A search of source and test finds no remaining caller. DefaultCachedMeasurement in the same struct (line 25) also has no caller; that was already true before this change. Impact: dead code stays, including two public overloads that task 190 would then put in the public API baseline. Fix: delete the two InexactEquals overloads and the four InexactEqualsArrays* tests (ComparisonTests.cs:125-151), the CachedMeasurement equality members and interface, and DefaultCachedMeasurement. Keep the float and double overloads, which layout uses. Recurrence: the public API baseline planned in task 190 covers the public overloads.

### M2 — Severity: suggestion — Status: open

- Location: source/timewarp-flexbox/node/Node.cs:111

Opportunity. The rename of the public Node.GetChildCount() to ChildCount has a real org caller that the task record does not name. Trigger (produced): timewarp-terminal master, source/timewarp-terminal-layout/layout-engine.cs:310, has `int childCount = node.GetChildCount();`. Its Directory.Packages.props:17 pins TimeWarp.Flexbox 2.0.0-beta.5, so it works today and fails to compile when it moves to the version with this change. The rename is not in the task's deletion list, and task 174's recommendations.md says timewarp-terminal uses no member these tasks remove, so whoever does the bump would not expect it. Impact: an unexpected build break in the downstream bump. Fix: keep the rename, since CA1024 asks for a property and breaking changes are allowed. Name this caller, its file and line, and the one-line replacement `node.ChildCount` in ## Results of work.md, so the bump to the next beta includes the edit. No compatibility shim is needed. Recurrence: the public API baseline in task 190 makes a public rename visible in the diff.

## Reviewer notes

Reviewed the full diff from master to b77fa69, including source, tests, baselines, .editorconfig, docs and the dev CLI help text. Compared it with the task, the restatement, T16 and findings RR-style-02, RR-style-05, RR-style-09 and RR-node-10.

Completeness: Style, LayoutResults and LayoutableChildren equality, YGValue with its conversions and utilities, ToCssString, BitCount and BitWidth, both length extension classes, StyleLength.InexactEquals, FloatOptional.Zero and ILayoutableNode are gone. No references remain in source, tests, samples or runfiles. StyleSizeLength.InexactEquals correctly stays because Node.cs:540 uses it. The SmallValueBuffer and StyleValueHandle parts are left for task 189 as required.

Correctness: the enumerator has the same steps as before, with the interface calls and casts replaced by direct Node access. Style.Display is what the old GetDisplay returned. No production code compared Style or LayoutResults values, so moving to reference equality changes no layout behavior.

Tests: LayoutableChildrenTests keeps every iteration case on real nodes, and only the equality cases went. The removed default-value and dirtied tests are covered by DefaultValuesTests, DirtiedTests and the remaining ResolveFlexGrow, ResolveFlexShrink and box-sizing cases in NodeTests. No check was weakened.

Design text: Errata.Classic is every flag except StretchFlexBasis, and the FloatOptional statement about default is accurate.

Baselines: the line caps for Node.cs (861) and Style.cs (736) match the files, the removed entries are under the cap, and one suppression entry was dropped.

The search for leftovers and outside callers produced M1 (newly unused comparison members) and M2 (a timewarp-terminal caller of the renamed method). The implementer's recorded build, focused tests and audit cover the change. I ran none of those gates and no targeted command was needed.
