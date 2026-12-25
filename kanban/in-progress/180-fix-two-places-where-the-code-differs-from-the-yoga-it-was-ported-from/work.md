## Goal (implementer restatement)

Fix two places where the code differs from the Yoga it was ported from.

- In `LayoutHelpers.cs:92-102`, apply the maximum first and then the minimum.
- In `FlexBasis.cs:331-334`, record the generation when the single-child shortcut sets the basis.
- Test with a minimum above the maximum.
- Test that repeats layout with `WebFlexBasis` on.
- Do not run beside task 175, task 195, task 185.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.

## Session

2026-12-25, task 180. Checked task 174 recommendation T7, findings RR-algorithm-03 and RR-algorithm-04 and their disposition against the current port. [Yoga d0396793b301](https://github.com/facebook/yoga/blob/d0396793b301/yoga/algorithm/CalculateLayout.cpp) applies the maximum before the minimum and records the generation before writing the zero basis.

The first build reported TWA0038 because LayoutHelpersTests.cs was already at its 509-line limit. Moved its inner-dimension test group to AvailableInnerDimensionTests.cs and removed the obsolete line-cap entry.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T16:39:23Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 6757165f-24ee-45fd-809b-a3a8711dfacd, max-turns 120, artifacts verdict.json — 2026-12-25T16:40:52Z

## Results

The port now applies the maximum before the minimum when calculating the space available to children. When a single flexible child gets a zero basis, the shortcut records the current layout generation. Regression tests cover conflicting constraints and repeated layout with WebFlexBasis enabled.

### How to validate

Smoke the three Fixie classes below in order. Expect an inner width of 90 with minimum 100, maximum 50 and 10 of padding and border. When the available width changes from 100 to 200, expect the child's basis to stay zero and its generation to match the new layout pass.

These files are Fixie classes without standalone runfile guards. The CLI supports filters, so the checks used class filters. CI runs the full suite.

- `./bin/dev build` passed with 0 warnings and 0 errors after the test extraction.
- AvailableInnerDimensionTests.cs — `./bin/dev test --filter 'AvailableInnerDimensionTests.*'` passed 8 tests.
- LayoutHelpersTests.cs — `./bin/dev test --filter 'LayoutHelpersTests.*'` passed 23 tests.
- RelayoutTests.cs — `./bin/dev test --filter 'RelayoutTests.*'` passed 5 tests.
- `ganda repo audit --fix` passed 45 checks with 0 failures and 1 warning about the separate live task 182.

### Review

Round 1 (effort 2, `general`; claude-opus-5-6) reviewed b5d185e against Yoga d0396793b301. Both product fixes match upstream. Two findings are open, so there is no disposition yet: M1 (suggestion), the leftover `LayoutHelpersTests.cs` line limit in `.editorconfig`, and M2 (nit), the constraint order in the `LayoutHelpers.cs` Design region. Details are under `review/round-1/`.

## Review

- Round 1: Blocked — open M1, M2
