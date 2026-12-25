# Delete the size keywords that do nothing

## Description

`MaxContent`, `FitContent` and `Stretch` can be set as sizes but do nothing.

## Depends on

- 181

## Checklist

- [x] **Change:** delete `MaxContent`, `FitContent`, and `Stretch` from `StyleSizeLength`, with their `Unit` members and
      storage code. This also removes the cause of RR-style-01.
- [x] **Converter:** write `Auto` for them. Five tests in `IntrinsicSizeTests` use the keywords, and no expected value
      should change.
- [x] **Record the exception** to following Yoga in the Design region of `StyleSizeLength.cs` and in `AGENTS.md`.

## Constraints

- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.
- Breaking changes are fine: the package is a beta. Promise no speed gain unless a benchmark shows one.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T15 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-x-02, RR-style-01 in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.
