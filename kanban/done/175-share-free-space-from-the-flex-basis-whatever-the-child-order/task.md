# Share free space from the flex basis whatever the child order

## Description

Items that grow or shrink can get wrong sizes. The library shares out free space from each item's minimum or maximum size instead of its flex basis, and the result can depend on the order of the children. timewarp-terminal builds such rows today, for table columns and for panels.

This is recommendation T1 of the [repository review 174](../../in-progress/174-repository-review-of-timewarp-flexbox/repo-review/recommendations.md), findings `RR-x-01`, `RR-algorithm-01`, `RR-algorithm-02` and `RR-algorithm-08`.

## Evidence

Checked on master on 2026-12-25 in `source/timewarp-flexbox/algorithm/FlexDistribution.cs`. The numbers come from the review.

- **Wrong start.** `childFlexBasis` is limited to the minimum and maximum before free space is shared. `FlexLine.cs` does the same when it adds up a line.
- **Depends on order.** The first pass divides by `TotalFlexShrinkScaledFactors` or `TotalFlexGrowFactors` while the same loop reduces that total.
- **Unsafe division.** The shrink total is tested with `== 0`. A tiny rounding rest passes that test and gives sizes in the millions. No org repo is known to hit this one.

| Row | Today | Correct |
|-----|-------|---------|
| Width 200, grow 1, basis 0, minimums 50 and 0 | 125, 75 | 100, 100 |
| Width 80, grow 1, basis 0, minimums 20 and 4 | 48, 32 | 40, 40 |
| Width 100, shrink 1, basis/minimum 60/55, 40/22, 40/10 | 60, 40, 40 (overflows) | 55, 22.5, 22.5 |
| The same items in reverse order | 22.5, 22.5, 55 | the same |

In timewarp-terminal, `table-widget.widths.cs` gives a growing column a minimum above its basis and expects an even split. The review did not run Terminal itself.

## Requirements

- Port the Yoga commits `b6c58a63` and `73bebc0d` together, because both change the first pass over the items.
- Add the guard for a tiny shrink total from `433d4634` and `aa6ede70`.
- Yoga keeps its old behavior by default through errata. This library's default is no errata, so make the fixes unconditional.
- The size of a child does not depend on the order of the children.

## Checklist

- [x] Port the tests of the four Yoga commits by hand, and see them fail first
- [x] Add a test that lays out the same children in both orders
- [x] Port the fixes
- [x] Check the rows in the table
- [x] Delete the tests in `FlexDistributionTests.cs` that use empty lines, and the six tests in `CalculateLayoutTests.cs` that repeat `MeasureCacheTests.cs`
- [x] Keep the tests in `algorithm/JustifyContentTests.cs` that check leading space

## Notes

- Follow Yoga's logic and names.
- Terminal's column widths change when it takes this version, so its tests then need an update. Record that in `## Results`; do not change Terminal here.

## Session

- Created: c83e423b-394b-4f0a-9583-af70dfdd65e9 (2026-12-25)
