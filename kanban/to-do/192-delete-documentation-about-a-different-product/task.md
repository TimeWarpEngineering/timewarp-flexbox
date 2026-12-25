# Delete documentation about a different product

## Description

23 documents describe a different product.

## Depends on

- 177
- 178

## Checklist

- [ ] **Change:** delete the 23 files that remain after task 178: `documentation/` and the overviews in `benchmarks/`,
      `samples/`, `test/`, and `spikes/`. Add `documentation/.gitkeep`, because `ganda repo audit` requires the folder.

## Constraints

- **Why after task 177:** the testing conventions move to `AGENTS.md` first.
- **Not challenged:** the `.gitkeep` step was added in disposition from the audit source.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T20 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-consumer-04 in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.
