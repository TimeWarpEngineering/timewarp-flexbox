# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 91bcfb6fd2cd9fef9bce45d7efff9bed28f7c758..d70b3c545175964279fb1958dfe9ede4ce513d40
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-flexbox/algorithm/JustifyContent.cs:204

Opportunity. Deleting the struct write-backs left a blank line before the closing brace at lines 204 and 214. Trigger (produced): the current file. Impact: formatting only, no behavior change. Fix: delete the two blank lines. Recurrence: a formatting rule for blank lines before a closing brace. Wontfix rationale: the recorded build accepts it with zero warnings, and task 195 edits the algorithm/ files next. The M2 fix pass may remove them, but does not have to.

### M2 — Severity: bug — Status: open

- Axis: general
- Location: .editorconfig:442

Violation. The branch lowers five entries in .tools/timewarp/ganda/audit/line-cap-baseline.json but leaves the matching TWA0038 max_lines values in .editorconfig at the old counts. The comment above those entries says max_lines is the recorded count, so the build fails if a baselined file grows. Both files agreed on master, and earlier shrinks such as 9b2109a and cc28584 lowered both. Trigger (produced): the current branch. Impact: these five files can grow by 19 to 121 lines without failing the build; only the repo audit, which reads the JSON, would catch it. Fix: in .editorconfig set AbsoluteLayout.cs 550 to 531, CalculateLayoutCore.cs 720 to 689, FlexBasisTests.cs 689 to 568, algorithm/JustifyContentTests.cs 560 to 514, and MeasureNodeTests.cs 575 to 533. Recurrence: a proposed ganda repo audit check that each TWA0038 max_lines value equals its line-cap-baseline.json entry, or generating one from the other.

## Reviewer summary

Round 2 needs one small fix pass: five line limits in .editorconfig were not lowered along with the audit baseline (M2).

What changed since round 1:
- The branch merged origin/master and added kanban notes. No product file changed after the merge.
- The task's own source and test diff is identical before and after the merge (same git patch-id), so the round 1 conclusions about layout behavior still hold.
- The conflict in line-cap-baseline.json was resolved correctly. It keeps this task's five lower limits and master's removal of the generated-test entries. Every C# entry equals the file's real line count.

M2: .editorconfig holds a second copy of those limits, which the build enforces, and its comment says each value is the recorded count. The two copies agreed on master. This branch lowered only the JSON, so five files can grow by 19 to 121 lines without failing the build. The repo audit still reads the lower JSON limits, so the practical risk is small. Round 1 missed this. The fix is five numbers.

M1 (two stray blank lines in JustifyContent.cs) is still there and stays wontfix. The fix pass may remove them.

I ran no build, tests or audit, as the review rules require. The recorded results show a clean build, 133 focused tests passing and all 46 audit checks passing after the merge. CI on PR #49 is green for f250caf; the commit after it only adds a kanban line. The branch is 3 commits behind master, and those commits touch only kanban files.

I noted round 2 and M2 in work.md and left it unstaged. review/disposition.md still says accepted-exceptions from round 1, which is out of date until M2 is closed.

## Reviewer detail

fix pass needed for open findings M2
