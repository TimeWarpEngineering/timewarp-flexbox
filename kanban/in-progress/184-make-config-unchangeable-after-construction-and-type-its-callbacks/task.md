# Make Config unchangeable after construction and type its callbacks

## Description

`Config` can change after nodes use it, which needs version checks everywhere, and its callbacks pass `object`.

## Depends on

- 182

## Checklist

- [ ] **Change:** use `init` properties, then delete `Version` and the invalidation check where nothing needs them.
      `SetConfig` must still drop a cached layout when the new config changes the result. Use `Node` and `Config` in
      the clone and log callbacks instead of `object`.
- [ ] **Tests:** `ScaleChangeTests.cs` and `ConfigTests.cs` change a config after use. They must build a new config and
      call `SetConfig`.

## Constraints

- Do not run beside task 182, task 188, task 189, task 190: they edit the same files in `node/`, `config/` or `style/`.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.
- Breaking changes are fine: the package is a beta. Promise no speed gain unless a benchmark shows one.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T12 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-node-04, RR-node-08, RR-node-09 in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.
