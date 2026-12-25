# Size grid containers and report overflow

## Parent

199

## Description

The size of a grid that is not given one, the second sizing pass when rows change an item's width, and the overflow flag.

## Depends on

- 199-005

## Checklist

- [ ] Port `5f129d8ab`, `a88ef55b7`, `297bbff83`, `f59784377`, `d1bb84217`, `c0fbd2ffb`, `7904b3bcd` and `c598b7a2e`
- [ ] List Yoga's grid commits again and port any that children 001 to 006 missed
- [ ] Add a grid tree to the named benchmarks of task 194, if that task is done
- [ ] **Done when:** The matching Yoga tests are converted and pass, and the full suite is green (`YGGridContainerSizeTest`, `YGGridFitContentClampTest`, `YGGridTrackReResolutionTest`, `YGGridItemContributionsTest`)

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven, 2026-12-25: match Yoga feature by feature, and capture the features we do not use yet too. Commits are in `facebook/yoga`, listed at `d2023f775376` (2026-12-25). Check for later changes to the same feature before starting.
