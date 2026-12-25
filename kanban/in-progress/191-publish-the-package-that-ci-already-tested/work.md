## Session

- Implementation by Codex on 2026-12-26 in the task 191 claim.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T17:27:25Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session f1bffa72-b631-4410-ac9f-47615c5ad944, max-turns 120, artifacts verdict.json — 2026-12-25T17:30:33Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Blocked — 2026-12-25T17:38:09Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-25T17:43:39Z
- Implementation: merged origin/master at 35ac715 and revalidated the release path (2026-12-26)

## Goal (implementer restatement)

- Publish the package that CI already tested.
- On a release, use `TagAssertion` and `CiRunPromotion` from `TimeWarp.Nuru.DevCli` to publish the package from the merge run.
- Fail when the API key is missing.
- Correct the Design region that says this command mirrors Terminal.
- The release needs a CI run for the merged commit.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.

## Review

- Round 1: Blocked — open M1
- Round 2: Done
## Notes

Task 174 recommendation T19 and both RR-tooling-02 reviews still applied. Task 176 supplies master push runs. The Release build generates the package. Round 1 M1 found that verify-samples repacked the library from a temporary build. Both sample builds and AOT publish now disable package generation. The repository token reads Actions artifacts and the optional app token only dispatches the site rebuild.

## Results

Releases now validate the tag and promote the verified package from successful master push CI at the release SHA. After the AOT smoke test, CI checks the packaged DLL against the test output before uploading packages. A missing API key, unavailable artifact or mismatched package set stops publication. The site rebuild remains optional. The branch includes origin/master at 35ac715, so the line-cap baseline stays the shrink-only set that followed the generated-suite rename.

### How to validate

- Smoke — `GITHUB_EVENT_NAME=release ./bin/dev workflow` with no API key. Expect exit 1 and the message that a release requires `--api-key`, before any download. Passed, exit 1.
- Smoke — `GITHUB_EVENT_NAME=release GITHUB_REF_NAME=v0.0.0-not-a-release ./bin/dev workflow --api-key dummy`. Expect exit 1 from `TagAssertion` before any download. Passed, exit 1: the tag does not match `v2.0.0-beta.6`.
- `./bin/dev build` passed with 0 warnings and 0 errors and produced `TimeWarp.Flexbox.2.0.0-beta.6.nupkg`.
- `./bin/dev verify-samples` passed for layout-demo. The package SHA-256 stayed `9752094d4cf83c9527ccb957299791071d76175cd3f4ee4210b3d2a294fb2217`.
- `./bin/dev test --filter StyleLengthTests.PointsCreatesPointValue` passed one test. The package SHA-256 stayed `9752094d4cf83c9527ccb957299791071d76175cd3f4ee4210b3d2a294fb2217`. `test` has no `files` parameter. No test file names `WorkflowCommand` or `VerifySamplesCommand`, and the test project has no `#if !JARIBU_MULTI` guard, so it is not a standalone runfile. CI runs the full suite. The generated suites merged from master are `*.g.cs` and are not standalone runfiles; CI runs them.
- Smoke — Compare `lib/net11.0/TimeWarp.Flexbox.dll` in the package with `source/timewarp-flexbox/bin/Release/net11.0/TimeWarp.Flexbox.dll` and the test-output copy after build, verify-samples, and the focused test. Expect one SHA-256 and an unchanged package file. All three DLLs hashed to `ebfefaadcad6e89d72412287f6b0be1f291ef08552dc1a8b22d706d7965f3f94`, and the package file stayed `9752094d4cf83c9527ccb957299791071d76175cd3f4ee4210b3d2a294fb2217`.
- `ganda repo audit --fix` passed 46 checks with 0 failures and 0 warnings. `--fix` changed no file. `.editorconfig` and `line-cap-baseline.json` match origin/master. A run on the merge commit, before this results text, passed 45 checks and warned that task 189 has no usable worktree. The rerun on this tree was clean.

### Earlier validation

- Smoke — Run `GITHUB_EVENT_NAME=release ./bin/dev workflow` without a key and with a dummy key and wrong tag. Expect exit 1 before download in both cases. Both passed.
- Smoke — With a matching tag and stubbed GitHub CLI and NuGet push, return a stale package, then the expected package containing marker bytes. Expect exit 1 with no push for the stale file and exit 0 with only the downloaded marker bytes pushed for the valid file. Both passed. No live publication or dispatch.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed after correcting analyzer diagnostics and a variable reference.
- `./bin/dev build` passed with zero warnings and errors and produced TimeWarp.Flexbox.2.0.0-beta.6.nupkg.
- No test file changed or referenced WorkflowCommand in test/ or tests/. CI runs the full suite.
- `ganda repo audit --fix` passed with 45 checks, zero failures and one advisory. The audit noted concurrent walks on tasks 181 and 192. No baseline changed.

### Round 1 M1 validation

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed.
- `./bin/dev build` passed with zero warnings and errors.
- `./bin/dev verify-samples` passed for layout-demo. The package SHA-256 stayed unchanged.
- `./bin/dev test --filter 'StyleLengthTests.PointsCreatesPointValue'` passed one Release test. The package SHA-256 stayed unchanged. No test file references VerifySamplesCommand or WorkflowCommand. CI runs the full suite.
- Smoke — Compare the package entry `lib/net11.0/TimeWarp.Flexbox.dll` with `source/timewarp-flexbox/bin/Release/net11.0/TimeWarp.Flexbox.dll` and the DLL in the test output after those steps. Expect identical SHA-256 values. All three were `8a62e16b3859c3d67bd765f786a35e42b91761e94fe3d7022fafe4c28edf005f`. The workflow shell check passed and rejected a mismatched test DLL in a temporary fixture.
- `ganda repo audit --fix` blocked on source-file-line-cap. The workflow passed after converting the hash check to PowerShell and repeating both fixtures. Master removed the LayoutHelpersTests.cs baseline with task 180 in PR #43. Trying the smaller baseline alone left the branch's 509-line file above the 500-line cap. Restored the original baseline pending a branch update with task 180's split and associated Yoga fix.

### Resumed M1 validation after the master update

No product change: commit 0dc6126 already fixes M1 and 18c1a11 brings in the task 180 split.

- `./bin/dev build` passed with zero warnings and errors.
- `./bin/dev verify-samples` passed for layout-demo.
- `./bin/dev test --filter 'StyleLengthTests.PointsCreatesPointValue'` passed one test. M1 names no test file.
- Smoke — Compare SHA-256 values after sample verification and the focused test. Expect the package to stay unchanged and the packaged DLL to match the Release and test copies. Both package checks passed and all three DLLs hashed to `f62420d1f4f5676204d094999d5d4949b0c3a9ae06623b84e32287b381cdbf69`.

- `ganda repo audit --fix` passed 45 checks with zero failures and one warning about the active task 181 walk. The line cap blocker is resolved.

### Review disposition

- Two rounds, effort 3, roster `general`. Reviewed through bc7625f.
- Final counts: 1 bug fixed (M1), 0 open, 0 wontfix. Disposition: clean.
- Round 2 ran only the new workflow hash check in PowerShell. It passed on the local package and exited 1 on a mismatched test DLL.
- Not yet observed: the hash check after a full test run with coverage. The pull request's CI runs that sequence first.
- Records: `review/review-framework.md`, `review/round-1/` and `review/round-2/`.

## Blocked

2026-12-25: Update the task branch with master’s task 180 changes from PR #43, including the LayoutHelpersTests.cs split, then rerun ganda repo audit --fix.

Resolved 2026-12-26: commit 18c1a11 brought in that split. This walk merged origin/master at 35ac715 after the generated suites became `*.g.cs` and the line-cap baseline shrank. The audit above passed.
