# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 2b23a6953da3fd15c4d63714cbd0e4dfb27dd07c..f00994176289768930de25ef73ddcbe945aa9643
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
| nit | 0 | 1 | 0 |

## Issues


### M1 — Severity: nit — Status: fixed

- Axis: general
- Location: test/timewarp-flexbox-tests/algorithm/ScaleChangeTests.cs:8

Opportunity. The Design region described a scale change bumping the config version, which this task deletes. Fixed in 880847c: the comment now says configs are immutable, SetConfig is called on each affected node, a different point scale factor or errata marks the node dirty, and an equivalent config preserves the cached layout. This matches Node.SetConfig and Config.ConfigUpdateInvalidatesLayout.

## Reviewer summary

Round 2 review of task 184 at f009941. M1 is fixed, there are no new findings, and the disposition is clean.

The only product change since round 1 is the Design comment at the top of ScaleChangeTests.cs. It no longer mentions the deleted config version. It now says configs are immutable, that callers use SetConfig on each affected node, and when the cached layout is kept or dropped. I checked those statements against Node.SetConfig and Config.ConfigUpdateInvalidatesLayout, and they are correct. A search of source and test found no other mention of the old version mechanism.

I ran no build, tests or audit. work.md records that after the fix the build was clean, the three ScaleChangeTests cases passed and all 46 audit checks passed. The full test suite was not run locally and is left to CI. The branch was 4 commits behind the local copy of master when I checked, without a fetch. I added the round 2 result and the clean disposition to work.md and left it unstaged for the host.
