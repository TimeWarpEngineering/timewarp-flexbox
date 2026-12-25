# Inventory

Snapshot: see `scope.md`. Paths are relative to the source checkout. The working tree was clean and
had no untracked files. The two commits after the reviewed revision (`fd7fb92`, `cdf59ea`) touch
only the excluded host folder.

Written by claude-opus-5-6 / 67b46674-aec5-4f57-a18e-29e01a69251b, 2026-12-23. This file states
facts. It raises no findings and assigns no finding IDs.

## Projects

`timewarp-flexbox.slnx` lists four projects (lines 3, 6, 9, 12).

| Project | Kind | Packable | Target | In slnx |
|---------|------|----------|--------|---------|
| `source/timewarp-flexbox/timewarp-flexbox.csproj` | Library, assembly and package `TimeWarp.Flexbox` | yes, `source/Directory.Build.props:18`, version `2.0.0-beta.6` (line 8) | net11.0 | yes |
| `test/timewarp-flexbox-tests/timewarp-flexbox-tests.csproj` | Fixie tests | no | net11.0 | yes |
| `benchmarks/timewarp-flexbox-benchmarks/time-warp.flexbox.benchmarks.csproj` | BenchmarkDotNet exe | no | net11.0 | yes |
| `tests/timewarp-flexbox-aot-smoke/timewarp-flexbox-aot-smoke.csproj` | Native AOT exe | no | net11.0 | yes |

Runfiles (file-based apps), none in the solution:

| Runfile | Purpose | Run by |
|---------|---------|--------|
| `tools/dev-cli/dev.cs` | Dev CLI entry point | CI (`workflow.yml:79,81`), `bin/dev` |
| `samples/layout-demo/layout-demo.cs` | ASCII and HTML demo | `dev verify-samples` |
| `runfiles/build.cs`, `runfiles/test.cs` | Build and test scripts | by hand |
| `runfiles/port-generated-tests.cs` | Converts Yoga gtest C++ to C# tests | by hand |
| `spikes/cramer/test-shrink.cs` | Spike | by hand |

`spikes/cramer/debug-layout-test.cs` has top-level statements but no shebang and no `#:project`
line, so it is neither a runfile nor part of a project.

## Manifests and build configuration

- `Directory.Build.props`: `net11.0` only (26), `IsPackable` false by default (30), warnings as
  errors (36, 45), analysis `latest-all` (41), five analyzer packages (60-64), and on line 67
  `BannedApiAnalyzers`, `TimeWarp.Build.Tasks`, and `TimeWarp.SourceGenerators`. Every one is
  `PrivateAssets="all"`. The runfiles inherit this file too.
- `Directory.Packages.props`: central versions. TimeWarp pins: `Amuru` and `Amuru.Tools`
  3.0.0-beta.17, `Terminal` 2.0.0-beta.10, `Build.Tasks` 2.0.1-beta.4, `Nuru` and `Nuru.DevCli`
  4.0.0-beta.28, `SourceGenerators` 1.0.0-beta.23, `Fixie` 3.1.0.
- `msbuild/repository.props`: repository path properties, imported by the root props file.
- `source/Directory.Build.props`: version and package metadata, `GeneratePackageOnBuild` (20),
  embedded debug symbols (27). It packs `readme.md` and `assets/logo.png`.
- `test/Directory.Build.props`: test-wide analyzer suppressions.
- `tools/dev-cli/Directory.Build.props`: dev CLI packages and analyzer suppressions.
  `tools/dev-cli/source/Directory.Build.props` is the only file in its folder.
- `nuget.config`: nuget.org is the only feed (5), with the reason in a comment (8-14).
- `.config/dotnet-tools.json`: `fixie.console` 4.2.0.
- No non-.NET manifest (`package.json`, `go.mod`) is tracked.

## Ownership inside the library

All library code is in one namespace, `TimeWarp.Flexbox`. The folders follow Yoga's C++ folders.

| Folder | Owns | Main types |
|--------|------|------------|
| `algorithm/` | The layout pass, caching, pixel rounding | `CalculateLayout` (public entry), `CalculateLayoutCore` (the 11 steps), `FlexBasis`, `FlexLine`, `FlexDistribution`, `JustifyContent`, `AbsoluteLayout`, `MeasureNode`, `Baseline`, `BoundAxis`, `Cache`, `PixelGrid`, `SizingMode` |
| `node/` | The mutable tree, layout results, dirty propagation, cloning | `Node`, `LayoutResults`, `CachedMeasurement`, `LayoutableChildren<T>` |
| `style/` | Style properties and their packed storage | `Style`, `StyleLength`, `StyleSizeLength`, `StyleValueHandle`, `StyleValuePool`, `SmallValueBuffer` |
| `config/` | Per-tree settings, errata, clone and log callbacks | `Config`, `ExperimentalFeatureSet` |
| `numeric/` | Undefined-aware floats | `FloatOptional`, `Comparison` |
| `enums/` | Public enums, CSS strings, ordinal helpers | 19 public enums, `YogaEnums` |
| `event/` | Internal event publishing | `YogaEvent`, `LayoutData`, the event data records |
| `debug/` | Assertions and default logging | `YogaAssertException`, `YogaAssert`, `YogaLog` |
| `analysis/` | Analyzer opt-out marker | `TypeStemIdentifierAttribute` (internal) |

State with process lifetime, all static:

- `CalculateLayout.GenerationCount` (`CalculateLayout.cs:26`)
- `FlexBasis.CalculateLayoutInternalFunc` (`FlexBasis.cs:48`)
- `AbsoluteLayout.CalculateLayoutInternal` (`AbsoluteLayout.cs:36-38`)
- the `YogaEvent` subscriber list (`Event.cs:210-211`)

Every library file has a Purpose region, and most name the original C++ file. Files with no
Design region: `FlexDirectionUtils.cs`, `Event.cs`, `CachedMeasurement.cs`, `ILayoutableNode.cs`,
`global-usings.cs`.

## Public API surface

One package, 39 public types:

- Classes: `Node`, `Style`, `Config`, `LayoutResults`, `YogaAssertException`
- Static classes: `CalculateLayout`, `Comparison`, `StyleLengthExtensions`,
  `StyleSizeLengthExtensions`
- Structs: `YGValue`, `YGSize`, `FloatOptional`, `StyleLength`, `StyleSizeLength`,
  `ExperimentalFeatureSet`
- Delegates: `MeasureFunc`, `BaselineFunc`, `DirtiedFunc`, `CloneNodeFunc`, `YogaLogHandler`
- Enums (19): `Align`, `BoxSizing`, `Dimension`, `Direction`, `Display`, `Edge`, `Errata`,
  `ExperimentalFeature`, `FlexDirection`, `Gutter`, `Justify`, `LogLevel`, `MeasureMode`,
  `NodeType`, `Overflow`, `PhysicalEdge`, `PositionType`, `Unit`, `Wrap`

Layout has two entry points: `CalculateLayout.Calculate(...)` and `Node.CalculateLayout(...)`,
which calls it (`Node.cs:124-128`).

The repository has no HTTP endpoints and no template a consumer instantiates.

`skills/flexbox/SKILL.md` is agent-facing usage text for the package.

## Dev CLI

Defined here: `build`, `test`, `verify-samples`, `workflow` (`tools/dev-cli/endpoints/`).
From `TimeWarp.Nuru.DevCli`, per the Design region in `dev.cs:9-11`: `clean`, `self-install`,
`check-version`, `release`. The installed package also ships audit, doctor, and benchmark
commands.

`dev workflow` runs clean, build, verify-samples, test. For a release it then runs
check-version, pack, push, and a site notification (`workflow-command.cs:1-5`).

## CI

One workflow, `.github/workflows/workflow.yml`, one job. Steps: checkout, .NET 11 setup, release
credentials, `dev workflow`, coverage upload, AOT smoke publish and run, package upload. The push
trigger has a paths filter (8-16). The pull request trigger has none (17-21), and the shared
classifier decides whether to build.

## Generated code and analyzers

- The repository has no source generator or analyzer of its own.
- `runfiles/port-generated-tests.cs` writes `test/timewarp-flexbox-tests/generated/*.cs` from
  Yoga's `tests/generated/YG*Test.cpp`. The output is committed. A Yoga checkout path is an
  argument. `IntrinsicSizeMeasure.cs` in that folder is written by hand, as its Purpose region says.
- The dev CLI uses Nuru's source generator. That output is not committed and was not read.
- `test/timewarp-flexbox-tests/timewarp-flexbox-tests.csproj:23-52` writes an analyzer config
  during the build so that `TWA0004` skips Fixie's own entry point.

## Tests

Counts are test-shaped public parameterless methods found by pattern, not a test run.

| Area | Files | Methods | Covers |
|------|-------|---------|--------|
| `generated/` | 26 | 542 | End-to-end layouts from Yoga fixtures |
| Everything else in `test/timewarp-flexbox-tests/` | 52 `*Tests.cs` | 926 | Unit tests of the internals, and hand-ported Yoga tests |
| `tests/timewarp-flexbox-aot-smoke/program.cs` | 1 | n/a | Layout values in a native binary |
| `samples/layout-demo/` | 1 | n/a | Run by `dev verify-samples`, which checks the output file exists and is not empty |

- Tests reach internals through `InternalsVisibleTo` (`timewarp-flexbox.csproj:6`).
- `dev test` fails when no Cobertura file is written (`test-command.cs:111-113`).
- No test project covers the dev CLI, the sample discovery code, or the test converter.
- The benchmarks (6 `[Benchmark]` methods) are built with the solution. CI does not run them.

## Open work already on the board

- 148 (backlog): `FixFlexBasisFitContent` is not implemented, and one generated test is skipped.
- 149 (backlog): the auto min-size extension is not implemented, and 16 ported tests are omitted.

A reviewer who reaches either gap cites the task and does not raise it as new.

## Leads for boundary reviewers

Seen while listing files, and **not verified as defects**. The owning boundary checks each one.

| Boundary | Observation |
|----------|-------------|
| `algorithm` | Three ways to handle the missing layout callback: assert (`FlexBasis.cs:224-226`), throw (`AbsoluteLayout.cs:56-60`), skip silently (`FlexDistribution.cs:297`). |
| `algorithm` | `CalculateLayoutCore.cs:732` calls `CalculateLayout` directly, while `FlexBasis` and `AbsoluteLayout` go through static callbacks meant to avoid that cycle. |
| `node` | `Config.CloneNode` and `Config.Log` pass nodes as `object` (`Config.cs:186,207`), and `YogaLog` writes to the console by default (`log.cs:27-46`). |
| `conformance` | No tracked file outside `kanban/` that was searched records the Yoga revision the port or the generated tests came from. |
| `tooling` | `msbuild/repository.props:6` names `timewarp-flexbox.sln`; the file is `timewarp-flexbox.slnx`. Of its directory properties, a search found only `SourceDirectory`, `RepositoryRoot`, `ArtifactsDirectory`, and `PackagesDirectory` in use. |
| `tooling` | `tools/dev-cli/source/Directory.Build.props` governs no project and states a different license (`Unlicense`) from the package (`MIT`). |
| `tooling` | The push paths filter omits `samples/`, `msbuild/`, `nuget.config`, and `readme.md`, which the build, sample check, or package uses. |
| `tooling` | `runfiles/build.cs` and `runfiles/test.cs` overlap `dev build` and `dev test`. Unit tests are in `test/`, the AOT smoke project is in `tests/`. |
| `consumer` | `spikes/cramer/test-shrink.cs` uses `FlexLayoutEngine` and `FlexValue`, which the library does not declare. |
| `consumer` | `benchmarks/overview.md`, `samples/overview.md`, `test/overview.md`, and `documentation/developer/overview.md` describe UI components, rendering, or Terminal.Gui. The code has none. |
| `consumer` | `oracle-ci-fix-1-20261207t014853602z.prompt.md`, a CI-fix prompt, is tracked at the root. `glossary.md` holds only example rows. |
| `consumer` | The readme and `PackageReleaseNotes` name `2.0.0-beta.2`; the version is `2.0.0-beta.6`. |

Status: complete
