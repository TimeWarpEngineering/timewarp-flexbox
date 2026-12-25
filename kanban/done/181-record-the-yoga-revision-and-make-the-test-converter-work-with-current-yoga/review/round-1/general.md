# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 0f8f43997b2617c10cbbd306f823e4279bef3eb0..78a88bab5001476e7790cc3efb7be7f8d272511e
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: runfiles/port-generated-tests.cs:92

Opportunity. The converter writes the constant PortRevision into every header but never checks which commit the given Yoga checkout is at. Trigger (produced): someone regenerates from a checkout at another commit. The implementer already ran the converter in --check mode against 314274dac769, and each step of backlog task 195 moves the revision and regenerates. If the checkout and the constant are not moved together, the files are written with 'Yoga port baseline: d0396793b301' although they came from another commit. --check does not catch this, because it writes the same constant into the text it compares; with the same wrong checkout it passes. Impact: the header can name the wrong revision, which is the fact this task exists to record. Fix: read the checkout's HEAD (git -C <yoga-repo> rev-parse HEAD) and compare it with PortRevision. In write mode, stop with an error that names both commits and says to check out the baseline or update PortRevision. In --check mode, print the mismatch and still compare, so that drift runs against newer Yoga keep working. Recurrence: the converter's own check prevents a repeat.

### M2 — Severity: nit — Status: open

- Location: runfiles/port-generated-tests.cs:14

Opportunity. The baseline date '30 June 2026' is in the Purpose region, while the revision it describes is the PortRevision constant 21 lines below. The task asks for the value to be kept in one place. Trigger (produced): task 195 changes PortRevision at each step, and nothing at the constant points to the date. Impact: the comment then gives the wrong date for the recorded revision. Fix: delete the date from the Purpose region, because the commit already determines it, or make it part of the recorded value next to PortRevision. Recurrence: with one place to edit, the two cannot disagree.

### M3 — Severity: nit — Status: wontfix

- Location: runfiles/port-generated-tests.cs:15

Opportunity. The Purpose region says task 175 (Flexbox 2b0b106) ports four later Yoga commits, but 2b0b106 is not an ancestor of this branch or of master. It exists only on the branch of PR #37, which is still open. Trigger (produced): this task merges before PR #37. Impact: until #37 merges, the record says the library has fixes it does not have. Fix: merge PR #37 first; no code change is needed. Wontfix because the task names task 175's commits as ones to record, work.md says they are on a separate branch, and the statement becomes true when #37 merges. If #37 is abandoned or squashed, correct these lines.

## Reviewer notes

Reviewed the converter, the 25 renamed test files, .editorconfig, the line-cap baseline and the kitchen record against the task, the implementer restatement, recommendation T8, and findings RR-algorithm-05, RR-conformance-02 and RR-conformance-03 from task 174.

Restatement: it matches the task, so there is no misread to record.

Generated files: the diff has only added lines, and all of them are header lines. Each file gained one baseline line, and 47 skip lines were added in total. 46 of them are tests that Yoga itself disables, and one uses FixFlexBasisFitContent, which is task 148. The recorded counts per file add up to 542.

Converter: it translates both config lines. Enum members are checked by name against the library's own enums, including Edge and Gutter, so an unknown member skips the whole test. Full file names work, and two inputs that map to the same output are reported as an error. The using order now matches the committed files. --check compares bytes, writes nothing and returns a nonzero exit code on missing or different output. The converter does not check the checkout's commit (M1), and the baseline date is kept apart from the revision (M2).

Later Yoga commits: all four exist in facebook/yoga, are later than the baseline, and match their descriptions. The Flexbox commit that ports them is still in open PR #37 (M3).

Line limits: all 16 pairs are removed, no other entry changed, and the comments were updated. IntrinsicSizeMeasure.cs is untouched.

Recorded validation: build, tests, a --check run at the baseline, a drift run on current Yoga, and the audit are all recorded and cover the change. I did not re-run any of them.
