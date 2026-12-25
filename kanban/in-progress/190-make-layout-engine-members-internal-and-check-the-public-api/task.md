# Make layout engine members internal and check the public API

## Description

Many members of the layout engine are public by accident.

## Depends on

- 182
- 183
- 184
- 187
- 188
- 189

## Checklist

- [x] **Change:** make the listed members of `Node`, `LayoutResults`, and `Style` internal, including the 38 layout
      queries on `Style`. `MarkDirtyAndPropagate` stays public, because a node whose measured content changes has no
      other way to ask for a new layout.
- [x] **Keep public:** the computed results that callers read. `timewarp-tui` reads them through `Node.Layout`.
- [x] **Check:** add a public API baseline, so that each new public member is a deliberate choice.

## Constraints

- **Why last:** the baseline then records the smaller API once.
- Do not run beside task 182, task 184, task 188, task 189: they edit the same files in `node/`, `config/` or `style/`.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.
- Breaking changes are fine: the package is a beta. Promise no speed gain unless a benchmark shows one.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T18 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-node-06 (includes RR-style-06) in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.
