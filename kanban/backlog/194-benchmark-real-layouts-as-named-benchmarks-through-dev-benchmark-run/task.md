# Benchmark real layouts as named benchmarks through dev benchmark run

## Description

The current benchmarks do not measure a real layout, so nothing shows whether a change makes the library faster or slower. Measure real layouts as named benchmarks through `dev benchmark run`, the shared command in TimeWarp.Nuru.DevCli. Later performance sweeps can then compare each attempt with a base.

## Checklist

- [ ] **Change:** measure a first layout (build the tree and calculate) and an update (change a deep child's style,
      then calculate) for each tree. Register them with `DevBenchmarks.AddRepoBenchmarks`.
- [ ] **Done when:** the setup fails if a measured layout does not reach a deep leaf's measure function.

## Constraints

- Keep one benchmark tool. Delete the BenchmarkDotNet project unless the task finds a measurement that only it can make.
- Steven, 2026-12-25: capture this now for later performance sweeps. It is not urgent.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T4 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-consumer-01, RR-consumer-06 in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.
