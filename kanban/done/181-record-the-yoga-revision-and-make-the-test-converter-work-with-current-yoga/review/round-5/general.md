# Review round 5 — general

Written by the host from review/round-5/verdict.json.

- Scope reviewed: 94d4fbdcfee89f438abb28a4992b5bad7afcadee..01c52abbe17c7f791019f619e6023319ed184d53
- Round: 5
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: runfiles/port-generated-tests.cs:47

Opportunity. The converter wrote PortRevision into every header without checking which commit the Yoga checkout was at, so a header could name the wrong revision. Fixed in 3cc1f77 and kept in ab3e19c: it compares the checkout's HEAD with PortRevision before any conversion, exits 1 before writing on a mismatch, and warns in --check mode. The converter did not change in this round's delta.

### M2 — Severity: nit — Status: fixed

- Location: runfiles/port-generated-tests.cs:15

Opportunity. The baseline date sat in the Purpose region, away from the PortRevision value it describes, so the two could drift apart. Fixed: the date is removed and PortRevision is the only recorded value. Unchanged in this round's delta.

### M3 — Severity: nit — Status: fixed

- Location: runfiles/port-generated-tests.cs:16

Opportunity. The Purpose region said task 175 (Flexbox 2b0b106) ports four later Yoga commits before that was true on master. Fixed by events: PR #37 merged as fe05826. After the merges, this branch has no source differences from its merge base with master.

### M4 — Severity: bug — Status: fixed

- Location: runfiles/port-generated-tests.cs:47

Violation. The HEAD check started git with System.Diagnostics.ProcessStartInfo, which BannedSymbols.txt bans in favour of TimeWarp.Amuru Shell.Builder. Fixed in ab3e19c: the runfile uses Shell.Builder("git") with CaptureAsync, checks Success and the trimmed Stdout, and prints the captured Stderr before its own error. Unchanged in this round's delta.

### M5 — Severity: suggestion — Status: fixed

- Location: AGENTS.md:4

Opportunity. The temporary Yoga revision link that master's AGENTS.md assigned to this task was not replaced. Fixed: AGENTS.md:3-4 links to runfiles/port-generated-tests.cs and names PortRevision without copying the hash, the sentence about task 181 is deleted, and the why-note is updated. The merge in e84a2e2 keeps this along with task 178's dev test filter instructions, and the old lowercase agents.md is gone.

### M6 — Severity: nit — Status: fixed

- Location: .editorconfig:455

Opportunity. Two raised TWA0038 line limits outlived their entries in line-cap-baseline.json. Fixed: the CalculateLayoutTests.cs (622) and FlexDistributionTests.cs (554) pairs are deleted. The files are 447 and 137 lines, under the default limit of 500.

## Reviewer notes

Reviewed the delta 94d4fbd..01c52ab: the M5 and M6 fixes, the two merges of origin/master (5af0c0b, e84a2e2), and the work.md record. Read the AGENTS.md merge resolution, the .editorconfig and line-cap-baseline.json changes, the full converter, and the start of the dev test command that came from master. The non-kanban diff against merge base 190759d holds only this task's files, with no changes under source, tools or .github. A shell comparison of the 25 generated suites with origin/master found everything after the header identical, 542 test methods, 47 skip lines, and the baseline revision in every header. A trial merge with current origin/master reports no conflicts. The goal restatement matches task.md, so no misread is recorded. Conclusion: M1 to M6 are all fixed and there are no new findings. No build, test suite, audit or converter was run. CI on PR #40 was still in progress on e84a2e2, and the full suite was not recorded as re-run after the last merge, so CI is the remaining confirmation.
