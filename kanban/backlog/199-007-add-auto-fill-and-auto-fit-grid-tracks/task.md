# Add auto-fill and auto-fit grid tracks

## Parent

199

## Description

As many columns as fit, for example `repeat(auto-fill, minmax(100px, 1fr))`.

## Depends on

- 199-006

## Checklist

- [ ] Port `e79b4c90c` (auto-fill) and `c007a081b` (auto-fit)
- [ ] **Done when:** The matching Yoga tests are converted and pass, and the full suite is green (`YGGridAutoRepeatTest`)

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven, 2026-12-25: match Yoga feature by feature, and capture the features we do not use yet too. Commits are in `facebook/yoga`, listed at `d2023f775376` (2026-12-25). Check for later changes to the same feature before starting.
