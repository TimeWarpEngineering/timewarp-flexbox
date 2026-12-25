# Review round 4 — general

Written by the host from review/round-4/verdict.json.

- Scope reviewed: 0f8f43997b2617c10cbbd306f823e4279bef3eb0..94d4fbdcfee89f438abb28a4992b5bad7afcadee
- Round: 4
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: runfiles/port-generated-tests.cs:47

Opportunity. The converter wrote PortRevision into every header without checking which commit the Yoga checkout was at, so a header could name the wrong revision. Fixed in 3cc1f77 and kept in ab3e19c: it compares the checkout's HEAD with PortRevision before any conversion, exits 1 before writing on a mismatch, and warns in --check mode. The converter did not change in this round's delta.

### M2 — Severity: nit — Status: fixed

- Location: runfiles/port-generated-tests.cs:15

Opportunity. The baseline date was in the Purpose region, away from the PortRevision value it described, so it could go stale. Fixed in 3cc1f77: the date is removed and PortRevision is the only record of the baseline in the converter.

### M3 — Severity: nit — Status: fixed

- Location: runfiles/port-generated-tests.cs:16

Opportunity. The Purpose region says task 175 (Flexbox 2b0b106) ports four later Yoga commits, which was not yet true on master while PR #37 was open. Fixed by events: PR #37 merged as fe05826 and 2b0b106 is an ancestor of origin/master. This branch also carries the same source and tests, so the statement is true on both.

### M4 — Severity: bug — Status: fixed

- Location: runfiles/port-generated-tests.cs:47

Violation. The HEAD check started git with System.Diagnostics.ProcessStartInfo, which BannedSymbols.txt bans in favour of TimeWarp.Amuru Shell.Builder. Fixed in ab3e19c: the runfile uses Shell.Builder("git") with CaptureAsync, checks Success and the trimmed Stdout, and prints the captured Stderr before the converter's own error.

### M5 — Severity: suggestion — Status: open

- Location: AGENTS.md:4

Opportunity. The temporary Yoga revision link that master's AGENTS.md assigns to this task is not replaced. Trigger (produced): PR #36 (task 177) merged as c19c80b, and AGENTS.md:4-7 on origin/master links to a frozen commit of task 181's to-do checklist and says "As part of task 181, replace this temporary link with a relative link to the revision recorded beside the test converter." This PR now merges second and does not touch the file. Impact: after merge the instruction names a finished task, so nobody is left to do it, and agents are sent to an old checklist that will not follow later changes to PortRevision. Fix: bring origin/master into this branch first (the branch still has the old lowercase agents.md, so do not create a second file), then in AGENTS.md link to runfiles/port-generated-tests.cs, name PortRevision as the recorded value without copying the hash, and delete the sentence about task 181. Update the trailing why-note in the same edit. Recurrence: the link points at the single recorded value, so it cannot go stale when the revision moves.

### M6 — Severity: nit — Status: open

- Location: .editorconfig:455

Opportunity. Two raised line limits outlive the baseline entries they mirror. Trigger (produced): this delta removes CalculateLayoutTests.cs and FlexDistributionTests.cs from line-cap-baseline.json, but .editorconfig:455-456 still sets TWA0038.max_lines = 622 and lines 459-460 still set 554 for them. The files are now 447 and 137 lines. PR #37 left the same pairs on master. Impact: the comment above these entries says max_lines is the recorded count and every other file keeps 500, but the analyzer would let these two files grow past 500. Fix: delete both pairs, as this task already does for the 16 generated suites. Recurrence: a proposed ganda repo audit check that every TWA0038.max_lines entry has a matching entry in line-cap-baseline.json.

## Reviewer notes

Reviewed the delta b203055..94d4fbd: fix commit 1a2b873 (FlexDistribution.cs, FlexLine.cs, three algorithm test files, line-cap-baseline.json) and the work.md updates. git diff of fe05826 against HEAD over source and the algorithm tests is empty, so the copied change is exactly what PR #37 merged and what its own reviews covered. The removed algorithm tests are part of that merged change. The baseline JSON differs from origin/master only by the 16 generated-suite entries, so it only shrinks. A local git merge-tree of HEAD with origin/master is clean. The pushed head 1a2b873 conflicts only in this task's work.md. Checking the code this delta reaches found two leftovers: the AGENTS.md link that merged task 177 assigns to this task (M5), and two .editorconfig limits without baseline entries (M6). The restated goal matches the original task, so there is no misread to record. The record covers the build and says CI execution is pending for the copied tests. The recorded run of the 542 generated tests predates the copied layout change, and gh reports no CI run for the current PR head, so CI on the final head has to confirm them.
