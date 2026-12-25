# Delete unused configuration, tooling code, and leftover files

## Description

The repository carries configuration, tooling code and files that nothing uses.

## Checklist

- [ ] **Configuration:** follow the exact delete and keep lists under RR-tooling-05 in `disposition.md`. Remove the
      `TWA002` entry from the suppression baseline in the same change.
- [ ] **Release notes:** delete `PackageReleaseNotes`, or point it at the GitHub releases page.
- [ ] **`verify-samples`:** delete the parts for sample projects, `{outdir}`, and reading the framework. Keep runfile
      discovery, timeouts, the argument file, and the output check.
- [ ] **Leftover files:** `.opencode/agent/`, `.opencode/command/`, `.opencode/themes/`, `spikes/`, the
      `oracle-ci-fix-1` prompt file, and `tests/.gitkeep`. If task 193 lands before task 192, it also removes
      `spikes/overview.md`.

## Constraints

- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T21 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-tooling-04, RR-tooling-05, RR-tooling-06, RR-consumer-05, RR-consumer-07 in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.
