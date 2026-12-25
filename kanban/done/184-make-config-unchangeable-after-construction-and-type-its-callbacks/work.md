# Task 184 work

## Session

2026-12-25. Implemented in the claimed task 184 worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T16:54:15Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 3091e5f2-b2bd-495e-88d3-c49b3112a960, max-turns 120, artifacts verdict.json — 2026-12-25T16:55:57Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-25T16:57:25Z

## Goal (implementer restatement)

- Make Config unchangeable after construction and type its callbacks.
- Use `init` properties, then delete `Version` and the invalidation check where nothing needs them.
- `SetConfig` must still drop a cached layout when the new config changes the result.
- Use `Node` and `Config` in the clone and log callbacks instead of `object`.
- `ScaleChangeTests.cs` and `ConfigTests.cs` change a config after use. They must build a new config and call `SetConfig`.
- Do not run beside task 182, task 188, task 189, task 190.
- Audit baselines may only shrink. Lower an entry when this deletes what it counts.
- Breaking changes are fine. Promise no speed gain unless a benchmark shows one.

## Review

- Round 1: Blocked — open M1
- Round 2: Done
## Notes

Checked task 174 recommendation T12 and findings RR-node-04, RR-node-08 and RR-node-09 against the port and Yoga d0396793b301 (config/Config.cpp and node/Node.cpp). SetConfig keeps Yoga's comparison and web-defaults guard. Node still supplies the fallback clone. Callers replacing a shared config must update each affected node.

## Results

Config settings and callbacks are now init-only. SetConfig compares layout settings to invalidate cached results and preserves the cache for compatible replacements. This removes version tracking from the layout loop and prevents changes to the shared default config. Clone callbacks use typed nodes, and log handlers receive the config and optional node separately. This breaks callers using the old mutators or callback signatures.

### How to validate

Smoke by running the focused classes below. Expect a scale change to move the second child from 25 to 25.333334, an errata change to recompute height, and a compatible replacement to keep the measure count at one.

- `./bin/dev build` passed with zero warnings and errors after correcting naming and spacing diagnostics. Verified again with lower line limits.

The test command has no files parameter. All ten files are Fixie classes without a standalone JARIBU_MULTI guard. Ran sequentially by class filter. CI runs the full suite.

- test/timewarp-flexbox-tests/algorithm/RelayoutTests.cs — `./bin/dev test --filter 'RelayoutTests.*'` passed (4).
- test/timewarp-flexbox-tests/algorithm/RoundingFunctionTests.cs — `./bin/dev test --filter 'RoundingFunctionTests.*'` passed (4).
- test/timewarp-flexbox-tests/algorithm/RoundingMeasureFuncTests.cs — `./bin/dev test --filter 'RoundingMeasureFuncTests.*'` passed (3).
- test/timewarp-flexbox-tests/algorithm/ScaleChangeTests.cs — `./bin/dev test --filter 'ScaleChangeTests.*'` passed (3).
- test/timewarp-flexbox-tests/config/ConfigTests.cs — `./bin/dev test --filter 'ConfigTests.*'` passed (34).
- test/timewarp-flexbox-tests/node/DefaultValuesTests.cs — `./bin/dev test --filter 'DefaultValuesTests.*'` passed (4).
- test/timewarp-flexbox-tests/node/DirtyMarkingTests.cs — `./bin/dev test --filter 'DirtyMarkingTests.*'` passed (9).
- test/timewarp-flexbox-tests/node/LayoutResultsTests.cs — `./bin/dev test --filter 'LayoutResultsTests.*'` passed (37).
- test/timewarp-flexbox-tests/node/NodeTests.cs — `./bin/dev test --filter 'NodeTests.*'` passed (73 including CloneNodeTests and MeasureNodeTests).
- test/timewarp-flexbox-tests/node/PersistentNodeCloningTests.cs — `./bin/dev test --filter 'PersistentNodeCloningTests.*'` passed (2).

- `ganda repo audit --fix` passed all 46 checks with zero warnings. The first run flagged four limits lowered upstream by task 183. Rebased onto origin/master, reconciled the Node.cs limit at 866 lines and repeated the build, focused tests (173 passed) and audit.

### Review

- Round 1 (2026-12-25), effort 2, roster `general`, reviewer Claude Opus 5.6, commit 2b23a69: 1 open nit (M1), 0 bugs, 0 suggestions. The goal restatement matches the task.
- M1: the Design region in `ScaleChangeTests.cs` still describes the deleted config version.
- Fix pass 2 addressed M1. The Design comment now explains how to replace an immutable config on each affected node and when the cache is preserved.
- `./bin/dev build` passed with zero warnings and errors.
- test/timewarp-flexbox-tests/algorithm/ScaleChangeTests.cs — `./bin/dev test --filter 'ScaleChangeTests.*'` passed all three cases.
- `ganda repo audit --fix` passed all 46 checks with zero warnings.
- Round 2 (2026-12-25), effort 1, roster `general`, reviewer Claude Opus 5.6, commit f009941: M1 fixed, no new findings.
- Disposition: `clean` after 2 rounds. Final counts: 0 open, 1 fixed (nit), 0 wontfix. Files: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`.
