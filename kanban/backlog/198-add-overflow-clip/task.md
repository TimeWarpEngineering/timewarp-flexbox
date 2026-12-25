# Add overflow clip

## Description

Yoga has `overflow: clip`, which clips content but keeps the automatic minimum size of a flex item. `hidden` sets that minimum to zero. This library has only `visible`, `hidden` and `scroll`.

## Depends on

- 195
- 149

## Checklist

- [ ] Port `468928d68`: the `Clip` value and the places in the layout that treat it differently from `Hidden`
- [ ] **Done when:** The matching Yoga tests are converted and pass, and the full suite is green (the clip cases in `YGAutoMinSizeTest`)

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven, 2026-12-25: match Yoga feature by feature, and capture the features we do not use yet too. Commits are in `facebook/yoga`, listed at `d2023f775376` (2026-12-25). Check for later changes to the same feature before starting.
