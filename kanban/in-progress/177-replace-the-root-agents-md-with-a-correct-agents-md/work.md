## Session

- Implementation by Codex on 2026-12-25 in the task 177 claim.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T15:54:40Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session d87d0078-c028-48b9-be81-0c84f47ec48c, max-turns 80, artifacts verdict.json — 2026-12-25T15:56:13Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-25T15:57:59Z

## Goal (implementer restatement)

- Replace the root agents.md with a correct AGENTS.md.
- Rename the file, correct it in the same change, and add a CLAUDE.md that points to it.
- Keep it short. Follow Yoga's logic and names.
- Include the dev commands.
- Include the Fixie conventions and test filtering from documentation/developer/standards/testing.md.
- Yoga revision. Task 181 adds the pointer to it. Link to the recorded value and do not copy it.
- Audit baselines may only shrink. Lower an entry in .tools/timewarp/ganda/audit/ when this deletes what it counts.
- Read task 174 recommendation T3, disposition RR-consumer-02 and linked findings, and check each place against the current tree.

## Review

- Round 1: Blocked — open M1
- Round 2: Done
## Notes

Round 1 M1 identified the frozen checklist link as temporary. Task 181 will record the revision beside the converter. Verified the linked checklist and its Record item with git show. The fix pass repeated the build and audit. No test files changed or were named in M1, so the Fixie results below are from the initial implementation.

Checked T3 and RR-consumer-02 against the root file, dev capabilities, test project and testing standard. Searched Flow and Flexbox for existing guidance. This change moves the existing porting and Fixie guidance into the discoverable root file. Neither audit baseline counts the old file. Task 181 is still in to-do, so the link targets its checklist at a fixed commit to survive board moves. Verified that path with git cat-file.

## Results

Replaced lowercase agents.md with AGENTS.md and imported it from CLAUDE.md. The guide identifies task 181’s checklist as a temporary reference for the Yoga revision, explains how to preserve Yoga behavior and names, and gives working dev commands and Fixie examples for YGValueTests.

### Review disposition

- Two rounds at effort 1 with the general reviewer.
- Disposition: clean. One suggestion (M1, frozen Yoga revision link) was raised in round 1 and is fixed in 272aff8. Final open count is 0, with no wontfix.
- Files: `review/review-framework.md`, `review/round-1/merged.md` and `review/round-2/merged.md`.

### How to validate

- Smoke — Check that CLAUDE.md imports AGENTS.md and follow the revision link. Run the three filters from test/timewarp-flexbox-tests after restoring tools.
- Expect — The link opens task 181's checklist. The guide tells task 181 to replace that link with a relative link to the revision beside the converter. The filters select one method, the whole class and one wildcard match respectively.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet tool restore` restored Fixie.Console.
- `dotnet fixie --tests 'YGValueTests.SupportsEqualitySamePercentValuesAreEqual'` passed one test.
- `dotnet fixie --tests 'YGValueTests.*'` passed 37 tests.
- `dotnet fixie --tests '*SamePercent*'` passed one test.
- `ganda repo audit --fix` passed all 45 checks with zero warnings.
