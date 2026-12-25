# Add CSS grid layout

## Description

Yoga now supports `display: grid`, mostly added on 2026-12-02 and 2026-12-03. This library has no grid. Port it feature by feature, using Yoga's own tests as the measure.

## Depends on

- 195

## Checklist

- [ ] 199-001 Add the grid style properties
- [ ] 199-002 Place grid items and lay out fixed tracks
- [ ] 199-003 Size grid tracks from their content
- [ ] 199-004 Add flexible fr grid tracks
- [ ] 199-005 Align grid tracks and items
- [ ] 199-006 Size grid containers and report overflow
- [ ] 199-007 Add auto-fill and auto-fit grid tracks
- [ ] 199-008 Add max-content and fit-content grid tracks
- [ ] 199-009 Add dense and column grid flow
- [ ] 199-010 Add named grid areas
- [ ] 199-011 Add grid lanes layout behind an experimental setting
- [ ] The test converter skips no grid test without a recorded reason

## Constraints

- Children 001 to 006 go in order. After 006, children 007 to 011 can go in any order, but one at a time: they edit the same files.
- The grid code goes in its own folder, as in Yoga (`algorithm/grid/`).
- A flex layout must not get slower or use more memory per node because grid exists. Yoga had to fix that in `983008479`.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven, 2026-12-25: match Yoga feature by feature, and capture the features we do not use yet too. Commits are in `facebook/yoga`, listed at `d2023f775376` (2026-12-25). Check for later changes to the same feature before starting.
