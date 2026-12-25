# Fix two places where the code differs from the Yoga it was ported from

## Description

The port differs from Yoga in two places: the order in which minimum and maximum sizes are applied, and a missing generation record in the single-child shortcut.

## Depends on

- 175

## Checklist

- [x] **Change:** in `LayoutHelpers.cs:92-102`, apply the maximum first and then the minimum. In
      `FlexBasis.cs:331-334`, record the generation when the single-child shortcut sets the basis.
- [x] **Tests:** one with a minimum above the maximum, and one that repeats layout with `WebFlexBasis` on.

## Constraints

- Do not run beside task 175, task 195, task 185: they edit the same files in `algorithm/`.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T7 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-algorithm-03, RR-algorithm-04 in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.

## Resume note

2026-12-25

```text
origin/master is already merged into the task branch, without conflicts, and pushed. The last verify failed only because the branch still had the older line-cap baseline, and the merge brought the lower one in. The review findings are fixed, so do not reopen them. If the audit and the tests pass, there is nothing else to change.
```
