## Goal (implementer restatement)

Delete what TimeWarp.SourceGenerators beta.24 now does itself

TimeWarp.SourceGenerators 1.0.0-beta.24 made some code and configuration in the consuming repositories unnecessary. Delete what applies to this repository. This is the rest of timewarp-source-generators task 081, which Steven approved on 2026-12-26.

- **Attribute copies:** the package emits an internal `TypeStemIdentifierAttribute` itself. Delete this repository's own internal copies (`type-stem-identifier-attribute.cs`). Uses of the attribute stay. When a project that uses it does not run the analyzer package, say so in `work.md` before choosing another way.
- **TWA0055 exemptions:** `NavigationManager.NavigateToCore`, `NavigationManager.SetNavigationLockState` and the `System.IO.TextWriter` methods `Write`, `WriteLine`, `WriteAsync`, `WriteLineAsync` and `Flush` are exempt in the package. Remove them from `dotnet_diagnostic.TWA0055.exempt_methods` in `.editorconfig`, with the comments that explain them. Keep every other entry. Delete the key when nothing is left.
- **`excluded_files`:** the option of TW0001 and TW0007 no longer exists. Where a section still sets it, use `severity = none` for that rule in the section when a build shows that it is needed, or delete the section. Update the comment.

Do not change the public `TypeStemIdentifierAttribute` that timewarp-architecture ships. Change nothing else. Build and run the affected tests. No release.

- Repo change spec source-generators-beta24-cleanup sha256 ba679033b2395c76960d8ab04025fcf23b06626c7827f949eef6d5a2d60baa36
- Applicability when minted: needs the change: not (source/timewarp-flexbox/analysis/type-stem-identifier-attribute.cs is missing) at 7c032601f122 (origin/HEAD)

Done when every condition below holds on the merged default branch:

- source/timewarp-amuru-tools/type-stem-identifier-attribute.cs is missing
- source/timewarp-amuru/type-stem-identifier-attribute.cs is missing
- source/timewarp-dev-tools-state/features/inspector/type-stem-identifier-attribute.cs is missing
- source/timewarp-flexbox/analysis/type-stem-identifier-attribute.cs is missing
- source/timewarp-jaribu-testing-platform/type-stem-identifier-attribute.cs is missing
- source/timewarp-jaribu/type-stem-identifier-attribute.cs is missing
- source/timewarp-mediator/type-stem-identifier-attribute.cs is missing
- source/timewarp-nuru/attributes/type-stem-identifier-attribute.cs is missing
- samples/05-persistence/wasm/sample-05-wasm/features/display-preferences/type-stem-identifier-attribute.cs is missing
- source/timewarp-state/attributes/type-stem-identifier-attribute.cs is missing
- source/timewarp-taratibu-routines/type-stem-identifier-attribute.cs is missing
- source/timewarp-taratibu/type-stem-identifier-attribute.cs is missing
- source/timewarp-terminal/type-stem-identifier-attribute.cs is missing
- .editorconfig lacks "NavigationManager.NavigateToCore"
- .editorconfig lacks "NavigationManager.SetNavigationLockState"
- .editorconfig lacks "System.IO.TextWriter.Write"
- .editorconfig lacks "TW0007.excluded_files"
- .editorconfig lacks "TW0001.excluded_files"

Recheck first: in the claimed worktree, test those conditions again before changing anything. When they all hold already, change no product file and write `No product change: already current under repo change spec source-generators-beta24-cleanup` under ## Results.

Release: none. This wave publishes no package: do not bump <Version> for this change, cut a release, or wait for a feed. The task walk's audit still runs; when it bumps a version that was already released (its released-version fix), commit that bump with this change. That bump is not a publish.

## Session

2026-12-28. Rechecked all 13 paths and five editorconfig conditions before editing. Only the Flexbox copy remained. Directory.Build.props imports TimeWarp.SourceGenerators for the library and Directory.Packages.props pins beta.24. Checked Yoga Style.h at d0396793b301 for flexGrow. The existing C# annotations and port behavior stay intact.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-28T07:40:26Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 21b327a3-c85d-4851-9fb1-9f5558777e7e, max-turns 80, artifacts verdict.json — 2026-12-28T07:41:41Z

## Results

Flexbox now uses the internal TypeStemIdentifierAttribute emitted by TimeWarp.SourceGenerators beta.24. Removing the local copy exposed CS0246 because the generated type lives in TimeWarp.SourceGenerators. A single global import keeps all 21 annotations unchanged. No editorconfig cleanup was needed.

### How to validate

Smoke — Run the build and focused Fixie commands below. No tests reference the attribute directly. These test files lack the `#if !JARIBU_MULTI` guard and are not standalone runfiles. CI runs the full suite.

Expect — The library compiles with the generated marker and the annotated types retain their behavior.

- `./bin/dev build` passed after the namespace import, zero warnings and errors.
- `./bin/dev test --filter 'StyleTests.*'` passed 19 cases in StyleTests.cs, including StyleSizeLength coverage.
- `./bin/dev test --filter 'StyleLengthTests.*'` passed 22 cases in StyleLengthTests.cs.
- `./bin/dev test --filter 'ConfigTests.*'` passed 34 cases in ConfigTests.cs.
- `./bin/dev test --filter 'NodeTests.*'` passed 63 cases in NodeTests.cs.
- `./bin/dev test --filter 'FloatOptionalTests.*'` passed 56 cases in FloatOptionalTests.cs.
- `./bin/dev test --filter 'LayoutResultsTests.*'` passed 24 cases in LayoutResultsTests.cs.
- `ganda repo audit --fix` passed 47 checks with zero failures. Warnings covered the package project URL (404), pull request OIDC scope and four unmatched paths.

### Review disposition

Round 1, effort 1, `general` reviewer on commit 8ce6d3d. No findings. Bug, suggestion and nit counts are all 0. Disposition: clean. The goal restatement matches the task. See `review/review-framework.md` and `review/round-1/`.

## Review

- Round 1: Done
