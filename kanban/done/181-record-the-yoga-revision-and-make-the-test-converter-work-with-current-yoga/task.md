# Record the Yoga revision and make the test converter work with current Yoga

## Description

Nothing records which Yoga revision this port came from, and the test converter cannot read current Yoga. Both are needed before the port can catch up.

## Checklist

- [x] **Record:** Yoga `d0396793b301` (2026-06-30). The converter reproduces all 25 generated files from it, apart from
      the order of two `using` lines. Keep the value in one place beside the converter, and have the converter write
      it into each generated header.
- [x] **Also record** the later Yoga commits that are already ported, such as those in task 175. Otherwise the revision
      understates what the port contains.
- [x] **Converter:** translate the `YGErrataNone` and `WebFlexBasis` lines, skip tests that use enum members the port
      lacks, accept any file name, fix the `using` order, and list skipped tests in the header. Add a `--check` option.
- [x] **Output names:** write `*.g.cs`, and delete the 16 pairs of line limits in `.editorconfig` and
      `line-cap-baseline.json`. `IntrinsicSizeMeasure.cs` is hand-written and keeps its name.
- [x] **Done when:** the suite is regenerated at the recorded revision with the same 542 tests, and they pass.

## Constraints

- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T8 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-algorithm-05 (part 1), RR-conformance-02, RR-conformance-03 in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.

## Resume note

2026-12-25

```text
The branch only conflicts with origin/master in AGENTS.md, because task 178 merged in between. First merge origin/master into the task branch and resolve AGENTS.md so that both changes stand: the text from tasks 177 and 178, and this task's link to PortRevision. Run the tests that cover the merged files, commit and push. The findings of the earlier reviews are fixed, so do not reopen them unless the merge brings one back.
```

2026-12-25

```text
Master moved again (tasks 184 and 188). The branch conflicts with origin/master only in .editorconfig and .tools/timewarp/ganda/audit/line-cap-baseline.json. First merge origin/master into the task branch and resolve those two files: keep the lower limits of origin/master, keep this task's removal of the limits for the old generated .cs files, and add no new or higher limits. Run the tests that cover the merged files, commit and push. The earlier review findings are fixed and approved, so do not reopen them unless the merge brings one back.
```

2026-12-25

```text
Fix the two findings that review round 7 left open: M7 (the converter and immutable Config) and M6 (the two outdated line limits in .editorconfig, for CalculateLayoutTests.cs and FlexDistributionTests.cs). First merge origin/master into the task branch, which has no conflicts now, and keep its lower line limits. Add no new or higher limits. Run the converter with --check and the tests that cover the change, commit and push. M1 to M5 are fixed, so do not reopen them.
```
