# Review framework

## Budget (by-diff)

- Lines changed: 70
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Scope and roster (review oracle, 2026-11-29)

- **Host task:** kanban/in-progress/164-refresh-outdated-nu-get-packages-in-time-warp-engineering-timewarp-flexbox/
- **Diff scope:** branch `task/164-refresh-outdated-nu-get-packages-in-time-warp` vs `master` (product: `Directory.Packages.props`, 4 lines; kitchen: `task.md`). Master is ahead by 2 kanban-only landing commits on `task.md`; no product drift.
- **Plan / brief:** bump six dev-only TimeWarp pins; leave `source/Directory.Build.props` `<Version>` at 2.0.0-beta.3.
- **Reviewer roster:** general (reviewer oracle, Claude Opus 5.5)
- **Session IDs:** review oracle session not reported by harness

## Ground rules

- Reviewer is read-only on product code; writes only under `review/` and `task.md` kitchen sections
- Severity: bug | suggestion | nit — Status starts as open
- Zero issues is a valid outcome
- No full build, test run, audit, or hooks; recorded `## Results` / `### How to validate`, host audit node, and CI own those
- Prior rounds are immutable; new work goes in `round-(N+1)/`
