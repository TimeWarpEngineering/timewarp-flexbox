# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: b8a00cb4c451c46451fa6cc571757ea86eda20bc..b5d185e73bd9a8634219ed0d0fdaa075078ea3f8
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: .editorconfig:463

Opportunity (deletion). The change removes LayoutHelpersTests.cs from line-cap-baseline.json but leaves the paired TWA0038 override (.editorconfig lines 463-464, max_lines = 509). Trigger (produced, present in this tree): the file is now 389 lines and has no baseline entry, yet the build still allows it 509 lines. The comment above these overrides says they serve the baselined files and that every other file keeps 500. Impact: the two halves of the shrink-only ratchet disagree, and Results says the obsolete line-cap entry was removed when only half of it was. Fix: delete the [test/timewarp-flexbox-tests/algorithm/LayoutHelpersTests.cs] section and its max_lines line from .editorconfig. The CalculateLayoutTests.cs and FlexDistributionTests.cs overrides also have no baseline entry; they predate this change and are not required here. Recurrence: a proposed ganda repo audit check that every TWA0038 max_lines override has a matching baseline entry.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-flexbox/algorithm/LayoutHelpers.cs:16

Opportunity. The Design region for CalculateAvailableInnerDimension still says 'apply min and max', which reads as the old, wrong order and does not record that the order matters. Trigger (produced): anyone reading the Design region as the intent for this method. Impact: the rule this task restores is missing from the file's stated intent, while Yoga states it in a comment at the same place (max overrides the predefined value, min overrides both). Fix: change the wording to say the maximum is applied first and then the minimum, so the minimum wins when they conflict. Recurrence: the new CalculateAvailableInnerDimensionShouldPreferMinimumWhenItExceedsMaximum test already guards the behavior.

## Reviewer summary

Round 1 review of task 180 at b5d185e. Both product fixes are correct: I compared them with CalculateLayout.cpp at Yoga d0396793b301, and the constraint order (maximum, then minimum) and the generation record in the single-child shortcut both match upstream. The two new regression tests would fail on the old code, judged by reading rather than by running them. The test extraction moved seven tests unchanged and added one.

Two small findings are open. M1: the line-cap baseline entry for LayoutHelpersTests.cs was removed, but its matching 509-line override in .editorconfig was left behind. M2: the Design region in LayoutHelpers.cs still says "apply min and max" and does not state the order this task fixes.

I ran no build, tests or audit. The recorded results cover the build, three filtered test classes and the audit; the full suite is left to CI. The implementer restatement matches the task, so no misread was recorded. I added a short review note to Results in work.md. The disposition waits for the fix pass.

## Reviewer detail

fix pass needed for open findings M1, M2
