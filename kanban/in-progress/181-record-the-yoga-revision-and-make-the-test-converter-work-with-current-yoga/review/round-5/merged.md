# Review round 5 — merged

Written by the host from review/round-5/verdict.json.

- Scope reviewed: 94d4fbdcfee89f438abb28a4992b5bad7afcadee..01c52abbe17c7f791019f619e6023319ed184d53
- Round: 5
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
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

Opportunity. The converter wrote PortRevision into every header without checking which commit the Yoga checkout was at, so a header could name the wrong revision. Fixed in 3cc1f77 and kept in ab3e19c: it compares the checkout's HEAD with PortRevision before any conversion, exits 1 before writing on a mismatch, and warns in --check mode. The converter did not change in this round's delta.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:15

Opportunity. The baseline date sat in the Purpose region, away from the PortRevision value it describes, so the two could drift apart. Fixed: the date is removed and PortRevision is the only recorded value. Unchanged in this round's delta.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:16

Opportunity. The Purpose region said task 175 (Flexbox 2b0b106) ports four later Yoga commits before that was true on master. Fixed by events: PR #37 merged as fe05826. After the merges, this branch has no source differences from its merge base with master.

### M4 — Severity: bug — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:47

Violation. The HEAD check started git with System.Diagnostics.ProcessStartInfo, which BannedSymbols.txt bans in favour of TimeWarp.Amuru Shell.Builder. Fixed in ab3e19c: the runfile uses Shell.Builder("git") with CaptureAsync, checks Success and the trimmed Stdout, and prints the captured Stderr before its own error. Unchanged in this round's delta.

### M5 — Severity: suggestion — Status: fixed

- Axis: general
- Location: AGENTS.md:4

Opportunity. The temporary Yoga revision link that master's AGENTS.md assigned to this task was not replaced. Fixed: AGENTS.md:3-4 links to runfiles/port-generated-tests.cs and names PortRevision without copying the hash, the sentence about task 181 is deleted, and the why-note is updated. The merge in e84a2e2 keeps this along with task 178's dev test filter instructions, and the old lowercase agents.md is gone.

### M6 — Severity: nit — Status: fixed

- Axis: general
- Location: .editorconfig:455

Opportunity. Two raised TWA0038 line limits outlived their entries in line-cap-baseline.json. Fixed: the CalculateLayoutTests.cs (622) and FlexDistributionTests.cs (554) pairs are deleted. The files are 447 and 137 lines, under the default limit of 500.

## Reviewer summary

Round 5 review of task 181, covering everything since round 4 (94d4fbd to 01c52ab). It is clean: M5 and M6 are fixed, there are no new findings, and the two merges of master brought no earlier finding back.

- M5: AGENTS.md now links to runfiles/port-generated-tests.cs and names PortRevision. The temporary link and the sentence about task 181 are gone.
- M6: the two outdated line limits are gone from .editorconfig. The two test files are 447 and 137 lines, under the normal 500 limit.
- Merge: AGENTS.md keeps the text from tasks 177 and 178 alongside this task's link. Outside kanban, the branch differs from its merge base with master only in this task's own files. A trial merge with the current origin/master has no conflicts.
- Generated suites: I compared all 25 files with master. Everything after the header is identical, with 542 tests, 47 listed skips and the revision in every header.

The implementer's goal restatement matches the task, so there is no misread to record.

I ran no build, test suite, audit or converter.

Before merging:
- CI on PR #40 was still running when I finished, on e84a2e2. The reviewed commit 01c52ab was not on the PR yet. After the last merge the implementer recorded a build, an audit and filtered tests, but not a full test run, so CI has to confirm all 542 tests.
- The older validation steps in work.md use `dotnet fixie`, which stopped being a local tool when task 178 merged. The newer section, "Resume after task 178", has the working `./bin/dev test --filter` commands.

I added the round 5 disposition to work.md and left it unstaged for the host.
