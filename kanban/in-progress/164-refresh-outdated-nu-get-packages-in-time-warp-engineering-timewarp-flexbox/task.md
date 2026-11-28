# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-flexbox

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-flexbox.
Filter: TimeWarp.*
Outdated:
  TimeWarp.Amuru 3.0.0-beta.10 -> 3.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Amuru.Tools 3.0.0-beta.10 -> 3.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Terminal 2.0.0-beta.2 -> 2.0.0-beta.3 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Build.Tasks 2.0.1-beta.1 -> 2.0.1-beta.2 (dev-only: PrivateAssets=all on Directory.Build.props)
  TimeWarp.Nuru 4.0.0-beta.17 -> 4.0.0-beta.18 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Nuru.DevCli 4.0.0-beta.17 -> 4.0.0-beta.18 (dev-only: tools/dev-cli/Directory.Build.props)
Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
Edit Directory.Packages.props in this repo only.

## Goal (implementer restatement)

Bump the six outdated TimeWarp pins in `Directory.Packages.props`. Every one is consumed only by the dev CLI or as a private build asset, so the product package version stays put.

Acceptance criteria:
- `TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` move from 3.0.0-beta.10 to 3.0.0-beta.11.
- `TimeWarp.Terminal` moves from 2.0.0-beta.2 to 2.0.0-beta.3.
- `TimeWarp.Build.Tasks` moves from 2.0.1-beta.1 to 2.0.1-beta.2.
- `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` move from 4.0.0-beta.17 to 4.0.0-beta.18.
- The only product edit for the bump is `Directory.Packages.props`. `<Version>` in `source/Directory.Build.props` stays 2.0.0-beta.3.
- The dev CLI still compiles against the new pins, `./bin/dev build` passes, and `ganda repo audit` passes.

## Session

- Minted by ganda task wave run 20261128T223459Z-6b848e
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-11-28T23:18:42Z
- Review oracle: reviewer (claude, model claude-opus-5-5), effort 1, roster general, turn cap 80, session not reported, Done — 2026-11-29
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session c67b4a51-489b-483b-81ea-5a67845c66b4, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-11-28T23:19:55Z

## Results

- `Directory.Packages.props` (dev-only pins):
  - `TimeWarp.Amuru` 3.0.0-beta.10 -> 3.0.0-beta.11
  - `TimeWarp.Amuru.Tools` 3.0.0-beta.10 -> 3.0.0-beta.11
  - `TimeWarp.Terminal` 2.0.0-beta.2 -> 2.0.0-beta.3
  - `TimeWarp.Build.Tasks` 2.0.1-beta.1 -> 2.0.1-beta.2
  - `TimeWarp.Nuru` 4.0.0-beta.17 -> 4.0.0-beta.18
  - `TimeWarp.Nuru.DevCli` 4.0.0-beta.17 -> 4.0.0-beta.18
- `source/Directory.Build.props` `<Version>` unchanged at 2.0.0-beta.3. No release.
- `vscode-window-icon` remains an advisory (non-blocking) warning. `.vscode/settings.json` is gitignored local chrome and was not generated.

### Gates

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` (dev CLI rebuilt against the new pins): success.
- `./bin/dev build`: Build succeeded, 0 warnings, 0 errors. Packed `TimeWarp.Flexbox.2.0.0-beta.3.nupkg`.
- Test files: none added or edited. No product library code changed (package pins only), so no covering test file to run. CI runs the full suite.
- `ganda repo audit`: exit 0. "Repository passes — 1 advisory (non-blocking) warning(s)" (`vscode-window-icon`).

### How to validate

Smoke:
```bash
grep -oE 'TimeWarp\.(Amuru(\.Tools)?|Terminal|Build\.Tasks|Nuru(\.DevCli)?)" Version="[^"]+"' Directory.Packages.props
grep -o '<Version>[^<]*</Version>' source/Directory.Build.props
dotnet run --file tools/dev-cli/dev.cs -- self-install && ./bin/dev build
ganda repo audit
```
Expect: pins show Amuru and Amuru.Tools `3.0.0-beta.11`, Terminal `2.0.0-beta.3`, Build.Tasks `2.0.1-beta.2`, Nuru and Nuru.DevCli `4.0.0-beta.18`; `<Version>` is `2.0.0-beta.3`; the dev CLI installs and `./bin/dev build` reports "Build completed successfully!"; `ganda repo audit` reports "Repository passes" (only the advisory vscode-window-icon warning).

### Review disposition

- Rounds: 1. Effort 1, roster: general.
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix).
- Disposition: **clean**. No findings. The diff bumps exactly the six listed dev-only pins, and `<Version>` stays 2.0.0-beta.3.
- Artifacts: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

## Review

- Round 1: Done
