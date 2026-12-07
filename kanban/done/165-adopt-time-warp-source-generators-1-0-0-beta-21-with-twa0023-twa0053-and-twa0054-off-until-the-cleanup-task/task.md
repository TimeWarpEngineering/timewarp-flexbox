# Adopt TimeWarp.SourceGenerators 1.0.0-beta.21 with TWA0023, TWA0053 and TWA0054 off until the cleanup task

## Description

This repo pins `TimeWarp.SourceGenerators` 1.0.0-beta.17. 1.0.0-beta.21 is on nuget.org, so
`ganda repo audit` fails `package-pin-currency` on every branch and nothing here can merge
through a wave.

1.0.0-beta.21 turns three rules on by default that beta.17 left off:

| Rule | What it reports |
|------|-----------------|
| TWA0023 | identifiers that do not end with their type stem |
| TWA0053 | comments outside a Purpose, Design, or Open Questions region |
| TWA0054 | dated text in regions |

Where it bit: release-pending wave `20261206T211935Z-5dd746` parked timewarp-mediator 048 at
audit on 2026-12-06. The bump failed the build at about 140 places, and that park blocked
contracts, state, nuru and architecture.

Decision (Steven, 2026-12-07): "follow the nuru route with dedicated cleanup task for all repos
in the wave". The nuru route is in timewarp-nuru `.editorconfig`: take the bump, switch the
three rules off, name the task that removes the lines.

Do this:

1. Bump `TimeWarp.SourceGenerators` to 1.0.0-beta.21, or the latest on nuget.org if newer.
2. In `.editorconfig`, add this block. Task 166 is the cleanup task in this repo.

```
# TimeWarp.SourceGenerators 1.0.0-beta.21 turned TWA0023, TWA0053 and TWA0054 on by default
# (beta.17 left them off). Off here until task 166 fixes the repo and removes these three lines.
dotnet_diagnostic.TWA0023.severity = none # task 166 removes: type-stem identifiers
dotnet_diagnostic.TWA0053.severity = none # task 166 removes: comments outside context regions
dotnet_diagnostic.TWA0054.severity = none # task 166 removes: dated text in regions
```

3. If `.editorconfig` already sets one of these severities, keep one line per rule in the block
   above and delete the older line.
4. Do not fix the findings here. That is task 166.

The `.editorconfig` change is the approved exception for this task. It is not an audit
downgrade to argue about.

## Goal (implementer restatement)

Move this repo off the stale `TimeWarp.SourceGenerators` 1.0.0-beta.17 pin to 1.0.0-beta.21
(the newest on nuget.org) so `package-pin-currency` passes. beta.21 turns TWA0023, TWA0053 and
TWA0054 on, so the `[*.cs]` section of `.editorconfig` gets the exact three-line `none` block
from the description, each line naming task 166. No source is changed to satisfy those rules.
Other stale pins the audit would name (Nuru, Nuru.DevCli, Amuru, Amuru.Tools, Terminal) are
bumped too when they build clean.

Acceptance:
- `Directory.Packages.props` pins `TimeWarp.SourceGenerators` at 1.0.0-beta.21 or later.
- `.editorconfig` carries the three TWA0023/TWA0053/TWA0054 `none` lines naming task 166, one
  line per rule.
- `./bin/dev build` passes and the covering tests pass with no source edits for those rules.

CI fix for run 47731299420: `TimeWarp.Terminal` 2.0.0-beta.6 depends on public
`TimeWarp.Flexbox` 2.0.0-beta.3. `nuget.config` mapped that id only to GitHub Packages, and
the exact pattern outranked nuget.org, so `dotnet run tools/dev-cli/dev.cs` on a pull request
asked the private feed with no credentials and failed NU1301 401. Flexbox restores from
nuget.org only.

## Checklist

- [x] `TimeWarp.SourceGenerators` is pinned at 1.0.0-beta.21 or later
- [x] `.editorconfig` has the three `none` lines, each naming task 166
- [x] `./bin/dev build` and the tests pass with no source changes for these three rules
- [ ] `ganda repo audit` passes, with `package-pin-currency` green (the host audit step runs it on the pushed head; every TimeWarp pin was checked against nuget.org on 2026-12-07 and is the newest, see `## Results`)

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven after the release-pending wave parked
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session b4e1a541-67ab-4492-948c-5d2fd7983351, max-turns 500, Done — 2026-12-07T01:32:35Z
- Review oracle round 1: general (grok, cursor), session aa39504d-caf6-497c-838f-7ceac5354c84, effort 1, turn cap 80 (cursor uncapped), 2026-12-07. Open finding M1 in review/round-1/merged.md. No disposition while M1 is open.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7), session aa39504d-caf6-497c-838f-7ceac5354c84, max-turns 80, artifacts general.md, merged.md — 2026-12-07T01:39:39Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 93317255-f823-4877-930b-25e0dac86113, max-turns 500, Done — 2026-12-07T01:40:40Z
- Review oracle round 2: general (grok, cursor), session 3423d9b7-434c-433b-b963-9579a5df1fe7, effort 1, turn cap 80 (cursor uncapped), 2026-12-07. M1 confirmed fixed. Disposition clean in review/disposition.md.
- CI fix: run 47731299420 attempt 1, head e95d318. `dotnet run tools/dev-cli/dev.cs` failed NU1301 401 restoring `TimeWarp.Flexbox` from GitHub Packages. `TimeWarp.Terminal` 2.0.0-beta.6 depends on public 2.0.0-beta.3; the exact `github-timewarp` pattern outranked nuget.org.

## Review

- Round 1: Blocked — open M1
- Round 2: Done
## Notes

Other stale pins the audit names can be bumped in the same change when they build clean.

## Results

Pins `TimeWarp.SourceGenerators` at 1.0.0-beta.21, the newest on nuget.org, up from
1.0.0-beta.17, and restores `TimeWarp.Flexbox` from nuget.org. `TimeWarp.Terminal` 2.0.0-beta.6
depends on public `TimeWarp.Flexbox` 2.0.0-beta.3. The exact `github-timewarp` pattern for that
id outranked nuget.org, so a pull-request `dotnet run tools/dev-cli/dev.cs` asked GitHub
Packages with no credentials and failed NU1301 401 (run 47731299420). `nuget.config` now maps
every package, including `TimeWarp.Flexbox`, to nuget.org. In the `[*.cs]` section of
`.editorconfig`, TWA0023, TWA0053 and TWA0054 are set to `none`, and each line names task 166,
which removes them. No `.editorconfig` line set those rules before. The other stale pins also
move to the newest version on nuget.org and build clean: TimeWarp.Nuru and TimeWarp.Nuru.DevCli
4.0.0-beta.18 → 4.0.0-beta.20, TimeWarp.Amuru and TimeWarp.Amuru.Tools 3.0.0-beta.11 →
3.0.0-beta.12, and TimeWarp.Terminal 2.0.0-beta.3 → 2.0.0-beta.6. beta.21 also reports TW0007
(file-level `using` directives) in six files. That rule is not one of the three, so it is fixed
in source:
- `System.Collections` and `System.Globalization` move into the library's `global-usings.cs`.
- The benchmarks project gets a `global-usings.cs` for the two BenchmarkDotNet namespaces.
- `using TimeWarp.Flexbox;` is dropped from the AOT smoke test. The code sits in a child
  namespace, so it already sees those types.
- `using System.Collections.Generic;` is dropped from `MeasureModeTests.cs`. ImplicitUsings
  already supplies it.
No source changes for TWA0023/TWA0053/TWA0054. Task 166 does that.
The host audit's `analyzer-suppressions` check then failed on those three `.editorconfig` lines,
because they were not in `.timewarp/suppression-baseline.json`. They are the approved exception
for this task, so the three entries (`TWA0023`, `TWA0053`, `TWA0054`, 1 each under `.editorconfig`)
are added to the baseline by hand, the same way timewarp-nuru task 609 did. Task 166 removes them
from the baseline with the `.editorconfig` lines.

### How to validate

Smoke: `./bin/dev build`, then `./bin/dev test`.
Expect: the build succeeds with no TWA0023/TWA0053/TWA0054 or TW0007 errors. All 1468 tests in
`timewarp-flexbox-tests` pass. `ganda repo audit` reports `package-pin-currency` green.

Gates run (2026-12-07):
- `./bin/dev build` — pass (first run failed on TW0007 in 6 files; fixed, rerun green)
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` — pass (dev CLI compiles on Nuru 4.0.0-beta.20)
- `dotnet build runfiles/build.cs` — pass (runfile compiles on Amuru 3.0.0-beta.12)
- `test/timewarp-flexbox-tests/algorithm/MeasureModeTests.cs` — `dotnet test test/timewarp-flexbox-tests/timewarp-flexbox-tests.csproj --filter FullyQualifiedName~MeasureModeTests`: Fixie ran the whole project, 1468 passed, 0 failed. These tests also cover the edited `FloatOptional` and `SmallValueBuffer`. The dev CLI `test` takes no file argument, and this is a Fixie project, not Jaribu runfiles.
- `./bin/dev deps check` — not available in this repo's dev CLI
- `.timewarp/suppression-baseline.json` — host audit fix pass (2026-12-07): added the three approved entries; no code change, so no build or test rerun
- `ganda repo audit` — not run by the implementer. The walk's host audit step runs it and attests the pushed head, so `package-pin-currency` is recorded there.
- CI fix (2026-12-07, run 47731299420): `env -u NuGetPackageSourceCredentials_github-timewarp -u NUGET_AUTH_TOKEN -u GH_TOKEN dotnet build tools/dev-cli/dev.cs` — pass. Restore of `dev.cs.csproj` completed with only `https://api.nuget.org/v3/index.json` in `project.assets.json`, and `TimeWarp.Flexbox` 2.0.0-beta.3 resolved. No test file covers `nuget.config`; this is the restore CI failed.
- `./bin/dev build` — pass (0 warnings, 0 errors) after the nuget.config change.

Pin currency, checked by hand against the nuget.org flat container
(`https://api.nuget.org/v3-flatcontainer/<id>/index.json`) on 2026-12-07 for review round 1 M1.
`nuget.config` maps every package, including `TimeWarp.Flexbox`, to nuget.org. Each pin is the newest version listed:
- `TimeWarp.SourceGenerators` 1.0.0-beta.21 — newest 1.0.0-beta.21
- `TimeWarp.Nuru` 4.0.0-beta.20 — newest 4.0.0-beta.20
- `TimeWarp.Nuru.DevCli` 4.0.0-beta.20 — newest 4.0.0-beta.20
- `TimeWarp.Amuru` 3.0.0-beta.12 — newest 3.0.0-beta.12
- `TimeWarp.Amuru.Tools` 3.0.0-beta.12 — newest 3.0.0-beta.12
- `TimeWarp.Terminal` 2.0.0-beta.6 — newest 2.0.0-beta.6
- `TimeWarp.Build.Tasks` 2.0.1-beta.2 (unchanged) — newest 2.0.1-beta.2
- `TimeWarp.Fixie` 3.1.0 (unchanged) — newest 3.1.0

No further pin needed a bump, so the round 1 fix pass changes no product file.

Review: two rounds, roster general, effort 1. Round 1 raised M1 (bug, open): the pin-currency claim did not cover the unchanged TimeWarp pins. The fix pass recorded the nuget.org hand check above and changed no product file. Round 2 confirmed M1 fixed: those eight versions match `Directory.Packages.props`. Counts: bug 1 fixed, 0 open, 0 wontfix. Disposition: clean (`review/disposition.md`). No wontfix and no escalation. The implementer restatement matches the original task. Paths: `review/review-framework.md`, `review/round-2/merged.md`, `review/disposition.md`. This review did not run `./bin/dev build`, `./bin/dev test`, or `ganda repo audit`.
