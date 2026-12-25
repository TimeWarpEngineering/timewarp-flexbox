## Goal (implementer restatement)

Call layout directly and simplify FlexLine.

- Delete the two static callbacks and call `CalculateLayoutInternal`.
- Update the three Design regions that ask for the callbacks.
- Give `FlexLine` one list.
- Delete its unreachable branch and equality members.
- Delete `ToSizingMode` and the 42 internal null checks.
- Create the empty cache entry in one place.
- Finish this before task 195 starts, or between two of its steps.
- Do not run beside task 175, task 180, task 195.
- Audit baselines may only shrink. Lower an entry when this deletes what it counts.
- Breaking changes are fine. Promise no speed gain unless a benchmark shows one.

## Session

2026-12-26. Tasks 175 and 180 are done. Task 195 is in the backlog. Reviewed task 174 T13 and findings RR-algorithm-06, 07 and 09 against Yoga d0396793b301.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T17:43:57Z

## Spec corrections

- Original “Delete `ToSizingMode` and the 42 internal null checks.” The claimed revision had 38 calls to `ThrowIfNull` in algorithm/, including the public entry. Removed all 37 internal checks and kept the check in `CalculateLayout.Calculate`.

## Results

Layout now calls `CalculateLayoutInternal` directly for child measurement, free space distribution, stretching and absolute positioning. Each flex line owns one list and updates its running layout in place. The wrapping loop consumes a pending child before advancing the enumerator. Cache initialization and invalidation share the same empty layout entry. Tests use real measurement and cover an oversized child starting a new line.

### How to validate

Smoke by running the focused Fixie commands below. Expect a measured auto basis of 50, a growing child filling 120 by 40, and the oversized 120-wide child appearing exactly once on the second line.

The test command has no files parameter. These are Fixie classes without a standalone `#if !JARIBU_MULTI` guard. CI runs the full suite.

- `./bin/dev build` passed with zero warnings and errors after correcting the cache property name for TWA0023.
- FlexBasisTests.cs — `./bin/dev test --filter 'FlexBasisTests.*'` passed 18.
- FlexDistributionTests.cs — `./bin/dev test --filter 'FlexDistributionTests.*'` passed 1.
- FlexLineTests.cs — `./bin/dev test --filter 'FlexLineTests.*'` passed 7.
- JustifyContentTests.cs — `./bin/dev test --filter 'JustifyContentTests.*'` passed 43 including generated cases.
- LayoutHelpersTests.cs — `./bin/dev test --filter 'LayoutHelpersTests.*'` passed 19.
- MeasureNodeTests.cs — `./bin/dev test --filter 'MeasureNodeTests.*'` passed 23.
- CalculateLayoutTests.cs — `./bin/dev test --filter 'CalculateLayoutTests.*'` passed 22.
- `ganda repo audit --fix` passed 45 checks with zero failures and one advisory about unrelated live task claims 181 and 191.
