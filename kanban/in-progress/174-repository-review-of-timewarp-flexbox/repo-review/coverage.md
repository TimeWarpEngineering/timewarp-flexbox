# Coverage

Statuses: `examined`, `sampled`, `skipped`, `unverified`. Each boundary review adds or replaces its
rows. The inventory unit read manifests and regions, not full source.

| Area | Boundary | Status | Reason |
|------|----------|--------|--------|
| `source/timewarp-flexbox/algorithm/` | `algorithm` | examined | read all 17 files and compared them with Yoga |
| `algorithm` unit tests: `AlignUtils`, `Baseline`, `BoundAxis`, `CalculateLayout`, `HadOverflow`, `MeasureCache`, `MeasureNode`, `PixelGrid`, `TrailingPosition`, `ZeroOutLayoutRecursively` | `algorithm` | examined | read all 10 files |
| `algorithm` unit tests: `Cache`, `FlexBasis`, `FlexDistribution`, `FlexLine`, `JustifyContent`, `LayoutHelpers`, `Relayout`, `ScaleChange` | `algorithm` | sampled | method names for all 8 files, part of the bodies for most; the rest unverified |
| `source/timewarp-flexbox/{node,config,event,debug}/` | `node` | examined | read all 9 files and compared them with Yoga |
| `test/timewarp-flexbox-tests/{node,config,event}/` | `node` | examined | read all 13 files |
| `source/timewarp-flexbox/{style,numeric,enums,analysis}/`, `YGValue.cs`, `global-usings.cs` | `style` | examined | read all 12 files and compared them with Yoga |
| `test/timewarp-flexbox-tests/{style,numeric,enums}/`, `YGValueTests.cs` | `style` | examined | read all 9 files |
| `runfiles/port-generated-tests.cs`, `generated/IntrinsicSizeMeasure.cs` | `conformance` | examined | read in full |
| The other 25 files in `test/timewarp-flexbox-tests/generated/` | `conformance` | sampled | all compared with regenerated output; 2 read in full, parts of 2 more |
| Hand-ported tests: `AutoMinSize`, `BaselineFunc`, `RoundingFunction`, `RoundingMeasureFunc` | `conformance` | examined | read all 4 files |
| Hand-ported tests: `AlignBaseline`, `AspectRatio`, `ComputedMargin`, `ComputedPadding`, `Edge`, `FlexGap`, `MeasureMode`, `Measure` | `conformance` | sampled | names and numbers compared with Yoga for all 8; bodies read in part for 3 |
| Build files, CI, hooks, dev CLI, build and test runfiles | `tooling` | examined | read all 39 files; nothing was built or run |
| Samples, AOT smoke, benchmarks, spikes, skill, readme, `agents.md`, overviews, `documentation/`, other root files | `consumer` | examined | read all; nothing was built or run |
| `.opencode/`, `assets/` | `consumer` | examined | read all except the theme file and SVG path data, which were sampled |
| `kanban/` | none | skipped | task history, out of scope (`scope.md`) |
| `.agent/workspace/`, `.agents/` | none | skipped | dated agent notes, out of scope (`scope.md`) |
| Source shipped in the `TimeWarp.Nuru.DevCli` package | none | skipped | owned by `timewarp-nuru` |
