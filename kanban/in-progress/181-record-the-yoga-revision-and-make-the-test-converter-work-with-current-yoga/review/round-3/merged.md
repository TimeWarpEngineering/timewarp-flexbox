# Review round 3 — merged

Written by the host from review/round-3/verdict.json.

- Scope reviewed: cf5f8284aaa9ddfbcee192b5323c28eaf318e4b5..b203055f33a910420b2849548437242392e341ef
- Round: 3
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 1 | 1 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:47

Opportunity. The converter wrote PortRevision into every header without checking which commit the Yoga checkout was at, so a header could name the wrong revision. Fixed in 3cc1f77 and kept in ab3e19c: it reads HEAD with git rev-parse and compares it with PortRevision before any conversion. In write mode a mismatch prints both commits and the recovery steps and exits 1 before writing. In --check mode it warns and still compares. An unreadable HEAD is an error in both modes.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:15

Opportunity. The baseline date was in the Purpose region, away from the PortRevision value it described, so it could go stale. Fixed in 3cc1f77: the date is removed and PortRevision is the only record of the baseline in the converter.

### M3 — Severity: nit — Status: wontfix

- Axis: general
- Location: runfiles/port-generated-tests.cs:16

Opportunity. The Purpose region says task 175 (Flexbox 2b0b106) ports four later Yoga commits, but that work is in PR #37, which was still open when checked in this round. Rationale for wontfix: the task asks for these commits to be recorded, and the statement becomes true when PR #37 merges. Merge PR #37 before this one. No code change is needed here.

### M4 — Severity: bug — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:47

Violation. The HEAD check started git with System.Diagnostics.ProcessStartInfo, which BannedSymbols.txt bans in favour of TimeWarp.Amuru Shell.Builder; the file's NoWarn=RS0030 hid the diagnostic. Fixed in ab3e19c: the runfile references TimeWarp.Amuru and uses Shell.Builder("git") with CaptureAsync, checks Success and the trimmed Stdout, and prints the captured Stderr before the converter's own error. The System.Diagnostics using is gone. Messages and exit codes are unchanged, and work.md records that the smoke runs were repeated.

## Reviewer summary

Round 3 review of task 181, covering the fix pass since round 2. M4 is fixed, there are no new findings, and nothing is open. The disposition is accepted-exceptions because M3 stays wontfix.

- M4 (fixed): the converter now reads the Yoga checkout's HEAD through TimeWarp.Amuru Shell.Builder instead of the banned ProcessStartInfo. The messages and exit codes are unchanged, and git's own error text is still printed when git fails.
- The same commit made the entry point's file and stderr calls async. That does not change what the converter writes.
- M1 and M2 remain fixed.
- M3 (nit, wontfix): PR #37, which holds task 175's ports, is still open as of this review. Merge it before this one, so that the converter's note about those ports is true.

I ran no build, tests, audit or converter. The implementer's record says the converter smoke runs were repeated after the switch to Amuru, including the unreadable-HEAD case in both modes. The generated files did not change in this pass. I added the round 3 disposition to work.md.

Follow-up from round 1: PR #36 (task 177) is also still open. Its AGENTS.md has a temporary link that should point to the recorded revision, so whichever of the two PRs merges second has to make that edit.
