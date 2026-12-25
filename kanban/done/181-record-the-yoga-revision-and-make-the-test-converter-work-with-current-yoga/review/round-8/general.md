# Review round 8 — general

Written by the host from review/round-8/verdict.json.

- Scope reviewed: ac0b5aedcc9ff26f26d4b074827df16f2b6eccc0..563661446484baebb51a4131271fe259076b54a1
- Round: 8
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: runfiles/port-generated-tests.cs:48

Opportunity. The converter wrote PortRevision into every header without checking which commit the Yoga checkout was at. Fixed: it compares the checkout HEAD with PortRevision before converting, exits 1 before writing on a mismatch, and warns with --check. Unchanged in this round's delta.

### M2 — Severity: nit — Status: fixed

- Location: runfiles/port-generated-tests.cs:15

Opportunity. The baseline date sat in the Purpose region, away from the PortRevision value it describes. Fixed: the date is removed and PortRevision is the only recorded value. Unchanged in this round's delta.

### M3 — Severity: nit — Status: fixed

- Location: runfiles/port-generated-tests.cs:16

Opportunity. The Purpose region said task 175 ports four later Yoga commits before that was true on master. Fixed by events: PR #37 merged as fe05826.

### M4 — Severity: bug — Status: fixed

- Location: runfiles/port-generated-tests.cs:48

Violation. The HEAD check started git with the banned ProcessStartInfo. Fixed in ab3e19c: it uses TimeWarp.Amuru Shell.Builder with CaptureAsync and prints git's stderr on failure. Unchanged in this round's delta.

### M5 — Severity: suggestion — Status: fixed

- Location: AGENTS.md:4

Opportunity. The temporary Yoga revision link in AGENTS.md was not replaced. Fixed: AGENTS.md links to runfiles/port-generated-tests.cs and names PortRevision. This round's merge kept that text.

### M6 — Severity: nit — Status: fixed

- Location: .editorconfig:451

Opportunity. Merge 3284054 restored the outdated TWA0038 limits for CalculateLayoutTests.cs (622) and FlexDistributionTests.cs (554). Fixed in 3ebeb9c: both section and max_lines pairs are deleted, and the files are 447 and 133 lines under the default 500. Compared with the merged master ad098c6, .editorconfig loses 18 overrides and line-cap-baseline.json loses 16 entries, with none added or raised. The note under 'Resume after task 188' in work.md is corrected.

### M7 — Severity: bug — Status: fixed

- Location: runfiles/port-generated-tests.cs:278

Violation. The converter emitted config.SetErrata and config.SetExperimentalFeatureEnabled, which task 184 deleted when it made Config immutable, so suites generated from current Yoga did not compile. Fixed in 3ebeb9c: TranslateBody drops the YGErrataNone line, since Errata.None is the Config default, and a body with the WebFlexBasis line gets 'new() { EnabledExperiments = new ExperimentalFeatureSet().Set(ExperimentalFeature.WebFlexBasis, true) }', the expression RelayoutTests.cs:16 already compiles. Other errata and experiment lines still skip the whole test. Results record that YGFlexTest.cpp from 314274dac769 converted to 40 tests and compiled, and that --check at the baseline shows no drift.

## Reviewer notes

Reviewed the delta ac0b5ae..5636614: merge 3ebeb9c of origin/master at ad098c6, which also carries the M6 and M7 fixes, and the kitchen commits. For M7 I read the new converter paths against source/timewarp-flexbox/config/Config.cs. Errata defaults to None, EnabledExperiments is init-only, and the emitted initializer is the one RelayoutTests.cs already uses. A read-only grep of the local Yoga clone at 314274dac769 found 125 YGErrataNone and 22 WebFlexBasis lines, which the converter handles. The other errata and GridLanes lines have no translation, so those tests are skipped whole and reported. The recorded 21 compiled WebFlexBasis tests plus one skipped StretchFlexBasis case agree with the 22 lines. For M6 I compared both limit files with ad098c6: only removals, and the two algorithm test files are under 500 lines. The rest of the merge is faithful: outside kanban the branch differs from ad098c6 only in this task's own files, and the 25 generated suites match master from the namespace line down, with 542 tests and the baseline in every header. A trial merge with the current origin/master has no conflicts, and master has only kanban changes since ad098c6. The goal restatement matches task.md, including the third resume note, so there is no misread. The Results record covers the change with a build, a converter check, a compile of converted current-Yoga output, focused tests, all generated tests and an audit. I ran none of those gates. No new findings. No committed test compiles converter output containing the two config lines; I note that as a remaining risk and did not raise it as a finding.
