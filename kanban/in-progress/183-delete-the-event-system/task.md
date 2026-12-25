# Delete the event system

## Description

Only tests subscribe to the event system, and every publish takes a process-wide lock.

## Checklist

- [ ] **Change:** delete `event/Event.cs`, its tests, every publish call, and the two parameters passed through layout
      only for events.

## Constraints

- **Why now:** only tests subscribe, and every publish takes a process-wide lock. If diagnostics are wanted later,
  use a .NET `EventSource` or `ActivitySource`.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.
- Breaking changes are fine: the package is a beta. Promise no speed gain unless a benchmark shows one.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T11 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-node-05 in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.
