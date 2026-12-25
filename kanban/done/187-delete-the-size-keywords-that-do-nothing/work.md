## Goal (implementer restatement)

Delete the size keywords that do nothing.

- Delete `MaxContent`, `FitContent`, and `Stretch` from `StyleSizeLength`, with their `Unit` members and storage code. This also removes the cause of RR-style-01.
- Converter: write `Auto` for them. Five tests in `IntrinsicSizeTests` use the keywords, and no expected value should change.
- Record the exception to following Yoga in the Design region of `StyleSizeLength.cs` and in `AGENTS.md`.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.
- Breaking changes are fine: the package is a beta. Promise no speed gain unless a benchmark shows one.

## Session

- 2026-12-26, Codex, task 187 implementer, uncapped.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T17:54:16Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session de98e89e-abff-4313-ac23-2cd25c0eb794, max-turns 120, artifacts verdict.json — 2026-12-25T17:55:55Z

## Review

- Round 1: Done

## Notes

Checked Yoga d0396793b301 in yoga/style/StyleSizeLength.h and yoga/node/Node.cpp. A positive Flex shorthand can supply an Auto flex basis. Neither affected basis test sets Flex. No audit baseline counts the deleted members.

## Results

Removed the unsupported MaxContent, FitContent and Stretch size values and their pooled storage, eliminating the incorrect keyword read after a fractional size. The converter now writes Auto for these sizes. Regenerating IntrinsicSize changed only five inputs and preserved every expected layout. This breaks callers using the removed beta API.

### How to validate

Smoke — Run `dotnet run --file runfiles/port-generated-tests.cs -- --check <yoga-repo> IntrinsicSize` at d0396793b301 and run the focused tests below.

Expect — The generated file matches, all 17 converted cases pass, and storing Auto after 12.5 points reads back as Auto.

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file runfiles/port-generated-tests.cs -- /tmp/rr174-conf/y-port IntrinsicSize` converted 17 cases and retained 28 upstream skips.

These Fixie files lack the standalone JARIBU_MULTI guard. The CLI has no test files parameter. Focused filters ran sequentially and CI runs the full suite.

- generated/IntrinsicSizeTests.g.cs — `./bin/dev test --filter 'IntrinsicSizeTests.*'` passed 17.
- enums/YGEnumsTests.cs — `./bin/dev test --filter 'YGEnumsTests.*'` passed 29.
- style/StyleLengthTests.cs — `./bin/dev test --filter 'StyleLengthTests.*'` passed 20 and `./bin/dev test --filter 'StyleSizeLengthTests.*'` passed 9.
- style/StyleValuePoolTests.cs — `./bin/dev test --filter 'StyleValuePoolTests.*'` passed 22.
- `ganda repo audit --fix` passed 45 checks with zero failures and one kanban-landed notice for live tasks 185 and 193.

### Review disposition

- Round 1, effort 2, roster `general`, reviewed at `feea92fb4e3c11b1f91d4fb4203853ec57f3b70b`.
- Findings: 0 bugs, 0 suggestions, 0 nits. Disposition: clean.
- The restatement matches the task. The reviewer read the diff and the recorded results and did not rerun the gates.
- Files: `review/review-framework.md` and `review/round-1/`.
