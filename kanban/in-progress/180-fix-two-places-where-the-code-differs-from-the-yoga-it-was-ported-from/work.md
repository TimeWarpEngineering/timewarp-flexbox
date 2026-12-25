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
- 2026-12-25, implement-fix-3: merged origin/master at 7e2d3ff and resolved the line-cap baseline so both shrinks stand.
- Implement oracle: implement-fix-3 by implementer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a2ae1b-d083-7031-bb66-bb3452da45cd, max-turns 500, Done — 2026-12-25T17:03:44Z
- Conflict: verify found origin/master (cf0f2759c) conflicting in .tools/timewarp/ganda/audit/line-cap-baseline.json; implement merges that commit and resolves (try 1 of 2) — 2026-12-25T16:49:46Z
- 2026-12-26, implement-fix: verify failed because the line-cap baseline had grown against current origin/master. Merged origin/master and kept only shrinks. The WebFlexBasis regression test now sets the immutable config from task 184.
- Implement oracle: implement-fix-3 by implementer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a2ae29-3f1a-7111-a7de-3667a809bda7, max-turns 500, Done — 2026-12-25T17:17:57Z

- 2026-12-26, resumed verification at ca0c96e. Both fixes match Yoga d0396793b301. The only line-cap difference from origin/master removes LayoutHelpersTests.cs. No further product edits were needed.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T17:31:38Z

## Results

The port applies the maximum before the minimum when calculating the space available to children, so the minimum wins when the bounds conflict. When a single flexible child gets a zero basis, the shortcut records the current layout generation. Regression tests cover a minimum above the maximum and a repeated layout with WebFlexBasis enabled. The branch includes origin/master up to 7dd27cd. Against that master, the only line-cap baseline change removes LayoutHelpersTests.cs, which is now 389 lines.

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

### Merge with origin/master

Verify failed because the branch conflicted with origin/master (cf0f275, now 7e2d3ff) in `.tools/timewarp/ganda/audit/line-cap-baseline.json`. Merged origin/master and kept both shrinks. The merged Node.cs is 874 lines, so the cap is 874 rather than this branch's 878. MeasureNodeTests.cs is 575 lines, so that cap follows master. LayoutHelpersTests.cs is 389 lines, under the default 500, so its entry stays removed. FlexBasis.cs and Node.cs auto-merged. These classes have no `#if !JARIBU_MULTI` guard. `test` has no `files` parameter, so each class ran through `--filter`. CI runs the full suite.

- `./bin/dev build` passed with 0 warnings and 0 errors.
- AvailableInnerDimensionTests.cs — `./bin/dev test --filter 'AvailableInnerDimensionTests.*'` passed 8 tests.
- LayoutHelpersTests.cs — `./bin/dev test --filter 'LayoutHelpersTests.*'` passed 23 tests.
- RelayoutTests.cs — `./bin/dev test --filter 'RelayoutTests.*'` passed 5 tests.
- FlexBasisTests.cs — `./bin/dev test --filter 'FlexBasisTests.*'` passed 23 tests.
- MeasureNodeTests.cs — `./bin/dev test --filter 'MeasureNodeTests.*'` passed 26 tests.
- MeasureTests.cs — `./bin/dev test --filter 'MeasureTests.*'` passed 29 tests.
- NodeTests.cs — `./bin/dev test --filter 'NodeTests.*'` passed 73 tests. The pattern also ran CloneNodeTests and MeasureNodeTests. Every executed test passed.
- NodeChildTests.cs — `./bin/dev test --filter 'NodeChildTests.*'` passed 6 tests.
- `ganda repo audit --fix` passed 46 checks with 0 failures and 0 warnings. It changed nothing.

### Review

Round 1 (effort 2, `general`; claude-opus-5-6) reviewed b5d185e against Yoga d0396793b301. Both product fixes match upstream. It raised two findings: M1 (suggestion), the leftover `LayoutHelpersTests.cs` line limit in `.editorconfig`, and M2 (nit), the constraint order in the `LayoutHelpers.cs` Design region. Details are under `review/round-1/`.

Round 2 (effort 2, `general`; claude-opus-5-6) reviewed the fix commits up to ad34d5d. M1 and M2 are fixed and there are no new findings. The files synced from #41 match origin/master, and the branch merges with it without conflicts. Details are under `review/round-2/`.

Round 3 (effort 1, `general`) reviewed ad34d5d..e8171c8. The product tree after that point is the line-cap merge with origin/master. Against that master, the only product difference is still this task: maximum then minimum in `LayoutHelpers.cs`, the generation record in `FlexBasis.cs` (now line 325, before the zero basis), the two regression tests, and the removed `LayoutHelpersTests.cs` line cap. M1 and M2 stay fixed. No new findings. The restatement matches the task, so there is no misread. The host writes `review/round-3/`.

Round 4 (effort 1, `general`; claude-opus-5-6) reviewed e8171c8..6d186b5: the clean merge of origin/master (7dd27cd), the resume note and the resumed verification record. Neither fix nor its tests changed, and both still work with the code from task 188. M1 and M2 stay fixed. No new findings. The reviewer replaced outdated line counts in the first paragraph of Results. Later origin/master commits, up to 8b5d77a, merge without conflicts.

Disposition: `clean` after 4 rounds. Final counts: bug 0; suggestion 1 fixed; nit 1 fixed; 0 open, 0 wontfix. Paths: `review/review-framework.md`, `review/round-4/` (host-written), prior rounds under `review/round-1/` to `review/round-3/`.

Outside this task: the port floors the available size and both bounds at zero before comparing them, and ignores negative bounds. Yoga does neither, so it can return a negative inner size when padding and border exceed both the available size and a defined minimum. This was there before the task and has no finding.

### Line-cap verify fix

Verify failed because the baseline had grown against origin/master: ConfigTests.cs and LayoutResultsTests.cs were added, Node.cs was 874 against 866, and NodeTests.cs was 648 against 647. Those higher counts were the pre-merge baseline. Merging origin/master at 8ffd33c brought master's smaller files. Later kitchen-only lands through 052887f do not change the baseline. The baseline now only drops LayoutHelpersTests.cs. The WebFlexBasis test sets `EnabledExperiments` on the immutable config, because task 184 removed `SetExperimentalFeatureEnabled`. These classes have no `#if !JARIBU_MULTI` guard. `test` has no `files` parameter, so each class ran through `--filter`. CI runs the full suite.

- `./bin/dev build` passed with 0 warnings and 0 errors.
- AvailableInnerDimensionTests.cs — `./bin/dev test --filter 'AvailableInnerDimensionTests.*'` passed 8 tests.
- LayoutHelpersTests.cs — `./bin/dev test --filter 'LayoutHelpersTests.*'` passed 23 tests.
- RelayoutTests.cs — `./bin/dev test --filter 'RelayoutTests.*'` passed 5 tests.
- FlexBasisTests.cs — `./bin/dev test --filter 'FlexBasisTests.*'` passed 23 tests.
- NodeTests.cs — `./bin/dev test --filter 'NodeTests.*'` passed 73 tests. The pattern also ran CloneNodeTests and MeasureNodeTests. Every executed test passed.
- ConfigTests.cs — `./bin/dev test --filter 'ConfigTests.*'` passed 34 tests.
- LayoutResultsTests.cs — `./bin/dev test --filter 'LayoutResultsTests.*'` passed 37 tests.
- `ganda repo audit --fix` on the product merge passed 45 checks with 0 failures and 1 warning: task 193 is a live walk and is off origin-home. It changed nothing.
- `ganda repo audit --fix` after the kitchen-only lands passed 46 checks with 0 failures and 0 warnings. It changed nothing.

### Resumed verification on 2026-12-26

The three Fixie files lack standalone runfile guards. The CLI supports class filters and CI runs the full suite.

- `./bin/dev build` passed with zero warnings and errors.
- AvailableInnerDimensionTests.cs — `./bin/dev test --filter 'AvailableInnerDimensionTests.*'` passed all 8 tests.
- LayoutHelpersTests.cs — `./bin/dev test --filter 'LayoutHelpersTests.*'` passed all 23 tests.
- RelayoutTests.cs — `./bin/dev test --filter 'RelayoutTests.*'` passed all 5 tests.
- `ganda repo audit --fix` passed 45 checks with zero failures and one warning about the separate live walk for task 191. It changed nothing.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
- Round 3: Done
- Round 4: Done
## Parked

2026-12-25 at verify: budget exhausted on verify--Fail-->implement

No failing command output.
