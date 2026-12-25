# Review round 7 — merged

Written by the host from review/round-7/verdict.json.

- Scope reviewed: edafd87bf649dbb899d0f2d5a7a7cd04912787f5..ac0b5aedcc9ff26f26d4b074827df16f2b6eccc0
- Round: 7
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 1 | 0 |
| suggestion | 0 | 2 | 0 |
| nit | 1 | 2 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: runfiles/port-generated-tests.cs:47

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
- Location: runfiles/port-generated-tests.cs:47

Violation. The HEAD check started git with the banned ProcessStartInfo. Fixed in ab3e19c: it uses TimeWarp.Amuru Shell.Builder with CaptureAsync and prints git's stderr on failure. Unchanged in this round's delta.

### M5 — Severity: suggestion — Status: fixed

- Axis: general
- Location: AGENTS.md:4

Opportunity. The temporary Yoga revision link in AGENTS.md was not replaced. Fixed: AGENTS.md links to runfiles/port-generated-tests.cs and names PortRevision. This round's merge kept that text beside task 188's new filter examples.

### M6 — Severity: nit — Status: open

- Axis: general
- Location: .editorconfig:453

Opportunity, reopened because the merge brought it back. Trigger (produced): the conflict resolution in 3284054 restored the TWA0038 limits for CalculateLayoutTests.cs (622, line 453) and FlexDistributionTests.cs (554, line 457). The branch had deleted both (absent at d4f131a and 4225dd2); they came from origin/master edafd87. Impact: the files are 447 and 133 lines and have no entry in line-cap-baseline.json, so they can grow past the default 500 without a build error. The resume note asks for no new or higher limits, and work.md still says FlexDistributionTests.cs has no override. Fix: delete both section and max_lines pairs from .editorconfig again, and correct the 'no increased limits' line under 'Resume after task 188' in work.md, which compared only against master. Recurrence: a proposed ganda repo audit check that every TWA0038 max_lines override has a matching line-cap-baseline.json entry.

### M7 — Severity: bug — Status: open

- Axis: general
- Location: runfiles/port-generated-tests.cs:277

Violation. The converter emits calls to methods that no longer exist. Lines 277 and 282 return 'config.SetErrata(Errata.None);' and 'config.SetExperimentalFeatureEnabled(ExperimentalFeature.WebFlexBasis, true);'. Task 184 (6f29be6) deleted both methods and made Errata and EnabledExperiments init-only in source/timewarp-flexbox/config/Config.cs. That reached this branch in merge 3c8e986, and round 6 missed it. Trigger (produced): convert a current Yoga suite. At 314274dac769, YGFlexTest.cpp has 11 YGErrataNone lines and 22 WebFlexBasis lines, and YGAutoMinSizeTest.cpp has 37 YGErrataNone lines. Impact: the generated .g.cs files do not compile, so the checklist item to translate these lines is not met, and task 195, which depends on this one and regenerates the tests at newer revisions, would hit it. The 542 committed tests are unaffected because the baseline d0396793b301 has neither line, and --check only compares text, so nothing reports it. Fix: set these values at construction. Drop the YGErrataNone line, since Errata.None is the Config default, and when a body has the WebFlexBasis line emit 'FlexConfig config = new() { EnabledExperiments = new ExperimentalFeatureSet().Set(ExperimentalFeature.WebFlexBasis, true) };' as RelayoutTests.cs:16 does. Then convert YGFlexTest.cpp from 314274dac769 to a scratch output, compile it, and record that in Results. Recurrence: a committed test that compiles converter output containing both config lines, so a Config API change fails the build.

## Reviewer summary

Round 7 review of task 181, covering the changes since round 6 (d4f131a to ac0b5ae): one merge of origin/master, which brought in task 188, plus kanban notes. Two findings are open, both caused by merging master, so a fix pass is needed.

Open:
- M7 (bug, new): the converter still writes `config.SetErrata(...)` and `config.SetExperimentalFeatureEnabled(...)`. Task 184 deleted both methods when it made Config immutable, so suites generated from current Yoga will not compile. At Yoga 314274dac769, YGFlexTest.cpp alone has 11 and 22 such lines. The 542 committed tests are not affected, because the recorded baseline has neither line. This arrived with merge 3c8e986, and round 6 missed it.
- M6 (nit, reopened): merge 3284054 put back the two outdated line limits in .editorconfig, 622 for CalculateLayoutTests.cs and 554 for FlexDistributionTests.cs. The files are 447 and 133 lines. The resume note asked for no new or higher limits.

M1 to M5 stay fixed. The rest of the merge is sound:
- The 16 limits for the old generated files stay deleted.
- Outside kanban, the branch differs from the merged master only in this task's own files.
- All 25 generated suites match master after the header, with 542 tests and the baseline in every header.

The goal restatement matches the task, so there is no misread. I ran no build, test suite, audit or converter. M7 comes from reading the converter against Config.cs, plus a read-only look at Yoga's fixtures on GitHub. That scan was stopped partway through 314274dac769 because it was slow, so the counts are a minimum. I updated the review disposition in work.md and left it unstaged.

PR #40 shows as mergeable. Its CI was still pending on 3284054, and the reviewed commit ac0b5ae was not on the PR yet.

## Reviewer detail

fix pass needed for open findings M6, M7
