## Session

- Implementation by Codex on 2026-12-26 in the task 191 claim.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T17:27:25Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session f1bffa72-b631-4410-ac9f-47615c5ad944, max-turns 120, artifacts verdict.json — 2026-12-25T17:30:33Z

## Goal (implementer restatement)

- Publish the package that CI already tested.
- On a release, use `TagAssertion` and `CiRunPromotion` from `TimeWarp.Nuru.DevCli` to publish the package from the merge run.
- Fail when the API key is missing.
- Correct the Design region that says this command mirrors Terminal.
- The release needs a CI run for the merged commit.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.

## Review

- Round 1: Blocked — open M1

## Notes

Task 174 recommendation T19 and both RR-tooling-02 reviews still applied. Task 176 supplies master push runs. The Release build generates the package. The AOT publish disables package generation so it cannot replace that output. The repository token reads Actions artifacts and the optional app token only dispatches the site rebuild.

## Results

Releases now validate the tag and promote the verified package from successful master push CI at the release SHA. CI uploads packages after the AOT smoke test. A missing API key, unavailable artifact or mismatched package set stops publication. The site rebuild remains optional.

### How to validate

- Smoke — Run `GITHUB_EVENT_NAME=release ./bin/dev workflow` without a key and with a dummy key and wrong tag. Expect exit 1 before download in both cases. Both passed.
- Smoke — With a matching tag and stubbed GitHub CLI and NuGet push, return a stale package, then the expected package containing marker bytes. Expect exit 1 with no push for the stale file and exit 0 with only the downloaded marker bytes pushed for the valid file. Both passed. No live publication or dispatch.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed after correcting analyzer diagnostics and a variable reference.
- `./bin/dev build` passed with zero warnings and errors and produced TimeWarp.Flexbox.2.0.0-beta.6.nupkg.
- No test file changed or referenced WorkflowCommand in test/ or tests/. CI runs the full suite.
- `ganda repo audit --fix` passed with 45 checks, zero failures and one advisory. The audit noted concurrent walks on tasks 181 and 192. No baseline changed.
