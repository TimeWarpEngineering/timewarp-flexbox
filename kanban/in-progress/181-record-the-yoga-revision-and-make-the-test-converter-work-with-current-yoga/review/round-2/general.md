# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 78a88bab5001476e7790cc3efb7be7f8d272511e..cf5f8284aaa9ddfbcee192b5323c28eaf318e4b5
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: runfiles/port-generated-tests.cs:46

Opportunity. The converter wrote PortRevision into every header without checking which commit the Yoga checkout was at, so a header could name the wrong revision. Fixed in 3cc1f77: it runs git rev-parse HEAD in the checkout and compares the result with PortRevision before any conversion. In write mode a mismatch prints both commits and the recovery steps and exits 1 before writing. In --check mode it prints a warning and still compares. An unreadable HEAD is an error in both modes. work.md records runs at the baseline and at 314274dac769.

### M2 — Severity: nit — Status: fixed

- Location: runfiles/port-generated-tests.cs:14

Opportunity. The baseline date was in the Purpose region, away from the PortRevision value it described, so it could go stale. Fixed in 3cc1f77: the date is removed and PortRevision is the only record of the baseline in the converter.

### M3 — Severity: nit — Status: wontfix

- Location: runfiles/port-generated-tests.cs:15

Opportunity. The Purpose region says task 175 (Flexbox 2b0b106) ports four later Yoga commits, but 2b0b106 is not an ancestor of this branch and PR #37, which holds it, is still open. Trigger (produced): this task merges before PR #37. Impact: until #37 merges, the record says the library has fixes it does not have. Fix: merge PR #37 first; no code change is needed. Wontfix because the task names task 175's commits as ones to record, work.md says they are on a separate branch, and the statement becomes true when #37 merges. If #37 is abandoned or squashed, correct these lines.

### M4 — Severity: bug — Status: open

- Location: runfiles/port-generated-tests.cs:48

Violation. The new HEAD check starts git with System.Diagnostics.Process and ProcessStartInfo. BannedSymbols.txt bans T:System.Diagnostics.ProcessStartInfo with the message 'Use TimeWarp.Amuru Shell.Builder instead', and Directory.Build.props wires that list into the banned-API analyzer. Trigger (produced): line 48 in the committed file. The runfile's existing NoWarn=RS0030, which predates this task when the file's only banned use was Console, hides the diagnostic, so a clean build and audit do not show it. Impact: this is the only ProcessStartInfo use in the repo's C# code, and it breaks an enforced rule without being reported. Fix: add '#:package TimeWarp.Amuru' as runfiles/build.cs and runfiles/test.cs do, and replace the Process block with 'CommandOutput output = await Shell.Builder("git").WithArguments("-C", inputs[0], "rev-parse", "--verify", "HEAD").CaptureAsync();'. Use output.Success and output.Stdout.Trim(), keep the current messages and exit codes, print output.Stderr when git fails because CaptureAsync does not stream it, and drop 'using System.Diagnostics;'. Then repeat the recorded smoke runs of the converter. Recurrence: RS0030 already covers this. It would report a repeat if the file-wide NoWarn were narrowed to the Console lines, which is optional here.

## Reviewer notes

Reviewed the delta from bce4bd7 to cf5f828: the HEAD check and Purpose text in runfiles/port-generated-tests.cs, and the updated record in work.md. No other file changed.

M1 is fixed. The comparison runs before any output path is touched, so a write from the wrong commit cannot leave partial files. The prefix comparison suits the 12-character recorded value. --check still works against newer Yoga and now says the revisions differ.

M2 is fixed. The date is gone, and the rewritten Purpose text matches what the code does.

M3 is unchanged. PR #37 is still open and still contains 2b0b106.

New finding M4: the HEAD check uses ProcessStartInfo, which BannedSymbols.txt bans in favor of Amuru. The file-wide RS0030 suppression, which existed before this task, hides it. The other two runfiles already reference Amuru.

All 25 generated files carry the recorded baseline line. The implementer restatement still matches the task, so there is no misread to record.

Recorded validation covers the fix: a write run at the baseline, a refused write and a --check run at 314274dac769, and an audit with 46 checks passing. I did not re-run any of them.
