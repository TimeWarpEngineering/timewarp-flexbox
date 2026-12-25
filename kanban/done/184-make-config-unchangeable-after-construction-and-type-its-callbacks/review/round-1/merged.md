# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 7e2d3ff28b5b5203b969d2d058a28150a4e513cf..2b23a6953da3fd15c4d63714cbd0e4dfb27dd07c
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: nit — Status: open

- Axis: general
- Location: test/timewarp-flexbox-tests/algorithm/ScaleChangeTests.cs:8

Opportunity. The Design region says "Changing the point scale factor bumps the config version, so a differing config re-lays out while a functionally identical one reuses the cache." This change deletes Config.Version and makes PointScaleFactor init-only, so the mechanism it describes no longer exists. Trigger (produced): anyone reading this file's Design region, which counts as intent evidence, at the reviewed commit. Impact: it points readers to a version counter that is gone and hides the new rule that callers build a new config and call SetConfig on each affected node. Fix: replace the line with, for example, "Configs are fixed at construction. SetConfig with a different point scale factor or errata dirties the node, so it is laid out again; a functionally identical config reuses the cache." Recurrence: none worth adding; a search for the deleted member's name in Design regions finds this case.

## Reviewer summary

Round 1 review of task 184 at 2b23a69. The code change is correct and matches both the task and the implementer's goal restatement; I found no bugs. One nit is open: the Design region at the top of ScaleChangeTests.cs still says a scale change bumps the config version, which this change deletes. It needs a one-line fix.

Config settings are now init-only, and Version and LayoutResults.ConfigVersion are gone with no code references left. SetConfig still drops a cached layout when a layout setting differs, by marking the node and its owners dirty. The clone and log callbacks now use Node and Config. The deleted tests only covered deleted members, and the audit line limits only went down.

I ran no build, tests or audit. I relied on the results recorded in work.md: a clean build, 173 focused tests passed and 46 audit checks passed. The full test suite was not run locally and is left to CI. I added the round 1 outcome to work.md; the final disposition waits on the fix.

## Reviewer detail

fix pass needed for open findings M1
