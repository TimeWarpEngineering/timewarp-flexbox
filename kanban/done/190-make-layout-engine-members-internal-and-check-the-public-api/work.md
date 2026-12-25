## Session

Task 190 implementation in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T18:19:28Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T18:21:48Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 69625fb4-f193-456f-bbb1-03fa331bd76f, max-turns 120, artifacts verdict.json — 2026-12-25T18:23:28Z

## Goal (implementer restatement)

Make layout engine members internal and check the public API
- **Change:** make the listed members of `Node`, `LayoutResults`, and `Style` internal, including the 38 layout queries on `Style`. `MarkDirtyAndPropagate` stays public, because a node whose measured content changes has no other way to ask for a new layout.
- **Keep public:** the computed results that callers read. `timewarp-tui` reads them through `Node.Layout`.
- **Check:** add a public API baseline, so that each new public member is a deliberate choice.

## Review

- Round 1: Done

## Notes

Task 174 T18, RR-node-06, RR-style-06 and the synthesis correction identify engine writers and queries. Yoga at d0396793b301 exposes dirty marking and computed reads through YGNode.h and YGNodeLayout.h. The five LayoutResults cache setters and Node.Owner setter are internal while their getters remain public. Node.Clone remains public. The two conditional child cloning helpers are internal.

## Results

Restrict layout writes on Node and LayoutResults and move all 38 Style layout queries inside the engine. Callers can still mark measured content dirty and read computed results through Node.Layout. PublicApiAnalyzers checks the reduced beta API at build time. Review intentional changes in public-api-unshipped.txt before release.

### How to validate

- Smoke — Run `./bin/dev build` and the three focused filters below. To exercise the baseline, temporarily remove the Node.MarkDirtyAndPropagate entry from public-api-unshipped.txt and build again, then restore it.
- Expect — The unchanged baseline builds cleanly and the focused tests pass. Removing the entry makes RS0016 flag the unlisted method.

### Gates

- `./bin/dev build` passed with zero warnings and zero errors.
- `./bin/dev test --filter 'NodeTests.*'` passed 63 tests across the following three files.
  - node/NodeTests.cs passed 37.
  - node/CloneNodeTests.cs passed 3.
  - algorithm/MeasureNodeTests.cs passed 23.
- `./bin/dev test --filter 'StyleTests.*'` passed 19 in style/StyleTests.cs.
- `./bin/dev test --filter 'LayoutResultsTests.*'` passed 24 in node/LayoutResultsTests.cs.
- `ganda repo audit --fix` passed all 46 checks with no warnings. The build also passed after the package updates.

The test command has no files parameter. The remaining matches under test/timewarp-flexbox-tests lack the `#if !JARIBU_MULTI` guard. CI runs these as part of the Fixie project.

- SkillExampleTests.cs — CI
- algorithm/AlignBaselineTests.cs — CI
- algorithm/AlignUtilsTests.cs — CI
- algorithm/AspectRatioTests.cs — CI
- algorithm/AutoMinSizeTests.cs — CI
- algorithm/AvailableInnerDimensionTests.cs — CI
- algorithm/BaselineFuncTests.cs — CI
- algorithm/BaselineTests.cs — CI
- algorithm/BoundAxisTests.cs — CI
- algorithm/CalculateLayoutTests.cs — CI
- algorithm/ComputedMarginTests.cs — CI
- algorithm/ComputedPaddingTests.cs — CI
- algorithm/EdgeTests.cs — CI
- algorithm/FlexBasisTests.cs — CI
- algorithm/FlexDistributionTests.cs — CI
- algorithm/FlexFreeSpaceTests.cs — CI
- algorithm/FlexGapTests.cs — CI
- algorithm/FlexLineTests.cs — CI
- algorithm/HadOverflowTests.cs — CI
- algorithm/JustifyContentTests.cs — CI
- algorithm/LayoutHelpersTests.cs — CI
- algorithm/MeasureCacheTests.cs — CI
- algorithm/MeasureModeTests.cs — CI
- algorithm/MeasureTests.cs — CI
- algorithm/RelayoutTests.cs — CI
- algorithm/RoundingFunctionTests.cs — CI
- algorithm/RoundingMeasureFuncTests.cs — CI
- algorithm/ScaleChangeTests.cs — CI
- algorithm/TrailingPositionTests.cs — CI
- algorithm/ZeroOutLayoutRecursivelyTests.cs — CI
- config/ConfigTests.cs — CI
- generated/AbsolutePositionTests.g.cs — CI
- generated/AlignContentTests.g.cs — CI
- generated/AlignItemsTests.g.cs — CI
- generated/AlignSelfTests.g.cs — CI
- generated/AspectRatioTests.g.cs — CI
- generated/AutoTests.g.cs — CI
- generated/BorderTests.g.cs — CI
- generated/BoxSizingTests.g.cs — CI
- generated/DimensionTests.g.cs — CI
- generated/DisplayContentsTests.g.cs — CI
- generated/DisplayTests.g.cs — CI
- generated/FlexBasisFitContentTests.g.cs — CI
- generated/FlexDirectionTests.g.cs — CI
- generated/FlexTests.g.cs — CI
- generated/FlexWrapTests.g.cs — CI
- generated/GapTests.g.cs — CI
- generated/IntrinsicSizeMeasure.cs — CI
- generated/IntrinsicSizeTests.g.cs — CI
- generated/JustifyContentTests.g.cs — CI
- generated/MarginTests.g.cs — CI
- generated/MinMaxDimensionTests.g.cs — CI
- generated/PaddingTests.g.cs — CI
- generated/PercentageTests.g.cs — CI
- generated/RoundingTests.g.cs — CI
- generated/SizeOverflowTests.g.cs — CI
- generated/StaticPositionTests.g.cs — CI
- node/DefaultValuesTests.cs — CI
- node/DirtiedTests.cs — CI
- node/DirtyMarkingTests.cs — CI
- node/LayoutableChildrenTests.cs — CI
- node/NodeCallbackTests.cs — CI
- node/NodeChildTests.cs — CI
- node/PersistenceTests.cs — CI
- node/PersistentNodeCloningTests.cs — CI
- node/StyleCopyTests.cs — CI
- style/StyleLengthTests.cs — CI

### Verification fix

The kebab-path-names check flagged both tracked baseline files. MSBuild now copies the kebab-case files into the intermediate directory with the filenames PublicApiAnalyzers requires. Edit the tracked files to change the baseline.

- `./bin/dev build` passed with zero warnings and errors. Removing the MarkDirtyAndPropagate entry temporarily produced RS0016 as expected. Restored the original baseline.
- No test files changed or were named in the finding.
- `ganda repo audit --fix` passed all 46 checks with zero warnings.

### Review disposition

- Round 1, effort 2, roster `general` (claude-opus-5-6), reviewed at ab9763b.
- Findings: 0 bug, 0 suggestion, 0 nit. Disposition: `clean`.
- The restated goal matches the task. No misread.
- Records: `review/review-framework.md` and `review/round-1/`.
