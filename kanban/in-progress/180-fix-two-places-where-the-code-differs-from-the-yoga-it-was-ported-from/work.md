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
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-25T16:46:04Z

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

### Round 1 fixes

M1 removed the obsolete 509-line override for LayoutHelpersTests.cs, restoring the default 500-line limit. M2 clarified that the maximum applies first and the minimum wins on conflict. These changes leave runtime behavior unchanged.

- `./bin/dev build` passed with 0 warnings and 0 errors.
- LayoutHelpersTests.cs — `./bin/dev test --filter 'LayoutHelpersTests.*'` passed 23 tests.
- AvailableInnerDimensionTests.cs — `./bin/dev test --filter 'AvailableInnerDimensionTests.*'` passed 8 tests.
- CalculateLayoutTests.cs — `./bin/dev test --filter 'CalculateLayoutTests.*'` passed 22 tests.
- FlexDistributionTests.cs — `./bin/dev test --filter 'FlexDistributionTests.*'` passed 5 tests.
- NodeTests.cs — `./bin/dev test --filter 'NodeTests.*'` passed 75 tests.
- NodeChildTests.cs — `./bin/dev test --filter 'NodeChildTests.*'` passed 6 tests.
- MeasureTests.cs — `./bin/dev test --filter 'MeasureTests.*'` passed 29 tests.
- `ganda repo audit --fix` passed all 46 checks with no warnings after syncing the upstream limits.

The first audit found that task 182 had lowered the Node.cs and NodeTests.cs limits on master. Applied the product, test and baseline changes from #41 (398ca9c) without merging. Verified the node and measure files match origin/master. The build and seven Fixie class results above cover the updated tree. These classes have no standalone runfile guards.

### Review

Round 1 (effort 2, `general`; claude-opus-5-6) reviewed b5d185e against Yoga d0396793b301. Both product fixes match upstream. It raised two findings: M1 (suggestion), the leftover `LayoutHelpersTests.cs` line limit in `.editorconfig`, and M2 (nit), the constraint order in the `LayoutHelpers.cs` Design region. Details are under `review/round-1/`.

Round 2 (effort 2, `general`; claude-opus-5-6) reviewed the fix commits up to ad34d5d. M1 and M2 are fixed and there are no new findings. The files synced from #41 match origin/master, and the branch merges with it without conflicts. Details are under `review/round-2/`.

Disposition: `clean` after 2 rounds. Final counts: bug 0; suggestion 1 fixed; nit 1 fixed; 0 open, 0 wontfix.

Outside this task: the port floors the available size and both bounds at zero before comparing them, and ignores negative bounds. Yoga does neither, so it can return a negative inner size when padding and border exceed both the available size and a defined minimum. This was there before the task and has no finding.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
