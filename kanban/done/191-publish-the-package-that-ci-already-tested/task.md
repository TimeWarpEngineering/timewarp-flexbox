# Publish the package that CI already tested

## Description

A release builds the package again instead of publishing the one that CI tested.

## Depends on

- 176

## Checklist

- [x] **Change:** on a release, use `TagAssertion` and `CiRunPromotion` from `TimeWarp.Nuru.DevCli` to publish the
      package from the merge run. Fail when the API key is missing. Correct the Design region that says this command
      mirrors Terminal.

## Constraints

- **Why after task 176:** the release needs a CI run for the merged commit.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T19 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-tooling-02 in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.

## Resume note

2026-12-25

```text
origin/master is already merged into the task branch, without conflicts, and pushed. The last stop was only about the older line-cap baseline, and the merge brought the lower one in. The review findings are fixed. If the audit and the tests pass, there is nothing else to change.
```
