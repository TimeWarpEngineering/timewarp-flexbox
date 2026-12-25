# Delete library members that only tests use, or nothing uses

## Description

The library carries members that only tests use, or that nothing uses.

## Depends on

- 184

## Checklist

- [x] **Change:** delete `Style` equality, `LayoutResults` equality, `YGValue` and its conversions, `ToCssString`, the
      bit helpers, the unused extension classes, and `FloatOptional.Zero`. Replace `LayoutableChildren<T>` and
      `ILayoutableNode` with a version for `Node` only. Delete the duplicate tests.
- [x] **Also:** correct the two wrong Design region statements that remain, at `YGEnums.cs:12` and
      `FloatOptional.cs:11`.

## Constraints

- **Leave for task 189:** the unused parts of `SmallValueBuffer` and `StyleValueHandle`.
- Do not run beside task 182, task 184, task 189, task 190: they edit the same files in `node/`, `config/` or `style/`.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.
- Breaking changes are fine: the package is a beta. Promise no speed gain unless a benchmark shows one.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T16 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-style-02, RR-style-05, RR-style-09, RR-node-10 in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.
