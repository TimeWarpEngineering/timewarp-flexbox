## Goal (implementer restatement)

Delete documentation about a different product.

- Delete the 23 files that remain after task 178.
- Delete the files in `documentation/`.
- Delete the overview in `benchmarks/`.
- Delete the overview in `samples/`.
- Delete the overview in `test/`.
- Delete the overview in `spikes/`.
- Add `documentation/.gitkeep`, because `ganda repo audit` requires the folder.
- The testing conventions move to `AGENTS.md` first.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.

## Session

2026-12-26 · Implementer for task 192.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T17:24:24Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 0c64b854-48e0-4846-bbf7-d637f6f6870f, max-turns 200, artifacts verdict.json — 2026-12-25T17:25:43Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-25T17:27:42Z

## Review

- Round 1: Blocked — open M1
- Fix pass 2 addressed M1 by linking step 2 to the tracked root `AGENTS.md`. Task 193 owns the spikes links.
- Round 2: Done
## Notes

Checked task 174 recommendation T20, RR-consumer-04, its challenge and disposition. Tasks 177 and 178 are done. The root `AGENTS.md` retains the Fixie conventions and test filters. The runfiles overview is already gone. Neither audit baseline lists a deletion target.

## Results

Removed 19 documents and four directory overviews that described a terminal UI framework, unavailable APIs, or outdated tooling. Kept `documentation/.gitkeep` so a fresh checkout includes the required directory. Updated the agent workspace overview to point to the project guidelines in `AGENTS.md`.

### Review disposition

Clean after two rounds with one general reviewer. M1 (nit), a dead standards link in `.agents/overview.md`, is fixed. Nothing is open and nothing was waived. Records are in `review/review-framework.md`, `review/round-1/` and `review/round-2/`.

### How to validate

- Smoke — Run `git ls-files documentation {benchmarks,samples,test,spikes}/overview.md` in Bash.
- Expect — Only `documentation/.gitkeep` appears. Confirmed locally, with 23 deletions.
- Smoke — Follow the project guidelines link in step 2 of `.agents/overview.md`.
- Expect — The link opens the root `AGENTS.md`. Confirmed locally.
- `./bin/dev build` passed with zero warnings and zero errors.
- No focused tests applied because only documentation and task records changed.
- `ganda repo audit --fix` passed 44 checks with zero failures and one warning about the separate live walks for tasks 181 and 191.
