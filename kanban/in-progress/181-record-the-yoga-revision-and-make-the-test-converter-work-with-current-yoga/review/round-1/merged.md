# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 0f8f43997b2617c10cbbd306f823e4279bef3eb0..78a88bab5001476e7790cc3efb7be7f8d272511e
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 1 | 0 | 1 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: runfiles/port-generated-tests.cs:92

Opportunity. The converter writes the constant PortRevision into every header but never checks which commit the given Yoga checkout is at. Trigger (produced): someone regenerates from a checkout at another commit. The implementer already ran the converter in --check mode against 314274dac769, and each step of backlog task 195 moves the revision and regenerates. If the checkout and the constant are not moved together, the files are written with 'Yoga port baseline: d0396793b301' although they came from another commit. --check does not catch this, because it writes the same constant into the text it compares; with the same wrong checkout it passes. Impact: the header can name the wrong revision, which is the fact this task exists to record. Fix: read the checkout's HEAD (git -C <yoga-repo> rev-parse HEAD) and compare it with PortRevision. In write mode, stop with an error that names both commits and says to check out the baseline or update PortRevision. In --check mode, print the mismatch and still compare, so that drift runs against newer Yoga keep working. Recurrence: the converter's own check prevents a repeat.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: runfiles/port-generated-tests.cs:14

Opportunity. The baseline date '30 June 2026' is in the Purpose region, while the revision it describes is the PortRevision constant 21 lines below. The task asks for the value to be kept in one place. Trigger (produced): task 195 changes PortRevision at each step, and nothing at the constant points to the date. Impact: the comment then gives the wrong date for the recorded revision. Fix: delete the date from the Purpose region, because the commit already determines it, or make it part of the recorded value next to PortRevision. Recurrence: with one place to edit, the two cannot disagree.

### M3 — Severity: nit — Status: wontfix

- Axis: general
- Location: runfiles/port-generated-tests.cs:15

Opportunity. The Purpose region says task 175 (Flexbox 2b0b106) ports four later Yoga commits, but 2b0b106 is not an ancestor of this branch or of master. It exists only on the branch of PR #37, which is still open. Trigger (produced): this task merges before PR #37. Impact: until #37 merges, the record says the library has fixes it does not have. Fix: merge PR #37 first; no code change is needed. Wontfix because the task names task 175's commits as ones to record, work.md says they are on a separate branch, and the statement becomes true when #37 merges. If #37 is abandoned or squashed, correct these lines.

## Reviewer summary

Round 1 review of task 181. The change does what the checklist asks, and I found no bugs. Two findings are open and need a small fix pass.

What I confirmed by reading the diff:
- Each of the 25 generated files changed only by its new name, a baseline line and its skip lines. No test body changed.
- The recorded per-file counts add up to 542 tests, and the headers list 47 skipped tests.
- All 16 pairs of line limits are gone.
- The four later Yoga commits exist upstream and match their descriptions.

I did not run the build, the tests, the audit or the converter. The recorded results cover them.

Open:
- M1 (suggestion): the converter writes the recorded Yoga revision into every header without checking which commit the checkout is at. Regenerating from another commit gives headers that name the wrong revision, and `--check` does not notice.
- M2 (nit): the baseline date is in a comment, away from the revision value, so it can go stale when the value changes.

Recorded, not blocking:
- M3 (nit, wontfix): the converter says task 175's fixes are ported, but PR #37 is still open. Merge #37 before this one.

Follow-up outside this diff: the AGENTS.md in task 177's open PR #36 says task 181 must replace its temporary link with a link to the recorded revision. That file is not on this branch, so whichever of the two merges second has to make that edit.

## Reviewer detail

fix pass needed for open findings M1, M2
