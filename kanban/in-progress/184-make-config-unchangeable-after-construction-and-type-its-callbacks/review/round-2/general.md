# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 2b23a6953da3fd15c4d63714cbd0e4dfb27dd07c..f00994176289768930de25ef73ddcbe945aa9643
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: fixed

- Location: test/timewarp-flexbox-tests/algorithm/ScaleChangeTests.cs:8

Opportunity. The Design region described a scale change bumping the config version, which this task deletes. Fixed in 880847c: the comment now says configs are immutable, SetConfig is called on each affected node, a different point scale factor or errata marks the node dirty, and an equivalent config preserves the cached layout. This matches Node.SetConfig and Config.ConfigUpdateInvalidatesLayout.

## Reviewer notes

Reviewed the delta 2b23a69..f009941. It contains one product change, a one-line Design comment in ScaleChangeTests.cs, plus kitchen files.

The new comment is accurate. Node.SetConfig calls MarkDirtyAndPropagate when Config.ConfigUpdateInvalidatesLayout reports a difference in errata, enabled experiments, point scale factor or web defaults, and otherwise only swaps the config, so the cached layout stays. The comment names scale factor and errata, the two settings this file tests. The tests call SetConfig on each node, as the comment says.

A search of source and test found no other mention of the config version mechanism. work.md records a build, the ScaleChangeTests run and an audit after the fix, which covers this delta. The goal restatement still matches the task, so there is no misread to record.

Conclusion: M1 is fixed and there are no new findings.
