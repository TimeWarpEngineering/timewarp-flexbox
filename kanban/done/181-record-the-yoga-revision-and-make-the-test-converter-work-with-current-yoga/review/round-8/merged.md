# Review round 8 — merged

Written by the host from review/round-8/verdict.json.

- Scope reviewed: ac0b5aedcc9ff26f26d4b074827df16f2b6eccc0..563661446484baebb51a4131271fe259076b54a1
- Round: 8
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 2 | 0 |
| suggestion | 0 | 2 | 0 |
| nit | 0 | 3 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:48

Opportunity. The converter wrote PortRevision into every header without checking which commit the Yoga checkout was at. Fixed: it compares the checkout HEAD with PortRevision before converting, exits 1 before writing on a mismatch, and warns with --check. Unchanged in this round's delta.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:15

Opportunity. The baseline date sat in the Purpose region, away from the PortRevision value it describes. Fixed: the date is removed and PortRevision is the only recorded value. Unchanged in this round's delta.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:16

Opportunity. The Purpose region said task 175 ports four later Yoga commits before that was true on master. Fixed by events: PR #37 merged as fe05826.

### M4 — Severity: bug — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:48

Violation. The HEAD check started git with the banned ProcessStartInfo. Fixed in ab3e19c: it uses TimeWarp.Amuru Shell.Builder with CaptureAsync and prints git's stderr on failure. Unchanged in this round's delta.

### M5 — Severity: suggestion — Status: fixed

- Axis: general
- Location: AGENTS.md:4

Opportunity. The temporary Yoga revision link in AGENTS.md was not replaced. Fixed: AGENTS.md links to runfiles/port-generated-tests.cs and names PortRevision. This round's merge kept that text.

### M6 — Severity: nit — Status: fixed

- Axis: general
- Location: .editorconfig:451

Opportunity. Merge 3284054 restored the outdated TWA0038 limits for CalculateLayoutTests.cs (622) and FlexDistributionTests.cs (554). Fixed in 3ebeb9c: both section and max_lines pairs are deleted, and the files are 447 and 133 lines under the default 500. Compared with the merged master ad098c6, .editorconfig loses 18 overrides and line-cap-baseline.json loses 16 entries, with none added or raised. The note under 'Resume after task 188' in work.md is corrected.

### M7 — Severity: bug — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:278

Violation. The converter emitted config.SetErrata and config.SetExperimentalFeatureEnabled, which task 184 deleted when it made Config immutable, so suites generated from current Yoga did not compile. Fixed in 3ebeb9c: TranslateBody drops the YGErrataNone line, since Errata.None is the Config default, and a body with the WebFlexBasis line gets 'new() { EnabledExperiments = new ExperimentalFeatureSet().Set(ExperimentalFeature.WebFlexBasis, true) }', the expression RelayoutTests.cs:16 already compiles. Other errata and experiment lines still skip the whole test. Results record that YGFlexTest.cpp from 314274dac769 converted to 40 tests and compiled, and that --check at the baseline shows no drift.

## Reviewer summary

Review round 8 of task 181 is clean: 0 findings are open. It covers the changes since round 7 (ac0b5ae to 5636614), which are one merge of origin/master at ad098c6 with the two fixes, plus kanban notes.

Both findings from round 7 are fixed:
- M7 (bug): the converter no longer writes the two Config setters that task 184 deleted. It drops the YGErrataNone line, because Errata.None is the Config default. It turns on WebFlexBasis when the config is constructed, using the same expression as RelayoutTests.cs, which already compiles.
- M6 (nit): the outdated line limits for CalculateLayoutTests.cs and FlexDistributionTests.cs are gone from .editorconfig. The files are 447 and 133 lines, under the default 500. No limit was added or raised compared with the merged master.

M1 to M5 stay fixed. The merge is sound:
- Outside kanban, the branch differs from the merged master only in this task's own files.
- All 25 generated suites match master from the namespace line down, hold 542 tests and name the baseline d0396793b301.
- The branch also merges without conflicts with the current origin/master, which has only kanban changes since ad098c6.

The goal restatement matches the task, including the latest resume note, so there is no misread.

I did not run a build, tests, an audit or the converter. The recorded results cover the change: a clean build, a converter --check with no drift, compiled converter output for YGFlexTest.cpp from Yoga 314274dac769, focused tests and all 542 generated tests. I updated the review disposition in work.md and left it unstaged.

CI on PR #40 was still running on 3ebeb9c when I checked. The reviewed commit 5636614, which only adds a kanban line, was not on the PR yet.

One remaining risk: no committed test compiles converter output that contains the two config lines, so a later Config change would only show up when the suites are regenerated.
