# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 91bcfb6fd2cd9fef9bce45d7efff9bed28f7c758..d70b3c545175964279fb1958dfe9ede4ce513d40
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-flexbox/algorithm/JustifyContent.cs:204

Opportunity. Deleting the struct write-backs left a blank line before the closing brace at lines 204 and 214. Trigger (produced): the current file. Impact: formatting only, no behavior change. Fix: delete the two blank lines. Recurrence: a formatting rule for blank lines before a closing brace. Wontfix rationale: the recorded build accepts it with zero warnings, and task 195 edits the algorithm/ files next. The M2 fix pass may remove them, but does not have to.

### M2 — Severity: bug — Status: open

- Location: .editorconfig:442

Violation. The branch lowers five entries in .tools/timewarp/ganda/audit/line-cap-baseline.json but leaves the matching TWA0038 max_lines values in .editorconfig at the old counts. The comment above those entries says max_lines is the recorded count, so the build fails if a baselined file grows. Both files agreed on master, and earlier shrinks such as 9b2109a and cc28584 lowered both. Trigger (produced): the current branch. Impact: these five files can grow by 19 to 121 lines without failing the build; only the repo audit, which reads the JSON, would catch it. Fix: in .editorconfig set AbsoluteLayout.cs 550 to 531, CalculateLayoutCore.cs 720 to 689, FlexBasisTests.cs 689 to 568, algorithm/JustifyContentTests.cs 560 to 514, and MeasureNodeTests.cs 575 to 533. Recurrence: a proposed ganda repo audit check that each TWA0038 max_lines value equals its line-cap-baseline.json entry, or generating one from the other.

## Reviewer notes

Scope: the delta since round 1 (787b657 to d70b3c5), which is the origin/master merge 093260c plus kanban notes.

Merge: the source and test diff against the old merge base and against the merged master commit 91bcfb6 has the same git patch-id, so the merge did not alter this task's product change. Outside kanban, the other changes since round 1 come from master: the test converter, the generated file renames, AGENTS.md and .editorconfig. No conflict markers remain, and nothing in source, test or runfiles still names ToSizingMode or the removed callbacks.

Baseline conflict: line-cap-baseline.json keeps the five lower limits and drops the generated-test entries as master did. I compared every C# entry with the file's line count and all match.

Line limits in .editorconfig: the five matching TWA0038 values were never lowered, so the two copies of the limit now disagree. That is M2. It was already present at the round 1 commit and was missed there.

M1: the two blank lines are still in the file and stay wontfix.

Record: work.md covers a build, the seven focused filters and the audit after the merge. Its statement that the merge kept the lower limits is true for the JSON only. The restatement still matches the task, so there is no misread. Conclusion: the code is sound, and one configuration fix is needed.
