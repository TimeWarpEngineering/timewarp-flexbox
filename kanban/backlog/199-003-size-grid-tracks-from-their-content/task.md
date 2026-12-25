# Size grid tracks from their content

## Parent

199

## Description

Rows and columns that size themselves to the items in them.

## Depends on

- 199-002
- 149

## Checklist

- [ ] Port `24fd4dd61`, `1dd84efc2`, `a4a7b84e7`, `51fe4ab58`, `3222d24d9`, `56528a50e` and `312a38cca`
- [ ] **Done when:** The matching Yoga tests are converted and pass, and the full suite is green (`YGGridTrackSizingTest`, `YGGridAutomaticMinimum*Test`, `YGGridSpanning*Test`, `YGGridMaximizeTracksTest`)

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven, 2026-12-25: match Yoga feature by feature, and capture the features we do not use yet too. Commits are in `facebook/yoga`, listed at `d2023f775376` (2026-12-25). Check for later changes to the same feature before starting.
