# Add grid lanes layout behind an experimental setting

## Parent

199

## Description

Grid lanes is a masonry-style layout. Yoga marks it as a proposal and keeps it behind the experimental feature `GridLanes`, off by default.

## Depends on

- 199-006

## Checklist

- [ ] Port `b38f93241` behind the same experimental feature, off by default
- [ ] **Done when:** The matching Yoga tests are converted and pass, and the full suite is green (`YGGridLanesTest`)

## Constraints

- Yoga may still change or drop it. Check its state in Yoga first.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven, 2026-12-25: match Yoga feature by feature, and capture the features we do not use yet too. Commits are in `facebook/yoga`, listed at `d2023f775376` (2026-12-25). Check for later changes to the same feature before starting.
