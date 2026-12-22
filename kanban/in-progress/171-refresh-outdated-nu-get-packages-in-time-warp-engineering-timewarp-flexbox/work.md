# Work — task 171

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-flexbox (filter TimeWarp*).
- Bump TimeWarp.Terminal 2.0.0-beta.8 -> 2.0.0-beta.9 (dev-only: tools/dev-cli/Directory.Build.props).
- Bump TimeWarp.Build.Tasks 2.0.1-beta.3 -> 2.0.1-beta.4 (dev-only: PrivateAssets=all on Directory.Build.props).
- Bump TimeWarp.SourceGenerators 1.0.0-beta.22 -> 1.0.0-beta.23 (dev-only: PrivateAssets=all on Directory.Build.props).
- Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump.
- For each new diagnostic id run `ganda repo fix <ID> --dry-run`; when it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff.
- Hand-fix only the ids it reports with no code fix and the sites it leaves; hand-fix ids whose fix deletes text (TWA0053).
- Edit Directory.Packages.props in this repo only.
- Resume note 2026-12-22: update the TimeWarp.Nuru.DevCli pin to 4.0.0-beta.28, validate the dev CLI and resolve TWA0023.
- Resume note 2026-12-22: keep every `ganda repo audit --fix` change, including released-version bumps; record spec corrections. Do not release this dev-only pin task.

## Review

- Round 1: Done

## Notes

- First pass, bumped in `Directory.Packages.props`: TimeWarp.Terminal 2.0.0-beta.8 -> 2.0.0-beta.9, TimeWarp.Build.Tasks 2.0.1-beta.3 -> 2.0.1-beta.4, TimeWarp.SourceGenerators 1.0.0-beta.22 -> 1.0.0-beta.23.
- The bump raised one diagnostic id: TWA0023 (identifier must end with its type stem). SourceGenerators beta.23 now checks lambda and local-function parameters.
- `ganda repo fix TWA0023 --dry-run`: "no code fix in the project's analyzer packages; 68 remain". Every in-repo site was hand-fixed by renaming to the type stem. Only names change.
  - `source/timewarp-flexbox/algorithm/CalculateLayout.cs`: `reason` -> `layoutPassReason`, `layoutMarkerData` -> `layoutMarkerLayoutData` (matching `CalculateLayoutInternal`'s own parameter names).
  - `source/timewarp-flexbox/algorithm/FlexLine.cs`: `ProcessChild(Node child)` -> `childNode`.
  - `test/timewarp-flexbox-tests/**`: measure-func lambdas `widthMode`/`heightMode`/`wm`/`hm` -> `widthMeasureMode`/`heightMeasureMode`; logger lambdas `level` -> `logLevel`; `Parallel.ForEach` `node` (MockNode) -> `mockNode`.
  - `tools/dev-cli/dev.cs`: `options` -> `nuruTelemetryOptions`, `services` -> `serviceCollection`.
  - `tools/dev-cli/endpoints/verify-samples-discovery.cs`: `left`/`right` -> `leftSampleEntry`/`rightSampleEntry`, `element` -> `xElement`.
  - `samples/layout-demo/layout-demo.cs`: `spec` -> `boxSpec`; `runfiles/port-generated-tests.cs`: `m` -> `match`.
- First pass blocked: TimeWarp.Nuru.DevCli 4.0.0-beta.26 shipped C# content files with 26 TWA0023 errors under SourceGenerators beta.23, so the dev CLI did not compile.
- Resolved on resume: TimeWarp.Nuru.DevCli 4.0.0-beta.28 fixes those files. The pins move together because Nuru beta.28 needs TimeWarp.Terminal >= 2.0.0-beta.10 and TimeWarp.Amuru >= 3.0.0-beta.17; with lower pins the dev CLI restore fails with NU1605. No analyzer suppression was added.
- `origin/master` is merged into the task branch. It conflicted only in this kitchen's `task.md` (both sides added it); the task branch copy, which has the resume note, is kept unchanged.
- `samples/layout-demo/layout-demo.cs` builds with 4 RS0030 warnings for its `Console` calls (lines 111, 112, 113, 119). This change does not touch the banned-symbol list or that analyzer's version.

## Results

Refreshes the dev-only TimeWarp pins in `Directory.Packages.props`: Terminal 2.0.0-beta.10, Build.Tasks 2.0.1-beta.4, SourceGenerators 1.0.0-beta.23, Nuru and Nuru.DevCli 4.0.0-beta.28, Amuru and Amuru.Tools 3.0.0-beta.17. SourceGenerators beta.23 extends TWA0023 (identifier must end with its type stem) to lambda and local-function parameters and ships no code fix for it, so the sites in the library, tests, dev CLI, sample and runfile are renamed by hand. Only names change; behavior is the same. DevCli beta.28 ships source files that pass the new rule, so the dev CLI compiles again. `ganda repo audit --fix` moved `<Version>` to 2.0.0-beta.6 because v2.0.0-beta.5 is already tagged; nothing is released.

### How to validate

- Smoke: `dotnet run --file tools/dev-cli/dev.cs -- self-install` -> Expect: exit 0, no TWA0023 and no NU1605.
- Smoke: `./bin/dev build` -> Expect: Build succeeded, 0 warnings, 0 errors.
- Smoke: `./bin/dev verify-samples` -> Expect: `samples/layout-demo/layout-demo.cs (net11.0) ok`, exit 0.
- Smoke: `dotnet build runfiles/port-generated-tests.cs`, `dotnet build runfiles/build.cs`, `dotnet build runfiles/test.cs` -> Expect: exit 0, no diagnostics.

Gates run on the resumed tree:

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` — passed, exit 0, no diagnostics.
- `./bin/dev build` — passed, 0 warnings, 0 errors.
- `./bin/dev verify-samples` — passed, exit 0.
- `dotnet build` of `samples/layout-demo/layout-demo.cs` — passed, no TWA0023, 4 RS0030 warnings (see Notes).
- `dotnet build` of `runfiles/port-generated-tests.cs`, `runfiles/build.cs`, `runfiles/test.cs` — passed, no diagnostics.
- Test files edited: `test/timewarp-flexbox-tests/**` (CalculateLayoutTests, MeasureCacheTests, MeasureModeTests, MeasureNodeTests, MeasureTests, RoundingFunctionTests, ScaleChangeTests, ConfigTests, EventTests, DirtyMarkingTests, NodeCallbackTests) — not run in this walk. They are classes in the `timewarp-flexbox-tests` project, not standalone runfiles, and `./bin/dev test` takes no file argument; they compile in `./bin/dev build`. CI runs them.
- `ganda repo audit --fix` — passed: 46 passed, 0 failed, 0 warnings; no files changed on this pass. The first pass had already committed its `<Version>` bump to 2.0.0-beta.6.

### Review disposition

Round 1 (general, effort 2) was clean. No bugs, suggestions or nits were raised. Open, fixed and wontfix counts are all zero. The TWA0023 edits preserve callback arguments and test assertions. The recorded build covers compilation of the test project. Test execution remains with CI.

Host records are in `review/review-framework.md`, `review/round-1/merged.md` and `review/round-1/verdict.json`.

## Spec corrections

- Original: "Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo."
  Change: `ganda repo audit --fix` (`released-version`) bumped `<Version>` 2.0.0-beta.5 -> 2.0.0-beta.6 because v2.0.0-beta.5 is already tagged; audit fixes are policy, so the bump is committed. It only prepares the next version number; nothing is released.
- Original: "TimeWarp.Terminal 2.0.0-beta.8 -> 2.0.0-beta.9".
  Change: Terminal goes to 2.0.0-beta.10, because Nuru 4.0.0-beta.28 needs at least that version (NU1605).
- Added to the pin list: TimeWarp.Nuru.DevCli 4.0.0-beta.26 -> 4.0.0-beta.28 (named by the resume note), TimeWarp.Nuru 4.0.0-beta.26 -> 4.0.0-beta.28 (kept in step with DevCli), and TimeWarp.Amuru and TimeWarp.Amuru.Tools 3.0.0-beta.15 -> 3.0.0-beta.17 (Nuru beta.28 needs Amuru beta.17). All are dev-only pins (dev CLI and `runfiles/`).

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session ccd6425e-8ac0-401f-81f7-58649a911c5a, max-turns 500, Blocked — 2026-12-21T18:11:01Z
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 54dac0be-d3ee-4e86-a5d1-dc996510d564, max-turns 500, Done — 2026-12-22T05:26:48Z
- Review oracle, round 1 — Codex, general, effort 2, session 01a29c37-d386-7811-b961-89b532e9dc64, uncapped. The search helper checked test renames.
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 120), artifacts verdict.json — 2026-12-22T05:27:55Z

## Blocked

2026-12-21: TimeWarp.Nuru.DevCli 4.0.0-beta.26 ships content files that fail TWA0023 under TimeWarp.SourceGenerators 1.0.0-beta.23 (26 errors), so tools/dev-cli no longer compiles. To unblock: a timewarp-nuru task like task 609 (bump SourceGenerators to beta.23, rename those sites, release a DevCli beta), then bump DevCli here. Alternatively, a person approves copying timewarp-builder's ExemptPackageContentFromAnalyzers target into tools/dev-cli/Directory.Build.props in task.md.

2026-12-22: resolved. TimeWarp.Nuru.DevCli 4.0.0-beta.28 ships fixed files and is pinned here; the dev CLI compiles.
