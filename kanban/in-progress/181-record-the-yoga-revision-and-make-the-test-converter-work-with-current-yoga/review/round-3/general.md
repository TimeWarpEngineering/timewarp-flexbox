# Review round 3 — general

Written by the host from review/round-3/verdict.json.

- Scope reviewed: cf5f8284aaa9ddfbcee192b5323c28eaf318e4b5..b203055f33a910420b2849548437242392e341ef
- Round: 3
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: runfiles/port-generated-tests.cs:47

Opportunity. The converter wrote PortRevision into every header without checking which commit the Yoga checkout was at, so a header could name the wrong revision. Fixed in 3cc1f77 and kept in ab3e19c: it reads HEAD with git rev-parse and compares it with PortRevision before any conversion. In write mode a mismatch prints both commits and the recovery steps and exits 1 before writing. In --check mode it warns and still compares. An unreadable HEAD is an error in both modes.

### M2 — Severity: nit — Status: fixed

- Location: runfiles/port-generated-tests.cs:15

Opportunity. The baseline date was in the Purpose region, away from the PortRevision value it described, so it could go stale. Fixed in 3cc1f77: the date is removed and PortRevision is the only record of the baseline in the converter.

### M3 — Severity: nit — Status: wontfix

- Location: runfiles/port-generated-tests.cs:16

Opportunity. The Purpose region says task 175 (Flexbox 2b0b106) ports four later Yoga commits, but that work is in PR #37, which was still open when checked in this round. Rationale for wontfix: the task asks for these commits to be recorded, and the statement becomes true when PR #37 merges. Merge PR #37 before this one. No code change is needed here.

### M4 — Severity: bug — Status: fixed

- Location: runfiles/port-generated-tests.cs:47

Violation. The HEAD check started git with System.Diagnostics.ProcessStartInfo, which BannedSymbols.txt bans in favour of TimeWarp.Amuru Shell.Builder; the file's NoWarn=RS0030 hid the diagnostic. Fixed in ab3e19c: the runfile references TimeWarp.Amuru and uses Shell.Builder("git") with CaptureAsync, checks Success and the trimmed Stdout, and prints the captured Stderr before the converter's own error. The System.Diagnostics using is gone. Messages and exit codes are unchanged, and work.md records that the smoke runs were repeated.

## Reviewer notes

Reviewed the delta cf5f828..b203055: the converter change in ab3e19c and the work.md updates. The M4 fix follows the rule in BannedSymbols.txt and the pattern in runfiles/build.cs and runfiles/test.cs, and TimeWarp.Amuru is already versioned in Directory.Packages.props. The failure path covers a failed git command and empty output, and git's captured error text is forwarded. The mismatch branch still stops before writing in write mode and warns in --check mode. ReadAllBytesAsync and WriteAllTextAsync replace their sync forms with the same encoding, so output bytes are unaffected. No generated file changed in this pass. The restated goal matches the original task, so there is no misread to record. The recorded results cover the changed code, including the unreadable-HEAD case with and without --check. PRs #36 and #37 were checked with gh and are both open. No new findings.
