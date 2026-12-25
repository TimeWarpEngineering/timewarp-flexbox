## Goal (implementer restatement)

Store style values directly and let each type copy and reset itself
Style values go through a pool, handles and a small buffer. Storing them directly is simpler.
- **First:** give `StyleLength` and `StyleSizeLength` one rule for equality and formatting. The setters use that equality to decide whether a value changed.
- **Then:** store the values directly in `Style`, and delete `SmallValueBuffer`, `StyleValueHandle`, `StyleValuePool`, and their tests. Record the choice in the Design region of `Style.cs`.
- **Then:** replace the enum count attribute with constants. Move copy and reset into `Style` and `LayoutResults`. Use one helper for the eleven enum setters.
- **Tests:** set every property to a non-default value, then check that the node became dirty and that clone and reset are correct.

- **Size:** this may be two pull requests, split before the copy and reset step.
- Do not run beside task 182, task 184, task 188, task 190: they edit the same files in `node/`, `config/` or `style/`.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.
- Breaking changes are fine: the package is a beta. Promise no speed gain unless a benchmark shows one.

## Session

2026-12-26 · Task 189 implementation in the claimed worktree.

Checked task 174 recommendation T17 and findings RR-style-03, RR-style-04, RR-style-07, RR-style-08 and RR-node-07 against the current port. Compared Yoga d0396793b301 in yoga/style/Style.h, yoga/node/Node.cpp and yoga/node/LayoutResults.h. The managed arrays preserve the defaults and independent copies. Reset copies private defaults into existing objects so references and owner tracking survive.

The first audit found five line limits lowered upstream by task 185. Rebased onto 887bac2, retained the new empty layout cache sentinel (-1), tightened the Node and Style build limits and reran the gates.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T18:09:54Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 0850fd22-63b6-4d95-b912-2247caf5c32b, max-turns 200, artifacts verdict.json — 2026-12-25T18:11:32Z

## Results

Style now stores typed values directly and uses one change check for all setters. Both length types treat default values as undefined and format numbers consistently across cultures. Style and LayoutResults own their copies and resets, including independent arrays and cached measurements. Four constants replace reflected enum counts.

### How to validate

Smoke each changed Fixie class with the filters below. Expect a clean node to become dirty only on a changed style value. Reset should restore every slot while its clone keeps the original values. The test files have no standalone JARIBU_MULTI guard and the CLI has no files parameter. CI runs the full suite.

- `./bin/dev build` passed with zero warnings and errors after correcting TWA0023 names.
- StyleCopyTests.cs — `./bin/dev test --filter 'StyleCopyTests.*'` passed 3 tests.
- StyleLengthTests.cs — `./bin/dev test --filter 'StyleLengthTests.*'` passed 22 tests and `./bin/dev test --filter 'StyleSizeLengthTests.*'` passed 9 tests.
- OrdinalsTests.cs — `./bin/dev test --filter 'OrdinalsTests.*'` passed 2 tests.
- YGEnumsTests.cs — `./bin/dev test --filter 'YGEnumsTests.*'` passed 9 tests.
- `ganda repo audit --fix` passed 45 checks with no failures and one informational warning for the active task 191 walk.

### Review

- Round 1, effort 3, roster `general`, commit 9b66a00: 0 bugs, 0 suggestions, 0 nits.
- Disposition: `clean`. No fix pass was needed and nothing was marked `wontfix`.
- The restatement matches the task, so there is no misread to record.
- The reviewer read the diff and the recorded results and did not run the gates. The recorded tests are the focused classes above. The full suite runs in CI.
- Paths: `review/review-framework.md` and `review/round-1/`.

## Review

- Round 1: Done
