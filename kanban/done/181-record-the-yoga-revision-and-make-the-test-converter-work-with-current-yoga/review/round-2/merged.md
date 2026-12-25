# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 78a88bab5001476e7790cc3efb7be7f8d272511e..cf5f8284aaa9ddfbcee192b5323c28eaf318e4b5
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 1 | 1 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:46

Opportunity. The converter wrote PortRevision into every header without checking which commit the Yoga checkout was at, so a header could name the wrong revision. Fixed in 3cc1f77: it runs git rev-parse HEAD in the checkout and compares the result with PortRevision before any conversion. In write mode a mismatch prints both commits and the recovery steps and exits 1 before writing. In --check mode it prints a warning and still compares. An unreadable HEAD is an error in both modes. work.md records runs at the baseline and at 314274dac769.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:14

Opportunity. The baseline date was in the Purpose region, away from the PortRevision value it described, so it could go stale. Fixed in 3cc1f77: the date is removed and PortRevision is the only record of the baseline in the converter.

### M3 — Severity: nit — Status: wontfix

- Axis: general
- Location: runfiles/port-generated-tests.cs:15

Opportunity. The Purpose region says task 175 (Flexbox 2b0b106) ports four later Yoga commits, but 2b0b106 is not an ancestor of this branch and PR #37, which holds it, is still open. Trigger (produced): this task merges before PR #37. Impact: until #37 merges, the record says the library has fixes it does not have. Fix: merge PR #37 first; no code change is needed. Wontfix because the task names task 175's commits as ones to record, work.md says they are on a separate branch, and the statement becomes true when #37 merges. If #37 is abandoned or squashed, correct these lines.

### M4 — Severity: bug — Status: open

- Axis: general
- Location: runfiles/port-generated-tests.cs:48

Violation. The new HEAD check starts git with System.Diagnostics.Process and ProcessStartInfo. BannedSymbols.txt bans T:System.Diagnostics.ProcessStartInfo with the message 'Use TimeWarp.Amuru Shell.Builder instead', and Directory.Build.props wires that list into the banned-API analyzer. Trigger (produced): line 48 in the committed file. The runfile's existing NoWarn=RS0030, which predates this task when the file's only banned use was Console, hides the diagnostic, so a clean build and audit do not show it. Impact: this is the only ProcessStartInfo use in the repo's C# code, and it breaks an enforced rule without being reported. Fix: add '#:package TimeWarp.Amuru' as runfiles/build.cs and runfiles/test.cs do, and replace the Process block with 'CommandOutput output = await Shell.Builder("git").WithArguments("-C", inputs[0], "rev-parse", "--verify", "HEAD").CaptureAsync();'. Use output.Success and output.Stdout.Trim(), keep the current messages and exit codes, print output.Stderr when git fails because CaptureAsync does not stream it, and drop 'using System.Diagnostics;'. Then repeat the recorded smoke runs of the converter. Recurrence: RS0030 already covers this. It would report a repeat if the file-wide NoWarn were narrowed to the Console lines, which is optional here.

## Reviewer summary

Round 2 review of task 181, covering the fix pass since round 1. M1 and M2 are fixed. The M1 fix introduced one new problem, M4, which needs a small fix pass.

Fixed:
- M1: the converter now reads the Yoga checkout's HEAD before converting. On a mismatch it stops before writing, names both commits and says how to recover. With --check it warns and still compares.
- M2: the separate baseline date is gone, so PortRevision is the only record of the baseline in the converter.

Open:
- M4 (bug): the new HEAD check starts git with ProcessStartInfo. BannedSymbols.txt bans that type and says to use TimeWarp.Amuru Shell.Builder. The file already suppressed RS0030, so the build and audit did not report it. The converter behaves correctly; this breaks a repo rule, and the fix is a few lines.

Not blocking:
- M3 (nit, wontfix): PR #37, which holds task 175's ports, is still open. Merge it before this one.

The fix pass changed only the converter and work.md, and all 25 generated files still carry the recorded baseline. I ran no build, tests, audit or converter. The recorded results cover the new check in both modes, at the baseline and at a newer Yoga commit. I updated the review disposition in work.md.

Follow-up from round 1 still stands: the AGENTS.md in task 177's PR #36 has a temporary link that should point to the recorded revision, so whichever of the two merges second has to make that edit.

## Reviewer detail

fix pass needed for open findings M4
