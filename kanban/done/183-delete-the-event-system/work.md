## Goal (implementer restatement)

Delete the event system. Only tests subscribe to the event system, and every publish takes a process-wide lock.

- Delete `event/Event.cs`.
- Delete its tests.
- Delete every publish call.
- Delete the two parameters passed through layout only for events.
- If diagnostics are wanted later, use a .NET `EventSource` or `ActivitySource`.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.
- Breaking changes are fine. The package is a beta.
- Promise no speed gain unless a benchmark shows one.

## Session

2026-12-25. Checked task 174 recommendation T11 and RR-node-05 against the current publish sites and subscribers. Compared layout and measurement with Yoga d0396793b301 in yoga/algorithm/CalculateLayout.cpp.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T16:39:53Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session d7701945-1c4c-445c-afa7-6b3803400c55, max-turns 200, artifacts verdict.json, disposition.md — 2026-12-25T16:41:36Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-25T16:44:38Z
- Conflict: ci found origin/master (398ca9c24) conflicting in .tools/timewarp/ganda/audit/line-cap-baseline.json; implement merges that commit and resolves (try 1 of 2) — 2026-12-25T16:42:33Z

## Results

Removed the event system and its process-wide subscriber lock from node construction and layout. Removed the event-only layout data and pass reason parameters, including their counters and tests. The remaining tests count calls directly to check that measurement still happens once. Lowered five line limits to match the shortened files.

### How to validate

- Smoke — Run the build and the three focused Fixie filters below. CI runs the full suite. These files have no `#if !JARIBU_MULTI` guard and cannot run as standalone runfiles.
- Expect — All 54 focused tests pass, including automatic flex basis and custom measurement. Searching production and test C# for `YogaEvent`, `LayoutData` and `LayoutPassReason` returns no matches.

### Gates

- `./bin/dev build` passed with zero warnings and errors.
- `FlexBasisTests.cs` — `./bin/dev test --filter 'FlexBasisTests.*'` passed 23 tests.
- `FlexDistributionTests.cs` — `./bin/dev test --filter 'FlexDistributionTests.*'` passed 5 tests.
- `MeasureNodeTests.cs` — `./bin/dev test --filter 'MeasureNodeTests.*'` passed 26 tests.
- `EventTests.cs` was deleted with the event system.
- `ganda repo audit --fix` passed 45 checks with zero failures and one notice about the separate live walk for task 180.

### CI conflict fix

Merged origin/master at 3394a21 into the task branch. Task 182 reduced Node.cs to 878 lines and removing events cut four more. The merged limit is 874. The audit checks the baseline directly.

- Smoke — Run the following gates in order. These Fixie files have no standalone runfile guard.
- Expect — Node ownership and measurement tests pass and the line cap matches the merged file.
- `./bin/dev build` passed with zero warnings and errors.
- `NodeTests.cs` — `./bin/dev test --filter 'NodeTests.*'` passed 73 matching tests including MeasureNodeTests.
- `NodeChildTests.cs` — `./bin/dev test --filter 'NodeChildTests.*'` passed 6 tests.
- `MeasureTests.cs` — `./bin/dev test --filter 'MeasureTests.*'` passed 29 tests.
- `ganda repo audit --fix` passed 45 checks with zero failures and one notice about the separate live walk for task 180.

### Review disposition

- Round 1, effort 3, roster `general`, reviewed commit `59e06988a8873d0c7986b747fe04e91be6811216`.
- Final counts: 0 open, 0 fixed, 2 wontfix (both nits). No bugs or suggestions.
- Disposition: `accepted-exceptions`.
  - M1: no Design region says Yoga's events are left out on purpose. Accepted because the events were internal and tasks 174 and 183 record the decision.
  - M2: `.editorconfig` still allows 554 lines for `FlexDistributionTests.cs`, which has 133. Accepted because the entry was already out of date before this task.
- The restated goal matches the task. No misread.
- Round 2, roster `general`, reviewed the merge of origin/master at commit `2e2cf78ee6d42daa56f12631e7656ea8cfa7ab39`.
- Final counts after round 2: 0 open, 0 fixed, 3 wontfix (all nits). No bugs or suggestions.
- Disposition: `accepted-exceptions`. M1 and M2 are unchanged.
  - M3: `.editorconfig` still allows 950 lines for `Node.cs`, which has 874 after the merge. Accepted because the gap came from task 182 on master and the audit baseline holds the exact count.
- Files: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`, `review/disposition.md`.

## Review

- Round 1: Done
- Round 2: Done
