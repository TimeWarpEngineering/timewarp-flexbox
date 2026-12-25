# Record and test the rule for parallel layout

## Description

Nothing says whether separate trees may be laid out in parallel, and nothing tests it.

## Depends on

- 183
- 184
- 185

## Checklist

- [ ] **Change:** state in the Design region of `CalculateLayout.cs` that separate trees may be laid out in parallel
      and one tree may not. By then the generation counter should be the only shared state.
- [ ] **Tests:** lay out many separate trees in parallel and compare them with a serial run.

## Constraints

- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T14 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-x-03 in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.
