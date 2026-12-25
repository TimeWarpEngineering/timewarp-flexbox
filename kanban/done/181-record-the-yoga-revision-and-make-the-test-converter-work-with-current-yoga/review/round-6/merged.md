# Review round 6 — merged

Written by the host from review/round-6/verdict.json.

- Scope reviewed: 91c3f8e87253e0168f2c87399f47a43d2e5b9cd2..d4f131a0f25530ee81ce547bf05b1c0e31ca1fe0
- Round: 6
- Axis: merged
- Reviewer: implementer-grok (grok-4.7)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 2 | 0 |
| nit | 0 | 3 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:47

Opportunity. The converter wrote PortRevision into every header without checking which commit the Yoga checkout was at, so a header could name the wrong revision. Fixed in 3cc1f77 and kept in ab3e19c: it compares the checkout HEAD with PortRevision before any conversion, exits 1 before writing on a mismatch, and warns in --check mode. The converter did not change in this round's delta.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:15

Opportunity. The baseline date sat in the Purpose region, away from the PortRevision value it describes, so the two could drift apart. Fixed: the date is removed and PortRevision is the only recorded value. Unchanged in this round's delta.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:16

Opportunity. The Purpose region said task 175 ports four later Yoga commits before that was true on master. Fixed by events: PR #37 merged as fe05826. This round's merges do not change source relative to the merged master except by taking master's later deletions.

### M4 — Severity: bug — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:47

Violation. The HEAD check started git with System.Diagnostics.ProcessStartInfo, which BannedSymbols.txt bans in favour of TimeWarp.Amuru Shell.Builder. Fixed in ab3e19c: the runfile uses Shell.Builder("git") with CaptureAsync, checks Success and the trimmed Stdout, and prints the captured Stderr before its own error. Unchanged in this round's delta.

### M5 — Severity: suggestion — Status: fixed

- Axis: general
- Location: AGENTS.md:4

Opportunity. The temporary Yoga revision link that master's AGENTS.md assigned to this task was not replaced. Fixed: AGENTS.md links to runfiles/port-generated-tests.cs and names PortRevision without copying the hash, the sentence about task 181 is deleted, and the why-note is updated. This round's merges left that text in place beside the task 177 and 178 instructions.

### M6 — Severity: nit — Status: fixed

- Axis: general
- Location: .editorconfig:455

Opportunity. Two raised TWA0038 line limits outlived their entries in line-cap-baseline.json. Fixed: the CalculateLayoutTests.cs (622) and FlexDistributionTests.cs (554) pairs are deleted. The files are 447 and 133 lines, under the default limit of 500. The later merge resolutions kept those deletions and did not raise any shared cap.

## Reviewer summary

Round 6 reviewed the delta since round 5, from 01c52ab to d4f131a. That delta is three merges of origin/master (layout invalidation, the event-system removal, and immutable config) plus the kitchen record. M1 through M6 stay fixed, and there are no new findings. The converter, AGENTS.md, and the 25 generated suites are unchanged; every generated header still names Yoga d0396793b301. The two conflicted merges kept the shrink-only line caps: shared entries are at or below the merged master, the old generated *.cs limits stayed deleted, and the files that lost a raised limit are under 500 lines (CalculateLayoutTests 447, FlexDistributionTests 133, LayoutResultsTests 498, ConfigTests 329). Lowered caps match the current line counts, checked with wc -l. AGENTS.md still carries the task 177 and 178 text and the PortRevision link. The goal restatement matches the task, so no misread is recorded. The Results record covers the build, the audit, and a filtered run for each merged test file. No build, test suite, or audit was run. The round 6 disposition is in work.md and left unstaged. origin/master has four later commits, all kanban files.
