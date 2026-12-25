## Goal (implementer restatement)

- Record and test the rule for parallel layout.
- Change: state in the Design region of `CalculateLayout.cs` that separate trees may be laid out in parallel and one tree may not. By then the generation counter should be the only shared state.
- Tests: lay out many separate trees in parallel and compare them with a serial run.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.

## Session

- 2026-12-26, Codex implementer, uncapped. Read T14 and RR-x-03 including the challenge. Tasks 183, 184 and 185 are done.
- Checked Yoga d0396793b301 in yoga/algorithm/CalculateLayout.cpp. Yoga uses an atomic generation counter. The port uses Interlocked.Increment and passes its return value through the layout.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T18:09:45Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 9eb797ea-b8a0-45cc-8795-799891fdbb9f, max-turns 80, artifacts verdict.json — 2026-12-25T18:10:52Z

## Results

Documented that separate trees can run in parallel and overlapping trees require exclusive access during layout. Added a regression test comparing 256 parallel layouts with fresh serial equivalents across varying sizes and both writing directions. It checks each node's position and dimensions and verifies that the parallel passes receive distinct generations.

### How to validate

- Smoke — Run `./bin/dev test --filter 'CalculateLayoutTests.*'`.
- Expect — All 23 tests pass, including ParallelLayoutsOfSeparateTreesShouldMatchSerialLayouts.

### Gates

- `./bin/dev build` passed with zero warnings and errors after correcting IDE0305 with a collection expression.
- `test/timewarp-flexbox-tests/algorithm/CalculateLayoutTests.cs` passed all 23 cases with the Smoke command. This Fixie file has no standalone JARIBU_MULTI guard. The CLI supports filters without a files parameter. CI runs the full suite.
- `ganda repo audit --fix` passed 45 checks with zero failures and one warning about the separate live walk for task 191.

### Review

- Round 1, effort 1, roster `general`, reviewed at 7711dae. No findings (0 bug, 0 suggestion, 0 nit).
- Disposition: clean. No wontfix and no escalation.
- Files: `review/review-framework.md`, and the host-rendered `review/round-1/merged.md`.

## Review

- Round 1: Done
