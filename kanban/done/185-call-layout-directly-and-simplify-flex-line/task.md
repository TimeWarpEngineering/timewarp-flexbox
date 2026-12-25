# Call layout directly and simplify FlexLine

## Description

Layout calls itself through two static callbacks, and `FlexLine` copies its items and allocates on every access.

## Depends on

- 175
- 180

## Checklist

- [x] **Change:** delete the two static callbacks and call `CalculateLayoutInternal`. Update the three Design regions
      that ask for the callbacks. Give `FlexLine` one list, and delete its unreachable branch and equality members.
      Delete `ToSizingMode` and the 42 internal null checks. Create the empty cache entry in one place.

## Constraints

- **Order:** finish this before task 195 starts, or between two of its steps.
- Do not run beside task 175, task 180, task 195: they edit the same files in `algorithm/`.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.
- Breaking changes are fine: the package is a beta. Promise no speed gain unless a benchmark shows one.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T13 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-algorithm-06, RR-algorithm-07, RR-algorithm-09 in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.

## Resume note

2026-12-25

```text
origin/master is already merged into the task branch and pushed; a conflict in the line-cap baseline, if any, was resolved to the lower limits. The last stop was only about the older line-cap baseline, and the merge brought the lower one in. The review findings are fixed. If the audit and the tests pass, there is nothing else to change.
```
