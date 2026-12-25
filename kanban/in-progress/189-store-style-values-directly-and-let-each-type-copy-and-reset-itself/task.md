# Store style values directly and let each type copy and reset itself

## Description

Style values go through a pool, handles and a small buffer. Storing them directly is simpler.

## Depends on

- 183
- 187
- 188

## Checklist

- [x] **First:** give `StyleLength` and `StyleSizeLength` one rule for equality and formatting. The setters use that
      equality to decide whether a value changed.
- [x] **Then:** store the values directly in `Style`, and delete `SmallValueBuffer`, `StyleValueHandle`,
      `StyleValuePool`, and their tests. Record the choice in the Design region of `Style.cs`.
- [x] **Then:** replace the enum count attribute with constants. Move copy and reset into `Style` and `LayoutResults`.
      Use one helper for the eleven enum setters.
- [x] **Tests:** set every property to a non-default value, then check that the node became dirty and that clone and
      reset are correct.

## Constraints

- **Size:** this may be two pull requests, split before the copy and reset step.
- Do not run beside task 182, task 184, task 188, task 190: they edit the same files in `node/`, `config/` or `style/`.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.
- Breaking changes are fine: the package is a beta. Promise no speed gain unless a benchmark shows one.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T17 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-style-03, RR-style-04, RR-style-07, RR-style-08, RR-node-07 in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.
