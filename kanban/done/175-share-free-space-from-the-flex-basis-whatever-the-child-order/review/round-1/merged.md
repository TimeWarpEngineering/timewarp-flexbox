# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 4e9c90d5151d44dbbe2d7b021cfe7f12e1258547..64b342c1140ddb50076d5a469379f3d5a4808b3d
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 3 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-flexbox/algorithm/FlexDistribution.cs:203

Violation, constructed. Growing items can shrink to 0 when they should reach their maximum, and the result depends on child order. Trigger (constructed): a 200-wide row, basis 0, maximum 10 on every item, grow factors 2.2, 3.3, 1.1 gives 0, 0, 0, while 1.1, 2.2, 3.3 gives 10, 10, 10. Factors 0.33, 0.33, 0.34 also give 0, 0, 0. Cause: after every item freezes, subtracting the factors leaves a tiny negative grow total, and the second pass divides by it. Only the shrink total has a guard. Impact: the task's rule that size does not depend on order fails for these rows. The old code subtracted the factors and divided by the leftover in the same way, and so do the ported Yoga commits. No org repo was found with fractional grow factors: Terminal tables use 0 or 1, and its layouts use whole numbers. Fix: keep each item the first pass froze at its bound, or treat a near-zero or negative grow total as all frozen and use the bound. Recurrence: a FlexFreeSpaceTests row with 2.2, 3.3, 1.1 in several orders. Checked with one scratch program against the built library, to confirm this suspected bug. Constructed trigger, recorded once; does not block.

### M2 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-flexbox/algorithm/FlexDistribution.cs:160

Violation, constructed. A growing item that starts frozen at a percentage maximum can leave part of the row empty. Trigger (constructed): a 100-wide row inside a 200-wide parent, with item A basis 90, grow 1, maximum 40% and item B basis 0, grow 1. It gives 40 and 20; CSS gives 40 and 60. Cause: the starting size resolves the percentage against the parent (80), but the second pass clamps against the row (40), and A has already left the grow total, so nothing shares out the 40 it gives up. From reading the old code, its first pass caught this and filled the row, so this case is new with the port. Yoga b6c58a63 has the same behavior and lists percentage bounds as a limit; Yoga fixed it later in 0b5e81fa. Terminal sets only point sizes, and no org use of percentage bounds was found. Fix: port 0b5e81fa with the other missing Yoga fixes. Recurrence: that commit's tests. Checked with the same scratch program. Constructed trigger, recorded once; does not block.

### M3 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-flexbox/algorithm/FlexDistribution.cs:11

Violation, constructed. Three or more growing items with unequal minimums above their basis can end up wider than the row. Trigger (constructed): a 200-wide row, grow 1, basis 4, minimums 90, 62 and 4 gives 90, 62, 55, which is 207 wide; CSS gives 90, 62, 48. Cause: the second pass clamps an item to a minimum that the first pass did not freeze, and no later pass takes that space back. From reading the old code, it started from the minimums and fitted this row. Yoga's b6c58a63 message states the same limit, the Design region says two passes do not handle every case, and the task says to follow Yoga's logic. No org table or panel row of this shape was found, and Terminal tables also trim excess width. Fix: none here. If Terminal hits it, repeat the freeze step until no item violates its bounds, as CSS Flexbox 9.7 does. Recurrence: a Terminal test with three growing Shrink=false columns when it takes this version. Checked with the same scratch program. Constructed trigger, recorded once; does not block.

## Reviewer summary

Task 175 passes review with no open findings. The change ports Yoga commits b6c58a63, 73bebc0d, 433d4634 and aa6ede70 correctly, and without the errata switches, as the task asks. I compared the C# line by line with Yoga's file at b6c58a63.

The recorded results cover every row in the task's table, both child orders and the upstream cases. The deleted tests are the ones the task named, and all six removed cache tests still exist in MeasureCacheTests.cs. The implementer's restatement matches the task, so there is no misread to record.

I recorded three nits as wontfix, because I found no org repo that builds the rows they need:
- M1: when growing items with fractional grow factors all reach their maximum, they can shrink to 0, and the result depends on their order. The old code divided by the same leftover total, and so do the ported Yoga commits. It is the one gap in the task's rule that order must not matter, so a small follow-up may be worth filing.
- M2: a percentage maximum can leave part of a row empty. From reading the old code, that row used to fill. Yoga fixed this later in 0b5e81fa.
- M3: three growing items with unequal minimums can end up wider than the row. From reading the old code, that row used to fit. Yoga's commit states the same limit. Check for this when timewarp-terminal takes the new version.

I ran no build, test suite or audit. I ran one targeted check: a scratch program in /tmp, since deleted, that used the already built library to confirm the three suspected problems. The implementer ran only focused tests locally, so the full suite still depends on CI. The branch is 27 commits behind master.

I added the review disposition to work.md and wrote review/disposition.md. Both are left unstaged for the host.
