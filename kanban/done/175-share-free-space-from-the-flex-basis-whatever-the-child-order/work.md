## Goal (implementer restatement)

Share free space from the flex basis whatever the child order
Items that grow or shrink can get wrong sizes. The library shares out free space from each item's minimum or maximum size instead of its flex basis, and the result can depend on the order of the children. timewarp-terminal builds such rows today, for table columns and for panels.
- **Wrong start.** `childFlexBasis` is limited to the minimum and maximum before free space is shared. `FlexLine.cs` does the same when it adds up a line.
- **Depends on order.** The first pass divides by `TotalFlexShrinkScaledFactors` or `TotalFlexGrowFactors` while the same loop reduces that total.
- **Unsafe division.** The shrink total is tested with `== 0`. A tiny rounding rest passes that test and gives sizes in the millions. No org repo is known to hit this one.
| Width 200, grow 1, basis 0, minimums 50 and 0 | 125, 75 | 100, 100 |
| Width 80, grow 1, basis 0, minimums 20 and 4 | 48, 32 | 40, 40 |
| Width 100, shrink 1, basis/minimum 60/55, 40/22, 40/10 | 60, 40, 40 (overflows) | 55, 22.5, 22.5 |
| The same items in reverse order | 22.5, 22.5, 55 | the same |
- Port the Yoga commits `b6c58a63` and `73bebc0d` together, because both change the first pass over the items.
- Add the guard for a tiny shrink total from `433d4634` and `aa6ede70`.
- Yoga keeps its old behavior by default through errata. This library's default is no errata, so make the fixes unconditional.
- The size of a child does not depend on the order of the children.
- Port the tests of the four Yoga commits by hand, and see them fail first
- Add a test that lays out the same children in both orders
- Port the fixes
- Check the rows in the table
- Delete the tests in `FlexDistributionTests.cs` that use empty lines, and the six tests in `CalculateLayoutTests.cs` that repeat `MeasureCacheTests.cs`
- Keep the tests in `algorithm/JustifyContentTests.cs` that check leading space
- Follow Yoga's logic and names.
- Terminal's column widths change when it takes this version, so its tests then need an update. Record that in `## Results`; do not change Terminal here.

## Session

2026-12-25. Confirmed task 175 in the claimed worktree. Compared the four upstream patches.

Before the port, a focused VSTest run of FlexFreeSpaceTests failed 10 of 11 tests. The first growing column was 125 instead of 100, the first shrinking item was 60 instead of 55, and an all-frozen row reached 360808480 instead of 90. The aspect ratio control passed.

The port keeps hypothetical sizes for wrapping and direction selection, then adjusts free space before the two distribution passes. The fixtures exercise the corrected behavior without Yoga's legacy errata. The upstream absolute-only SpaceAround fixture alone produced 333 here instead of Yoga's 300. The additional infinite-basis test supplies the cached infinite basis directly to isolate distribution from intrinsic measurement. It does not establish parity of that measurement path.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T15:58:16Z
- Review oracle: round 1, roster general (effort 3), claude-opus-5-6, Done. Reviewed 64b342c on 2026-12-25.
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 9d19b48b-1cc9-48a5-9984-d4896e57f2db, max-turns 200, artifacts verdict.json, disposition.md — 2026-12-25T16:01:42Z

## Results

Flexible children now share space from their flex bases using the same first-pass totals regardless of child order. Initial constraints freeze items that cannot flex in the selected direction. Mixed minimum and maximum violations redistribute according to their sum, and the shrink calculation guards against tiny or positive residuals. Removed empty-line distribution tests and six duplicate cache tests, preserving the leading-space checks. Terminal's column widths change when it adopts this version and its tests will need updating then. Terminal was unchanged.

### Review disposition

Round 1, roster `general`, effort 3: accepted-exceptions, 0 open. Three nits are `wontfix`: they need rows that no org repo was found to build. Details are in `review/round-1/merged.md` and `review/disposition.md`.

- M1: when growing items with fractional grow factors all reach their maximum, a rounding rest in the grow total can shrink them to 0, and the result depends on their order. This was so before the change.
- M2: a growing item that starts frozen at a percentage maximum can leave part of the row empty. Yoga fixed this later in `0b5e81fa`.
- M3: the two passes can leave three or more growing items with unequal minimums wider than the row. Yoga's commit states the same limit. Check for this when Terminal takes the new version.

### How to validate

Smoke by running the focused Fixie tests below after the Release build. Expect the 200 and 80 rows to split 100/100 and 40/40. Expect the 100 row to yield 55/22.5/22.5 and the reverse order to yield 22.5/22.5/55. Verify that fractional borders and frozen shrink factors do not inflate widths.

- `./bin/dev build` passed with zero warnings and zero errors after moving design comments to the Design region.
- These files have no `#if !JARIBU_MULTI` guard and are not standalone runfiles. CI runs the suite. Focused local checks used `dotnet vstest test/timewarp-flexbox-tests/bin/Release/net11.0/timewarp-flexbox-tests.dll --Tests:Algorithm.FlexFreeSpaceTests,Algorithm.FlexDistributionTests,Algorithm.CalculateLayoutTests,Algorithm.JustifyContentTests,Algorithm.MeasureCacheTests,Algorithm.FlexLineTests` and the same command with `--Tests:Generated.FlexTests,Generated.MinMaxDimensionTests,Generated.FlexWrapTests`.
- FlexFreeSpaceTests.cs passed 12/12.
- FlexDistributionTests.cs passed 5/5.
- CalculateLayoutTests.cs passed 22/22.
- JustifyContentTests.cs passed 17/17.
- MeasureCacheTests.cs passed 6/6.
- FlexLineTests.cs passed 17/17.
- FlexTests.cs passed 10/10.
- MinMaxDimensionTests.cs passed 24/24.
- FlexWrapTests.cs passed 23/23.
- `ganda repo audit --fix` passed 45 checks with zero failures after removing two stale line-cap exceptions. One informational warning concerned the separate live walk for task 177.

## Review

- Round 1: Done
