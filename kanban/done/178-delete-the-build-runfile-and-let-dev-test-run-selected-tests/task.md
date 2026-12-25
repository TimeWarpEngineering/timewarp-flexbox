# Delete the build runfile and let dev test run selected tests

## Description

`runfiles/build.cs` reports success when the build fails. `dev build` does the same job correctly.

## Checklist

- [x] **Change:** delete `runfiles/build.cs`, which reports success when the build fails. `dev build` replaces it. Add
      a filter option to `dev test`. Then delete `runfiles/test.cs` and `.config/dotnet-tools.json`.
- [x] **Also:** delete `runfiles/overview.md`, which describes these scripts. It is one of the 24 files in
      RR-consumer-04.
- [x] **Check:** task 177 describes how to filter tests. Whichever of task 177 and task 178 lands second updates that text.

## Constraints

- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T5 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-tooling-03 in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.
