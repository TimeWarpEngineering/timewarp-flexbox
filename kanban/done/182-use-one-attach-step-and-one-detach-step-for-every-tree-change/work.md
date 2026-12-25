## Session

Task 182 implementation, 2026-12-25, Codex.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T16:37:34Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 60dc590a-a759-40a2-9831-bc6b1afe17c4, max-turns 120, artifacts verdict.json — 2026-12-25T16:39:04Z

## Goal (implementer restatement)

Use one attach step and one detach step for every tree change so a later layout cannot be stale.

- Add one private attach method and one private detach method, and use them in every method that changes children.
- Delete both `ReplaceChild` overloads.
- Make `RemoveChild(int)` call `RemoveChild(Node)`.
- `ClearChildren` checks the owner of each child.
- Compute `HasContentsChildren` instead of storing a count.
- Mark the node dirty when `IsReferenceBaseline` changes.
- Keep an internal raw `SetChildren` for the two persistence tests that need it.
- Lay out again after each kind of change.
- Set `Display.Contents` before and after insertion.
- In `MeasureTests.cs:551,559`, expect `YogaAssertException`.
- Do not run beside task 184, task 188, task 189, task 190.
- Audit baselines may only shrink. Lower an entry when this deletes what it counts.
- Breaking changes are fine. Promise no speed gain unless a benchmark shows one.

## Review

- Round 1: Done

## Notes

Checked task 174 T10 and RR-node-01 through RR-node-03 and RR-conformance-04 against the current port and Yoga d0396793b301 (YGNode.cpp and node/Node.cpp). The clone paths attach copies without dirtying a layout in progress. Shared children retain their original owner and layout. The raw persistence setter deliberately bypasses ownership changes.

## Results

Tree edits now invalidate layout consistently. Removing by index follows the same path as removing by reference, and clearing a clone detaches only its own children. Layout reads current display values and propagates reference baseline changes. Both public ReplaceChild overloads were removed and SetChildren is internal. Callers can remove and insert a child to replace it.

### How to validate

- Smoke — Run `./bin/dev build` (passed with zero warnings and errors after moving a comment into Design), then run the filters below from `test/timewarp-flexbox-tests/bin/Release/net11.0`. These are Fixie classes without standalone Jaribu guards. CI runs the full suite.
- Expect — Heights follow insert, both removals, clear and grandchild resizing through contents wrappers. Clearing a mixed clone leaves the original intact. Switching reference baseline moves the sibling down 20 points and back. Invalid measure operations throw YogaAssertException.
- NodeChildTests.cs — `FIXIE_TESTS_PATTERN='NodeChildTests.*' dotnet timewarp-flexbox-tests.dll` passed 6.
- NodeTests.cs — `FIXIE_TESTS_PATTERN='NodeTests.*' dotnet timewarp-flexbox-tests.dll` passed 75 including CloneNodeTests and MeasureNodeTests.
- MeasureTests.cs — `FIXIE_TESTS_PATTERN='MeasureTests.*' dotnet timewarp-flexbox-tests.dll` passed 29.
- PersistenceTests.cs — `FIXIE_TESTS_PATTERN='PersistenceTests.*' dotnet timewarp-flexbox-tests.dll` passed 4.
- PersistentNodeCloningTests.cs — `FIXIE_TESTS_PATTERN='PersistentNodeCloningTests.*' dotnet timewarp-flexbox-tests.dll` passed 2.
- `ganda repo audit --fix` passed 45 checks with zero failures and one notice about the concurrent task 181 claim.

### Review disposition

- Round 1, effort 2, roster `general`, reviewed at a6eeb263d5778c67005d8f85cee555e5f11bb24a.
- Findings: 0 bug, 0 suggestion, 0 nit. Open 0, fixed 0, wontfix 0.
- Disposition: `clean`. The restated goal matches the task, so no misread is recorded.
- The review read the diff and the recorded results. It ran no build, test or audit.
- Records: `review/review-framework.md` and `review/round-1/`.
