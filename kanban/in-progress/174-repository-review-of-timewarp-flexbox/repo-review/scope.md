# Repository review scope

- Trigger: ganda repo review (comprehensive), 2026-12-23
- Repository: TimeWarpEngineering/timewarp-flexbox
- Source checkout: /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-flexbox/master (branch master)
- Host task: 174 (kanban/to-do/174-repository-review-of-timewarp-flexbox)

## Snapshot identity

- Reviewed revision: 01591ad412cc958f41a6a999e994402a03598d1f
- Local change identity: e69de29bb2d1d6434b8b29ae775ad8c2e48c5391
- Excluded host folder: kanban/to-do/174-repository-review-of-timewarp-flexbox
- Host checkout (not the reviewed snapshot): /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-flexbox/task-174-repository-review-of-timewarp-flexbox at cdf59eab8a46cba1e44a7162a92008133463b353

Identity and changed paths are the Flow 253 identity and per-path commands, run in the source
checkout with `<sha>` = the reviewed revision and `<host>` = the excluded host folder.

## Changed paths

- none

## Boundaries

Listed in risk order. This is the unit list for the boundary-review phase. Every one of the 493
tracked files is in exactly one row or in **Out of scope**. "Lines" counts all files in the row.

| # | Slug | Paths | Files | Lines |
|---|------|-------|-------|-------|
| 1 | `algorithm` | `source/timewarp-flexbox/algorithm/` (17 files) and its unit tests (18 files, list below) | 35 | 10,243 |
| 2 | `node` | `source/timewarp-flexbox/{node,config,event,debug}/`; `test/timewarp-flexbox-tests/{node,config,event}/` | 22 | 5,867 |
| 3 | `style` | `source/timewarp-flexbox/{style,numeric,enums,analysis}/`, `YGValue.cs`, `global-usings.cs`; `test/timewarp-flexbox-tests/{style,numeric,enums}/`, `YGValueTests.cs` | 21 | 4,935 |
| 4 | `conformance` | `runfiles/port-generated-tests.cs`, `test/timewarp-flexbox-tests/generated/` (26 files), and the hand-ported Yoga tests (12 files, list below) | 39 | 40,908 |
| 5 | `tooling` | Root build files (`Directory.*.props`, `msbuild/`, `nuget.config`, `timewarp-flexbox.slnx`, `BannedSymbols.txt`, `.editorconfig`, `.gitignore`, `.envrc`), `source/Directory.Build.props`, `source/.gitkeep`, the library and test csproj, `test/Directory.Build.props`, `testing-convention.cs`, the test `global-usings.cs`, `.github/`, `.githooks/`, `.tools/`, `.config/`, `.vscode/`, `tools/dev-cli/`, `runfiles/build.cs`, `runfiles/test.cs` | 39 | 2,941 |
| 6 | `consumer` | `samples/`, `tests/` (AOT smoke), `benchmarks/`, `spikes/`, `skills/`, `readme.md`, `agents.md`, `glossary.md`, `license`, `documentation/`, `test/overview.md`, `runfiles/overview.md`, `assets/`, `.opencode/`, `oracle-ci-fix-1-20261207t014853602z.prompt.md` | 54 | 5,024 |

`test/timewarp-flexbox-tests/algorithm/` is split between two rows, by file:

- `algorithm`: `AlignUtils`, `Baseline`, `BoundAxis`, `Cache`, `CalculateLayout`, `FlexBasis`,
  `FlexDistribution`, `FlexLine`, `HadOverflow`, `JustifyContent`, `LayoutHelpers`,
  `MeasureCache`, `MeasureNode`, `PixelGrid`, `Relayout`, `ScaleChange`, `TrailingPosition`,
  `ZeroOutLayoutRecursively` (each `*Tests.cs`).
- `conformance`: `AlignBaseline`, `AspectRatio`, `AutoMinSize`, `BaselineFunc`, `ComputedMargin`,
  `ComputedPadding`, `Edge`, `FlexGap`, `MeasureMode`, `Measure`, `RoundingFunction`,
  `RoundingMeasureFunc` (each `*Tests.cs`).

### Reading notes per boundary

- `algorithm`: read all 17 source files first, then the tests. Neighbour surface: `Node`,
  `LayoutResults`, `CachedMeasurement`, `Style`, `Config`, `YogaEvent`.
- `node`: owns the mutable tree, dirty propagation, cloning, callbacks, and process-wide event
  subscribers. Neighbour surface: `CalculateLayout`, `Style`, `Cache`.
- `style`: owns the packed value storage and the public value types. Neighbour surface: the
  `Node` members that `Style` calls.
- `conformance`: 26 generated files hold most of the lines. Read the converter and
  `IntrinsicSizeMeasure.cs` in full. Then compare generated output with the emitter and sample the
  rest. Report the sampled files as `sampled`.
- `tooling`: the dev CLI also compiles source shipped inside the `TimeWarp.Nuru.DevCli` package.
  That source belongs to `timewarp-nuru` and is out of scope here.
- `consumer`: 54 files is over the 40-file budget. Read in this order: samples, AOT smoke,
  benchmarks, spikes, skill, readme, `agents.md`, the overviews, `documentation/developer/`,
  then `.opencode/` and `assets/`. Record what the budget did not reach as `skipped`. Documents
  are checked for drift only, after the code (Evidence policy).

### Out of scope

| Paths | Files | Why |
|-------|-------|-----|
| `kanban/` | 274 | Task history. It is read through `ganda why` as intent, and is not reviewed. The count includes the host task's own `task.md`, which the snapshot identity excludes. |
| `.agent/workspace/`, `.agents/` | 9 | Dated agent notes from 2025-12. Nothing builds or loads them. |

## Budgets

Limits are kept in `state.md`; this unit left the seeded limits unchanged.

- Six boundary reviews: one reviewer for each boundary, with none left for a second reviewer.
- 40 files per reviewer: every boundary fits except `consumer` (reading order above).
- Two challenge rounds, and three iterations for each debate.
- 24 launcher units per run.

## Constraints on evidence

- Review reads only. No build, restore, test, or audit run. Recorded results are in kanban
  kitchens and CI.
- No Yoga C++ checkout was found on this machine at the two conventional paths looked at
  (`~/worktrees/github.com/facebook/`, `~/repos/github.com/facebook/`). A finding that says the
  port differs from Yoga must cite the upstream file and the revision it was read at.

Status: complete
