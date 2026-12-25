# Add the grid style properties

## Parent

199

## Description

The settings a grid needs, without the layout yet. Yoga added them in the same way.

## Depends on

- 195

## Checklist

- [ ] Add the grid values of `Display`, the track types, template and auto tracks, line placement and spans, `justify-items` and `justify-self`, from Yoga's `style/Grid*.h` and `YGNodeStyle.h` (`07524851f`, `983008479`, `7829997f2`)
- [ ] Add the `Start` and `End` alignment values. They also work on flex containers and absolutely positioned children
- [ ] Include the new properties in `Style` copy, equality and dirty marking
- [ ] Teach the test converter these properties
- [ ] **Done when:** The matching Yoga tests are converted and pass, and the full suite is green (`YGGridPropertiesOnFlexTest`)

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven, 2026-12-25: match Yoga feature by feature, and capture the features we do not use yet too. Commits are in `facebook/yoga`, listed at `d2023f775376` (2026-12-25). Check for later changes to the same feature before starting.
