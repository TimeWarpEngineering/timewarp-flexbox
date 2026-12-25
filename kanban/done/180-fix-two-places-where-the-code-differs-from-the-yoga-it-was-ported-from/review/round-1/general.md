# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: b8a00cb4c451c46451fa6cc571757ea86eda20bc..b5d185e73bd9a8634219ed0d0fdaa075078ea3f8
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: .editorconfig:463

Opportunity (deletion). The change removes LayoutHelpersTests.cs from line-cap-baseline.json but leaves the paired TWA0038 override (.editorconfig lines 463-464, max_lines = 509). Trigger (produced, present in this tree): the file is now 389 lines and has no baseline entry, yet the build still allows it 509 lines. The comment above these overrides says they serve the baselined files and that every other file keeps 500. Impact: the two halves of the shrink-only ratchet disagree, and Results says the obsolete line-cap entry was removed when only half of it was. Fix: delete the [test/timewarp-flexbox-tests/algorithm/LayoutHelpersTests.cs] section and its max_lines line from .editorconfig. The CalculateLayoutTests.cs and FlexDistributionTests.cs overrides also have no baseline entry; they predate this change and are not required here. Recurrence: a proposed ganda repo audit check that every TWA0038 max_lines override has a matching baseline entry.

### M2 — Severity: nit — Status: open

- Location: source/timewarp-flexbox/algorithm/LayoutHelpers.cs:16

Opportunity. The Design region for CalculateAvailableInnerDimension still says 'apply min and max', which reads as the old, wrong order and does not record that the order matters. Trigger (produced): anyone reading the Design region as the intent for this method. Impact: the rule this task restores is missing from the file's stated intent, while Yoga states it in a comment at the same place (max overrides the predefined value, min overrides both). Fix: change the wording to say the maximum is applied first and then the minimum, so the minimum wins when they conflict. Recurrence: the new CalculateAvailableInnerDimensionShouldPreferMinimumWhenItExceedsMaximum test already guards the behavior.

## Reviewer notes

Reviewed the full branch diff, the surrounding FlexBasis.cs and LayoutHelpers.cs code, the callers of CalculateAvailableInnerDimension, every use of ComputedFlexBasisGeneration, the audit baseline with its .editorconfig counterpart, and the recorded Results. Compared both changes with yoga/algorithm/CalculateLayout.cpp at d0396793b301. Upstream computes max(min(available, maxInner), minInner), which the reordered code now follows, and it calls setLayoutComputedFlexBasisGeneration before writing the zero basis, as the port now does. The conflict test (available 40, minimum 100, maximum 50, padding and border 10) gives 90 now and gave 40 under the old order. The relayout test compares the child's generation with the root's after each of two passes; without the fix the shortcut never set it. The moved tests are unchanged and no assertion was weakened. Task 175 is done, and tasks 185 and 195 are not in progress, so the concurrency constraint holds. The restatement matches the task. The recorded validation covers the changed classes with filtered runs and leaves the full suite to CI. Conclusion: behavior is correct; two small cleanups remain, a leftover line-limit override and a Design region that does not state the constraint order.
