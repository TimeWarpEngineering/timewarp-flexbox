# Review round 4 — merged

Written by the host from review/round-4/verdict.json.

- Scope reviewed: 0f8f43997b2617c10cbbd306f823e4279bef3eb0..94d4fbdcfee89f438abb28a4992b5bad7afcadee
- Round: 4
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 1 | 1 | 0 |
| nit | 1 | 2 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:47

Opportunity. The converter wrote PortRevision into every header without checking which commit the Yoga checkout was at, so a header could name the wrong revision. Fixed in 3cc1f77 and kept in ab3e19c: it compares the checkout's HEAD with PortRevision before any conversion, exits 1 before writing on a mismatch, and warns in --check mode. The converter did not change in this round's delta.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:15

Opportunity. The baseline date was in the Purpose region, away from the PortRevision value it described, so it could go stale. Fixed in 3cc1f77: the date is removed and PortRevision is the only record of the baseline in the converter.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:16

Opportunity. The Purpose region says task 175 (Flexbox 2b0b106) ports four later Yoga commits, which was not yet true on master while PR #37 was open. Fixed by events: PR #37 merged as fe05826 and 2b0b106 is an ancestor of origin/master. This branch also carries the same source and tests, so the statement is true on both.

### M4 — Severity: bug — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:47

Violation. The HEAD check started git with System.Diagnostics.ProcessStartInfo, which BannedSymbols.txt bans in favour of TimeWarp.Amuru Shell.Builder. Fixed in ab3e19c: the runfile uses Shell.Builder("git") with CaptureAsync, checks Success and the trimmed Stdout, and prints the captured Stderr before the converter's own error.

### M5 — Severity: suggestion — Status: open

- Axis: general
- Location: AGENTS.md:4

Opportunity. The temporary Yoga revision link that master's AGENTS.md assigns to this task is not replaced. Trigger (produced): PR #36 (task 177) merged as c19c80b, and AGENTS.md:4-7 on origin/master links to a frozen commit of task 181's to-do checklist and says "As part of task 181, replace this temporary link with a relative link to the revision recorded beside the test converter." This PR now merges second and does not touch the file. Impact: after merge the instruction names a finished task, so nobody is left to do it, and agents are sent to an old checklist that will not follow later changes to PortRevision. Fix: bring origin/master into this branch first (the branch still has the old lowercase agents.md, so do not create a second file), then in AGENTS.md link to runfiles/port-generated-tests.cs, name PortRevision as the recorded value without copying the hash, and delete the sentence about task 181. Update the trailing why-note in the same edit. Recurrence: the link points at the single recorded value, so it cannot go stale when the revision moves.

### M6 — Severity: nit — Status: open

- Axis: general
- Location: .editorconfig:455

Opportunity. Two raised line limits outlive the baseline entries they mirror. Trigger (produced): this delta removes CalculateLayoutTests.cs and FlexDistributionTests.cs from line-cap-baseline.json, but .editorconfig:455-456 still sets TWA0038.max_lines = 622 and lines 459-460 still set 554 for them. The files are now 447 and 137 lines. PR #37 left the same pairs on master. Impact: the comment above these entries says max_lines is the recorded count and every other file keeps 500, but the analyzer would let these two files grow past 500. Fix: delete both pairs, as this task already does for the 16 generated suites. Recurrence: a proposed ganda repo audit check that every TWA0038.max_lines entry has a matching entry in line-cap-baseline.json.

## Reviewer summary

Round 4 review of task 181, covering the fix pass since round 3. The fix pass itself is sound, but two small findings are open, so a fix pass is needed.

The fix pass copied the merged task 175 change (PR #37) into this branch. The layout source and algorithm tests are identical to that merge on master, and the line-limit baseline now differs from master only by the 16 generated-suite entries this task removes.

Open:
- M5 (suggestion): PR #36 has merged, and its AGENTS.md on master tells task 181 to replace a temporary link with one to the recorded Yoga revision. This branch does not do that. Round 3 listed it as a follow-up for whichever PR merged second, which is now this one. The branch must bring in master first, because it still has the old lowercase agents.md.
- M6 (nit): .editorconfig still allows 622 and 554 lines for two test files that are now 447 and 137 lines, although their baseline entries are gone.

M3 is now fixed because PR #37 merged. M1, M2 and M4 stay fixed.

I ran no build, tests, audit or converter. Two things to know before merging:
- PR #40 has no CI run for its current head 1a2b873. The last green run was on an earlier commit. The recorded run of the 542 generated tests also predates the copied layout change; fix pass 4 only recompiled. CI on the final head has to confirm them.
- GitHub shows PR #40 as conflicting. The only conflict is in this task's work.md. A local trial merge of the unpushed branch tip 94d4fbd with master is clean, so pushing it should clear the conflict.

I added the round 4 disposition to work.md and left it unstaged for the host.

## Reviewer detail

fix pass needed for open findings M5, M6
