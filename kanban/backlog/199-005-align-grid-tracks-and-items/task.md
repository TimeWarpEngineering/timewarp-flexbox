# Align grid tracks and items

## Parent

199

## Description

Alignment in a grid: tracks in the container, items in their cells, auto margins, a shared baseline, and stretched auto tracks.

## Depends on

- 199-004

## Checklist

- [ ] Port `93704acbf`, `e55f695d5`, `d165932b2`, `34720631d` and `e4877b026`
- [ ] **Done when:** The matching Yoga tests are converted and pass, and the full suite is green (`YGGridContentAlignment*Test`, `YGGridSelfAlignmentTest`, `YGGridBaselineAlignmentTest`, `YGGridStretchAutoTracksTest`)

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven, 2026-12-25: match Yoga feature by feature, and capture the features we do not use yet too. Commits are in `facebook/yoga`, listed at `d2023f775376` (2026-12-25). Check for later changes to the same feature before starting.
