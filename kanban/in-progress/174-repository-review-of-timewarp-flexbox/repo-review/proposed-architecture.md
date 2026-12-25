# Proposed architecture

Written by claude-opus-5-6 / fe9e7abb-5d69-4061-9113-efbaf74b084b, 2026-12-23.
Snapshot: see `scope.md`. `architecture.md` has the observed diagrams. Task numbers refer to `recommendations.md`.

## Summary

- **Projects:** the spike and the build and test scripts are deleted. Every remaining project still points at the
  library, and the library still has no runtime dependency.
- **Library folders:** `event` and `YGValue` are deleted, which removes 7 of the 27 folder edges. One edge is
  added, so 21 remain.
- **Folder cycles stay.** They match Yoga's structure and sit in one assembly, and no finding asks to break them.
- **Inside `algorithm`:** the static callbacks become direct calls.
- **Shared state:** only the layout generation counter is left.

## Proposed: projects and packages

```mermaid
flowchart LR
  subgraph repo[This repository]
    lib[TimeWarp.Flexbox library]
    tests[timewarp-flexbox-tests]
    bench[layout benchmarks]
    smoke[AOT smoke]
    demo[layout-demo runfile]
    dev[dev CLI runfile]
  end
  subgraph org[TimeWarp packages]
    nuru[Nuru and Nuru.DevCli]
    amuru[Amuru and Amuru.Tools]
    terminal[Terminal]
    fixie[Fixie]
    buildtime[Build.Tasks and SourceGenerators]
    published[Flexbox from nuget.org]
  end
  tests --> lib
  lib -.->|internals visible| tests
  bench --> lib
  smoke --> lib
  demo --> lib
  tests --> fixie
  dev --> nuru
  dev --> amuru
  dev --> terminal
  lib -.->|build only| buildtime
  nuru --> terminal
  nuru --> amuru
  amuru --> terminal
  terminal --> published
```

| Change | Task |
|--------|------|
| `test-shrink` spike removed (E6) | T21 |
| `runfiles/build.cs` and `runfiles/test.cs` removed (E11) | T5 |
| Benchmarks run through `dev benchmark run`. Where their code lives is decided in the task | T4 |

The converter, `runfiles/port-generated-tests.cs`, stays. It references no TimeWarp package in the observed
diagram, so it is not drawn.

## Proposed: inside the library

```mermaid
flowchart TD
  algorithm --> node
  algorithm --> style
  algorithm --> config
  algorithm --> debug
  algorithm --> numeric
  algorithm --> enums
  node --> algorithm
  node --> style
  node --> config
  node --> debug
  node --> numeric
  node --> enums
  style --> node
  style --> numeric
  style --> enums
  config --> debug
  config --> enums
  config -->|new| node
  debug --> node
  debug --> config
  debug --> enums
```

| Edges | Change | Task |
|-------|--------|------|
| `algorithm` to `event`, `node` to `event`, `event` to `config`, `event` to `enums` | removed | T11 |
| `style` to `YGValue`, `YGValue` to `enums`, `YGValue` to `numeric` | removed | T16 |
| `config` to `node` | added, because the clone callback names `Node` instead of `object` | T12 |

The new edge adds a direct cycle between `config` and `node`. They already form a cycle through `debug`. Naming the
type turns a silent wrong clone into a compile error, which is worth the edge.

## Proposed: layout calls and shared state

| Today | Proposed | Task |
|-------|----------|------|
| `FlexBasis`, `AbsoluteLayout`, and `FlexDistribution` re-enter layout through static callbacks | They call `CalculateLayout.CalculateLayoutInternal` | T13 |
| `Config.Default` can be changed by anyone | `Config` cannot change after construction | T12 |
| Each publish takes a process-wide lock | No event system | T11 |
| `Style` values are packed through three storage types | `Style` holds the values | T17 |
| `Node` copies and resets the fields of `Style` and `LayoutResults` | Each type does its own | T17 |
| Layout engine members are public | They are internal, with a public API baseline | T18 |

## Intended constraints after the change

| Rule | Change | Machine check |
|------|--------|---------------|
| C6: `AbsoluteLayout` and `FlexBasis` do not depend on `CalculateLayout` | Withdrawn by T13. Its only reason was a circular dependency, which C# allows inside one assembly | none needed |
| C8: port files and generated tests do not grow past a recorded length | Generated tests are no longer covered once they are `*.g.cs` (T8) | existing, for the other files |
| C9: generated tests change only by running the converter | Unchanged | proposed: the converter's `--check` option (T8) |
| C10: public names keep the Yoga names | Unchanged. T15 records that the three size keywords are left out on purpose | partly existing |
| New: the port and its generated tests name one Yoga revision | T8 | proposed: the same `--check` option |
| New: separate trees may be laid out in parallel, and one tree may not | T14 | proposed: a parallel layout test |
| New: each public member is a deliberate choice | T18 | proposed: a public API baseline |

C1 to C5, C7, and C11 do not change.

## Still open

- **Direction between the library folders.** No rule exists and no harm was found.
- **Whether the dev CLI may depend on a published Flexbox.** A sentence in the Design region of
  `tools/dev-cli/dev.cs` would settle it.

Status: complete
