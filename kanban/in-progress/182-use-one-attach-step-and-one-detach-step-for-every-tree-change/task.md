# Use one attach step and one detach step for every tree change

## Description

Each method that changes a node's children does its own bookkeeping, and some skip a step, so a later layout can be stale.

## Checklist

- [ ] **Change:** add one private attach method and one private detach method, and use them in every method that
      changes children. Delete both `ReplaceChild` overloads. Make `RemoveChild(int)` call `RemoveChild(Node)`.
      `ClearChildren` checks the owner of each child.
- [ ] **Also:** compute `HasContentsChildren` instead of storing a count. Mark the node dirty when
      `IsReferenceBaseline` changes. Keep an internal raw `SetChildren` for the two persistence tests that need it.
- [ ] **Tests:** lay out again after each kind of change, and set `Display.Contents` before and after insertion. In
      `MeasureTests.cs:551,559`, expect `YogaAssertException`.

## Constraints

- Do not run beside task 184, task 188, task 189, task 190: they edit the same files in `node/`, `config/` or `style/`.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.
- Breaking changes are fine: the package is a beta. Promise no speed gain unless a benchmark shows one.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T10 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-node-01, RR-node-02, RR-node-03, RR-conformance-04 in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.
