# Architecture: observed and intended

Snapshot: see `scope.md`. Written by claude-opus-5-6 / 67b46674-aec5-4f57-a18e-29e01a69251b,
2026-12-23. The proposed diagram, if the findings justify one, goes in
`proposed-architecture.md`.

## Observed: projects and packages

```mermaid
flowchart LR
  subgraph repo[This repository]
    lib[TimeWarp.Flexbox library]
    tests[timewarp-flexbox-tests]
    bench[benchmarks]
    smoke[AOT smoke]
    demo[layout-demo runfile]
    shrink[test-shrink spike]
    dev[dev CLI runfile]
    scripts[runfiles build.cs and test.cs]
  end
  subgraph org[TimeWarp packages]
    nuru[Nuru and Nuru.DevCli]
    amuru[Amuru and Amuru.Tools]
    terminal[Terminal]
    fixie[Fixie]
    buildtime[Build.Tasks and SourceGenerators]
    published[Flexbox 2.0.0-beta.5 from nuget.org]
  end
  tests -->|E1| lib
  lib -.->|E2 internals visible| tests
  bench -->|E3| lib
  smoke -->|E4| lib
  demo -->|E5| lib
  shrink -->|E6| lib
  tests -->|E7| fixie
  dev -->|E8| nuru
  dev -->|E9| amuru
  dev -->|E10| terminal
  scripts -->|E11| amuru
  lib -.->|E12 build only| buildtime
  nuru -->|E13| terminal
  nuru -->|E14| amuru
  amuru -->|E15| terminal
  terminal -->|E16| published
```

| Edge | Reference |
|------|-----------|
| E1 | `test/timewarp-flexbox-tests/timewarp-flexbox-tests.csproj:17` |
| E2 | `source/timewarp-flexbox/timewarp-flexbox.csproj:6` |
| E3 | `benchmarks/timewarp-flexbox-benchmarks/time-warp.flexbox.benchmarks.csproj:13` |
| E4 | `tests/timewarp-flexbox-aot-smoke/timewarp-flexbox-aot-smoke.csproj:18` |
| E5 | `samples/layout-demo/layout-demo.cs:5` |
| E6 | `spikes/cramer/test-shrink.cs:2` |
| E7 | `test/timewarp-flexbox-tests/timewarp-flexbox-tests.csproj:10` |
| E8 | `tools/dev-cli/Directory.Build.props:32-33` |
| E9 | `tools/dev-cli/Directory.Build.props:34,36` |
| E10 | `tools/dev-cli/Directory.Build.props:37` |
| E11 | `runfiles/build.cs:4-5`, `runfiles/test.cs:4-5` |
| E12 | `Directory.Build.props:67`, `PrivateAssets="all"`. Applies to every project and runfile, drawn once |
| E13, E14 | `timewarp.nuru.nuspec` 4.0.0-beta.28 in the local package cache |
| E15 | `timewarp.amuru.nuspec` 3.0.0-beta.17 in the local package cache |
| E16 | `timewarp.terminal.nuspec` 2.0.0-beta.10 in the local package cache |

E13 to E16 are edges between published packages, outside this repository's manifests. They are
drawn because they lead back to Flexbox.

### Cycles and leaks

- **Project cycles: none.** Every project edge points at the library. E2 grants access and is not a
  reference.
- **Package loop through the dev CLI.** The tool that builds and releases Flexbox restores a
  published Flexbox (E8 or E10, then E16). It is not a cycle among packages: the library depends on
  no TimeWarp package at run time, and the dev CLI is not packed. Its practical effect was task
  history recorded in `nuget.config:8-14`: a restore of the dev CLI needs `TimeWarp.Flexbox` to be
  available from the feed.
- **Transitive leaks: none.** The library has no `PackageReference` of its own. The inherited ones
  are all `PrivateAssets="all"` (`Directory.Build.props:60-67`). No candidate leak was found in the
  39 public types, whose signatures use library types and the base class library.

## Observed: inside the library

Edges are type references between folders, found by a name search and then corrected by reading
the matches. Matches that were only a property or enum member with the same name were removed
(`Style.FlexBasis`, `Style.JustifyContent`, `Align.Baseline`, the nested `Overflow` class), as was a
region title in `Config.cs:200`. `Config` passes nodes as `object` and does not name the `Node` type.

```mermaid
flowchart TD
  algorithm --> node
  algorithm --> style
  algorithm --> config
  algorithm --> event
  algorithm --> debug
  algorithm --> numeric
  algorithm --> enums
  node --> algorithm
  node --> style
  node --> config
  node --> event
  node --> debug
  node --> numeric
  node --> enums
  style --> node
  style --> numeric
  style --> enums
  style --> ygvalue[YGValue]
  config --> debug
  config --> enums
  debug --> node
  debug --> config
  debug --> enums
  event --> config
  event --> enums
  ygvalue --> enums
  ygvalue --> numeric
```

The folders share one assembly and one namespace, so the compiler does not limit these edges.
Folder cycles, with one reference for each direction:

| Cycle | Evidence |
|-------|----------|
| `algorithm` and `node` | `CalculateLayout.cs:33` takes a `Node`; `Node.cs:128` calls `CalculateLayout.Calculate`, and `CachedMeasurement.cs:17` uses `SizingMode` |
| `node` and `style` | `Node.cs:82` holds a `Style`; `Style.cs:54` refers to its owner `Node` |
| `config` and `debug` | `Config.cs:194` calls `YogaLog`; `log.cs:21` takes a `Config` |
| `node` and `debug` | `Node.cs:74` calls `YogaAssert`; `log.cs:20` takes a `Node` |
| `node`, `config`, and `debug` | `Node.cs:68` uses `Config`; `Config.cs:194` calls `YogaLog`; `log.cs:20` takes a `Node` |

Within `algorithm/`, the call graph has one strongly connected group:

- `CalculateLayout` calls `CalculateLayoutCore` (`CalculateLayout.cs:255`).
- `CalculateLayoutCore` calls `CalculateLayout` back (`CalculateLayoutCore.cs:732`).
- `CalculateLayoutCore` calls `FlexBasis` (180), `FlexDistribution` (274), and `AbsoluteLayout` (423).
  Each re-enters the layout pass through a static callback that `CalculateLayout.Calculate` sets
  (`CalculateLayout.cs:38-44`). `FlexDistribution` uses the `FlexBasis` callback
  (`FlexDistribution.cs:297`).

Layout is recursive over the tree, so re-entry itself is expected. The other twelve algorithm
files are not part of the group.

## Intended constraints

Only Evidence policy intent sources are used: enforced rules, then Purpose and Design regions
and build-file comments that record reasoning. Documentation was not used.

| # | Rule | Intent source | Holds today | Machine check |
|---|------|---------------|-------------|---------------|
| C1 | The library must not reference `TimeWarp.Terminal` | `source/timewarp-flexbox/debug/log.cs:7` (Design) | yes | proposed |
| C2 | The library is trimming and AOT safe | `timewarp-flexbox.csproj:15` | not run here | existing: AOT analyzers with warnings as errors, and the smoke step `workflow.yml:94-101` |
| C3 | The AOT smoke project references only the library | `timewarp-flexbox-aot-smoke.csproj:12-13` | yes (E4 only, plus build-time packages) | proposed |
| C4 | Everything targets `net11.0` only | `Directory.Build.props:22-26` | yes | partly existing: the shared default. Nothing rejects an override |
| C5 | Library internals are visible to the unit tests only | `timewarp-flexbox.csproj:4-6` | yes (E2 only) | proposed |
| C6 | `AbsoluteLayout` and `FlexBasis` have no compile-time dependency on `CalculateLayout` | `AbsoluteLayout.cs:15-16`, `CalculateLayout.cs:10-11`, `FlexBasis.cs:26` (Design) | yes for those two files. `CalculateLayoutCore` does depend on it, and no region covers that | proposed |
| C7 | Restore uses nuget.org only | `nuget.config:8-14` | yes | existing: `clear` and source mapping |
| C8 | Yoga port files and generated tests stay whole, and do not grow past a recorded length | `.editorconfig:431-440` | recorded lengths match for the library files | existing: TWA0038 and the `source-file-line-cap` audit check |
| C9 | Generated tests are changed by re-running the converter, not by hand | Purpose region in each generated file, for example `generated/GapTests.cs:4-6` | not verified here | proposed |
| C10 | Public names keep the Yoga names | `type-stem-identifier-attribute.cs:7-10` (Design) | not verified here | partly existing: TWA0023 requires the marker, and nothing compares names with Yoga |
| C11 | A pull request reports CI even when nothing needs building | `workflow.yml:17-21`, `workflow-command.cs:13-20` (Design) | yes | existing: `dev-workflow-classifier` and `workflow-file` audit checks |

**Forbidden edges found: none.** No observed edge breaks C1 to C7.

`ganda repo audit --list-checks` on 2026-12-23 lists no dependency-direction check. C1, C3, and C5
fit a Ramani `PackageConformance.Check` test or a new audit check. They hold today, so they are not
findings.

### Evidence gaps

| Gap | Sources checked | Where the rule would live |
|-----|-----------------|---------------------------|
| Direction between the library folders, and whether the folder cycles are intended | Design regions of all library files; enforced checks | A Design region on `Node.cs`, or a statement that folders mirror Yoga and carry no direction |
| Which Yoga revision the port and the generated tests follow | Purpose and Design regions; `port-generated-tests.cs` | A constant or header line the converter writes into each generated file |
| Whether separate trees may be laid out on several threads at once. `CalculateLayout.cs:49` uses `Interlocked` and `Event.cs:211` uses a lock, but no region states a rule | Design regions of `CalculateLayout.cs`, `Node.cs`, `Config.cs`; `Event.cs` has none | A Design region on `CalculateLayout.cs`, with a test |
| Whether the dev CLI may depend on a published Flexbox (E16) | `dev.cs` Design region, `nuget.config` comment (records the failure, not a rule) | The Design region of `tools/dev-cli/dev.cs` |

## Documentation compared with the diagrams

Read last, for drift only. The `consumer` boundary owns the detail.

- The readme's dependency claims (zero runtime dependencies, AOT compatible) agree with the
  manifests.
- `benchmarks/overview.md:5-30`, `samples/overview.md:13-38`, and `test/overview.md` describe
  component, rendering, or Terminal.Gui parts that no project here contains.
- `documentation/developer/overview.md:42-63` says design documents drive the code. The evidence
  policy treats documents as output, so this review does not use them as intent.

Status: complete
