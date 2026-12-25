# Port the missing Yoga fixes one step at a time

## Description

Bring the port up to date with current Yoga.

## Depends on

- 175
- 181
- 185

## Checklist

- [ ] **Known work:** the nine fixes in the RR-algorithm-05 table, and the commits under "Upstream commits behind the
      failures" in the `conformance` file. task 175 will already have ported `b6c58a63`.
- [ ] **First step:** list Yoga's layout commits since `d0396793b301`. The review did not make a full comparison, so
      there may be more. Choose the steps from that list.
- [ ] **Done when:** every layout fix on that list is ported or has a recorded reason to skip it, and the regenerated tests
      pass at the new recorded revision, apart from the features that have their own tasks (see Constraints).

## Constraints

- **How far behind on 2026-12-25:** 155 commits since `d0396793b301` (2026-06-30), 114 of them in the `yoga/` source, and about 40 of those are for grid layout, which has its own task, 199. Yoga also moved many of them in one burst on 2026-12-01 to 2026-12-03. Count again when this starts.
- **Shape:** a parent task with one child for each step. Each child moves the recorded revision forward in Yoga's
  commit order, ports every layout fix up to it, regenerates the tests, and ends with a green suite.
- **Every feature counts, used or not.** Steven, 2026-12-25: match Yoga feature by feature, including features we do
  not use yet. These have their own tasks: 148 (`FixFlexBasisFitContent`), 149 (automatic minimum size), 197 (`order`),
  198 (`overflow: clip`) and 199 (grid layout). If the first step finds a feature that none of these covers, file a
  backlog task for it. Do not leave it out.
- **Size:** at the review's Yoga revision, `314274dac769`, 114 of 671 converted tests failed. That was one run, so
  count again after task 175 and task 181.
- Do not run beside task 175, task 180, task 185: they edit the same files in `algorithm/`.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T9 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-algorithm-05 (part 2) in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.
