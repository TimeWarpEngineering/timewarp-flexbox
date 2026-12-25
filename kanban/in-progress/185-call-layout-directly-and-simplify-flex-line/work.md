## Goal (implementer restatement)

Call layout directly and simplify FlexLine.

- Delete the two static callbacks and call `CalculateLayoutInternal`.
- Update the three Design regions that ask for the callbacks.
- Give `FlexLine` one list.
- Delete its unreachable branch and equality members.
- Delete `ToSizingMode` and the 42 internal null checks.
- Create the empty cache entry in one place.
- Finish this before task 195 starts, or between two of its steps.
- Do not run beside task 175, task 180, task 195.
- Audit baselines may only shrink. Lower an entry when this deletes what it counts.
- Breaking changes are fine. Promise no speed gain unless a benchmark shows one.

## Session

2026-12-26 fix pass 3. Lowered the five TWA0038 build limits from M2. Verified all ten C# limits against the audit baseline and actual file lengths. Left M1 as accepted in review.

2026-12-26 resume. Verified that merge 093260c retained the lower line limits for all five affected files. The two subsequent master commits only update kanban records. Rechecked the existing implementation with the build and all seven focused filters below (133 tests passed). No further product edits were needed.

2026-12-26. Tasks 175 and 180 are done. Task 195 is in the backlog. Reviewed task 174 T13 and findings RR-algorithm-06, 07 and 09 against Yoga d0396793b301.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T17:43:57Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session df65e2e1-ba20-4ff5-920c-8dbe3987a689, max-turns 200, artifacts verdict.json, disposition.md — 2026-12-25T17:45:52Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T17:53:29Z
- Implement oracle: implement-fix-3 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-25T18:00:29Z

## Spec corrections

- Original “Delete `ToSizingMode` and the 42 internal null checks.” The claimed revision had 38 calls to `ThrowIfNull` in algorithm/, including the public entry. Removed all 37 internal checks and kept the check in `CalculateLayout.Calculate`.

## Results

Layout now calls `CalculateLayoutInternal` directly for child measurement, free space distribution, stretching and absolute positioning. Each flex line owns one list and updates its running layout in place. The wrapping loop consumes a pending child before advancing the enumerator. Cache initialization and invalidation share the same empty layout entry. Tests use real measurement and cover an oversized child starting a new line.

The build now enforces the same reduced line limits as the audit for all five shortened files.

### Review disposition

- Final outcome: `accepted-exceptions` after 3 rounds, roster `general`, reviewer claude-opus-5-6 (effort 1 in round 3). Final counts: 0 open, 1 fixed (M2, bug), 1 wontfix (M1, nit).
- Round 3 (reviewed 849e9d8c04be39989ad1c0ddaff704f3fb9d5eba): M2 is fixed. All ten `TWA0038.max_lines` values equal both the `line-cap-baseline.json` entry and the real line count. No new findings.
- Round 2 (reviewed d70b3c545175964279fb1958dfe9ede4ce513d40): 1 open, 0 fixed, 1 wontfix.
- M2 (fixed in pass 3) — At review time, `.editorconfig` still had the old `TWA0038.max_lines` for the five files whose entries were lowered in `line-cap-baseline.json`. Set `AbsoluteLayout.cs` 531, `CalculateLayoutCore.cs` 689, `FlexBasisTests.cs` 568, `JustifyContentTests.cs` 514, `MeasureNodeTests.cs` 533. Round 1 missed this.
- Round 1 outcome: `accepted-exceptions` after 1 round, effort 3, roster `general`, reviewer claude-opus-5-6. Reviewed commit 787b65719bd924a07da0bbdf1ffdb669b1b52888.
- Round 1 counts: 0 open, 0 fixed, 1 wontfix (nit).
- M1 (nit, wontfix): two blank lines are left before closing braces at `JustifyContent.cs:204` and `JustifyContent.cs:214`. They change no behavior and the build accepts them. Task 195 edits the `algorithm/` files next and can remove them.
- The restatement matches the task. No misread.
- Files: `review/review-framework.md`, `review/round-3/merged.md` (last round), `review/disposition.md`.

### How to validate

Smoke by running the focused Fixie commands below. Expect a measured auto basis of 50, a growing child filling 120 by 40, and the oversized 120-wide child appearing exactly once on the second line.

For M2, compare each TWA0038 limit with the corresponding C# entry in `line-cap-baseline.json`. Expect all ten counts to match. Fix pass 3 reran the build and the FlexBasisTests, JustifyContentTests and MeasureNodeTests filters below with the same results (84 passed).

The test command has no files parameter. These are Fixie classes without a standalone `#if !JARIBU_MULTI` guard. CI runs the full suite.

- `./bin/dev build` passed with zero warnings and errors after correcting the cache property name for TWA0023.
- FlexBasisTests.cs — `./bin/dev test --filter 'FlexBasisTests.*'` passed 18.
- FlexDistributionTests.cs — `./bin/dev test --filter 'FlexDistributionTests.*'` passed 1.
- FlexLineTests.cs — `./bin/dev test --filter 'FlexLineTests.*'` passed 7.
- JustifyContentTests.cs — `./bin/dev test --filter 'JustifyContentTests.*'` passed 43 including generated cases.
- LayoutHelpersTests.cs — `./bin/dev test --filter 'LayoutHelpersTests.*'` passed 19.
- MeasureNodeTests.cs — `./bin/dev test --filter 'MeasureNodeTests.*'` passed 23.
- CalculateLayoutTests.cs — `./bin/dev test --filter 'CalculateLayoutTests.*'` passed 22.
- `ganda repo audit --fix` passed all 46 checks with zero failures and zero warnings on resume and again in fix pass 3.

## Review

- Round 1: Done
- Round 2: Blocked — open M2
- Round 3: Done
## Parked

2026-12-25 at merge: PR #49 conflicts with master. Conflicting files: .tools/timewarp/ganda/audit/line-cap-baseline.json Merge origin/master into the branch and resolve.

No failing command output.
