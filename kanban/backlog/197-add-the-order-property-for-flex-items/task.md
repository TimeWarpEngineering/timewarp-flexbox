# Add the order property for flex items

## Description

Yoga can lay out flex items in an order that differs from the tree, with the CSS `order` property. This library cannot. The tree itself does not change.

## Depends on

- 195

## Checklist

- [ ] Port `1d55cd4a4`: `order` on `Style`, and `OrderedChildren` used by line breaking, main-axis placement and baseline selection
- [ ] Teach the test converter the `order` setter
- [ ] **Done when:** The matching Yoga tests are converted and pass, and the full suite is green (`YGOrderTest`)

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven, 2026-12-25: match Yoga feature by feature, and capture the features we do not use yet too. Commits are in `facebook/yoga`, listed at `d2023f775376` (2026-12-25). Check for later changes to the same feature before starting.
