# Place grid items and lay out fixed tracks

## Parent

199

## Description

The first working grid: items are placed in cells, and rows and columns have fixed or percentage sizes.

## Depends on

- 199-001

## Checklist

- [ ] Port auto-placement (`aaa072edc`), track creation (`5b886b0d1`), layout of fixed tracks (`0f5090411`) and implicit tracks (`c45a03296`)
- [ ] **Done when:** The matching Yoga tests are converted and pass, and the full suite is green (`YGGridFixedTracksTest`, `YGGridImplicitTracksTest`, `YGGridLineSyntaxTest`)

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven, 2026-12-25: match Yoga feature by feature, and capture the features we do not use yet too. Commits are in `facebook/yoga`, listed at `d2023f775376` (2026-12-25). Check for later changes to the same feature before starting.
