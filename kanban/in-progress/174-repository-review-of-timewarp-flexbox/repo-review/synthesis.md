# Synthesis

Written by claude-opus-5-6 / 32b92230-2819-4f77-af7d-1f83ce521180, 2026-12-23, from the six boundary files.
Snapshot: see `scope.md`. Library paths are relative to `source/timewarp-flexbox/`. Other paths are from the
repository root unless another repository is named.

All six boundary reviews and this synthesis used the same model. Agreement between them is not independent
support. The challenge phase needs a different model.

## Result

- The boundary reviews raised 45 findings. Two are merged here and three are new, which leaves 46 open.
- 17 are Violations. Seven of those happen in use today. The other ten need a setup that no org repository has.
- The most important one is new: **RR-x-01**. Items that grow or shrink start from the wrong size, and
  `timewarp-terminal` produces layouts that hit it.
- The main root cause is that the port records no Yoga revision. Known upstream fixes are missing, and nothing
  in the repository shows that.

## Merged

| Merged | Into | Why |
|--------|------|-----|
| RR-conformance-01 | RR-algorithm-05 | Same cause and same fix: record the Yoga revision, then port the missing fixes with their tests |
| RR-style-06 | RR-node-06 | Same cause and same fix: layout engine members are public. Make them internal and add a public API baseline |

After the merges:

- **RR-algorithm-05** is now a Violation: *the port is behind Yoga, and nothing in the repository shows it*. Its
  evidence is the table of nine missing fixes in the `algorithm` file, plus the 114 failing tests and the
  upstream commit list in the `conformance` file.
- **RR-node-06** now covers `Node`, `LayoutResults`, and the 38 layout queries on `Style`
  (`style/Style.cs:279-301,351-601`).

Findings that share a root cause but need different fixes stay separate, so each can be challenged alone.

## New findings

### RR-x-01

**Items grow and shrink from their minimum or maximum size instead of their flex basis**

- **Location:** `algorithm/FlexDistribution.cs:49,152`; `algorithm/FlexLine.cs:129`;
  `algorithm/FlexBasis.cs:353`.
- **Text:** Violation. CSS shares out free space starting from each item's flex basis, then applies the minimum
  and maximum to the result. The port applies the limits first and shares out what is left. An item with a
  minimum gets its minimum plus a full share.
- **Trigger (produced):** two growing items with different minimums, where either minimum is above its basis.
  `timewarp-terminal` at `5af21a3` builds these in two places:
  - `source/timewarp-terminal/widgets/table-widget.widths.cs:311-324`: a growing column that may not shrink gets
    its natural width as the minimum and a smaller basis. The comment there expects an even split when that
    width fits inside the share.
  - `source/timewarp-terminal-layout/layout-engine.cs:235,250-253`: a growing item gets basis 0 and a minimum of
    at least 1. The minimum comes from the widget type or the caller's `MinWidth`.

  Run on the published `2.0.0-beta.5`, whose layout code matches the snapshot except for names. Both items have
  grow 1 and basis 0:

  | Row width | Minimums | Port | CSS |
  |-----------|----------|------|-----|
  | 200 | 50 and 0 | 125, 75 | 100, 100 |
  | 80 | 20 and 4 | 48, 32 | 40, 40 |

  The rows are the reviewer's examples. Terminal itself was not run.
- **Impact:** columns and panels that should be equal are not. The `Config` Design region says the default is full
  W3C conformance (`config/Config.cs:13`).
- **Fix:** port upstream `b6c58a63` (2026-12-01) together with RR-algorithm-01, because it restructures the same
  first pass. Upstream keeps the old behavior by default behind an erratum. This port's default is no errata, so
  the fix can be unconditional. Terminal's column widths will change, so its tests need an update when it takes
  the new version.
- **Recurrence:** the seven tests that commit added, which fail today, and a Terminal test for the even split its
  comment describes.

### RR-x-02

**The public size keywords do almost nothing**

- **Location:** `style/StyleSizeLength.cs:45-51,83-92`; `node/Node.cs:585-601`; `enums/YGEnums.cs:231-235`.
- **Text:** Opportunity. `MaxContent`, `FitContent`, and `Stretch` can be set as a width, height, limit, or flex
  basis. Layout never checks for them. They resolve to "no value", as `Auto` does. The one difference is flex
  basis: a keyword there overrides the `Flex` shorthand, and `Auto` does not (`Node.cs:588`). Yoga main is the
  same outside its new grid layout.
- **Trigger:** `Style.SetDimension(Dimension.Width, StyleSizeLength.FitContent)`. No org consumer sets one. The
  skill recommends them (RR-consumer-03).
- **Impact:** a caller asks for a size mode, gets `Auto`, and sees no error. The keywords also bring storage code
  with two defects, RR-style-01 and RR-style-02.
- **Fix:** delete the three keywords, including their `Unit` members and storage code. That removes the trigger for
  RR-style-01 and RR-style-02 without waiting for RR-style-03. Have the converter write `Auto` for them: five tests
  in `generated/IntrinsicSizeTests.cs` use them. The two that set a flex basis do not set `Flex`, so no expected
  value should change. Add the keywords back if layout supports them.
- **Recurrence:** the compiler rejects a mode that does not exist.
- **For the challenger:** deleting them moves away from Yoga's public API. Constraint C10 covers the names of what
  is ported, not whether everything must be. The alternative is to keep them and document that they have no effect.

### RR-x-03

**Evidence gap: no rule says whether separate trees may be laid out at the same time**

- **Location:** `algorithm/CalculateLayout.cs:26,38-49`; `config/Config.cs:71`; `event/Event.cs:210-211,285`.
- **Text:** Opportunity. The generation counter uses `Interlocked` and the events use a lock, which suggests that
  parallel layout was intended. No Design region or document says so. The only parallel test publishes events; it
  does not lay out trees (`test/timewarp-flexbox-tests/event/EventTests.cs:452`).
- **Trigger:** a server or test run that lays out two trees on two threads. No failure was found by reading. The
  shared state is the counter, the two callbacks (RR-algorithm-06), the default config (RR-node-08), and the event
  subscribers (RR-node-05).
- **Impact:** callers cannot tell whether it is safe, and a change could break it unnoticed.
- **Fix:** do those three findings first. Only the counter is then shared. Record the rule in the Design region of
  `CalculateLayout.cs`: separate trees may run in parallel, and one tree may not.
- **Recurrence:** a test that lays out many separate trees in parallel and compares them with a serial run.

## Corrections to the boundary files

The boundary files are frozen. Where this table differs from one of them, this table applies.

| Finding | Correction | Source |
|---------|------------|--------|
| RR-algorithm-01 | Its three example rows were confirmed by running the code. Port it together with RR-x-01 | `conformance` notes; upstream `b6c58a63` |
| RR-algorithm-02 | Its first example was confirmed the same way | `conformance` notes |
| RR-algorithm-04, 05 | `timewarp-tui` also uses Flexbox and keeps its tree between layouts. It sets only point widths, heights, and padding, so it triggers neither finding | `timewarp-tui` at `7bc3758` |
| RR-conformance-01 | It called every trigger constructed, apart from limits that RR-algorithm-01 covers. The seven failures from `b6c58a63` are RR-x-01, which Terminal does trigger | RR-x-01 |
| RR-conformance-03 | The fix is settled: write generated files as `*.g.cs`. The audit check skips that suffix and ignores other markers. TWA0038 skips it too, according to the `tooling` review | `source-file-line-cap-rules.cs:46` in `timewarp-ganda` |
| RR-consumer-01 | All trees are built in the benchmark setup, so creating nodes is never measured either. The "first layout" case in its fix is required for RR-node-05, RR-style-03, and RR-style-04 | `layout-benchmarks.cs:18-29` |
| RR-consumer-03 | Row 1 says the keywords behave the same as `Auto`. That holds for sizes but not for flex basis. The skill is also published from `timewarp-software` (`public/skills/flexbox/SKILL.md`), so that copy may need the same corrections. It was not compared | RR-x-02 |
| RR-node-06 | `MarkDirtyAndPropagate` stays public even after the benchmarks stop using it. A node whose measured content changes has no other way to ask for a new layout | `node/Node.cs:654` |

## Root causes

Each open finding appears once.

| Root cause | Findings | What removes it |
|------------|----------|-----------------|
| **The port records no Yoga revision,** so missing fixes go unnoticed | RR-algorithm-05, RR-x-01, RR-algorithm-01, RR-algorithm-02, RR-node-01, RR-style-01, RR-conformance-02, RR-conformance-03 | Record the revision, repair the converter, then port fixes with their tests |
| **Porting mistakes:** the code differs from the Yoga revision it was ported from | RR-algorithm-03, RR-algorithm-04 | A test for each |
| **Tree ownership is handled separately in each method** | RR-node-02, RR-node-03 | One attach method and one detach method |
| **Settings are shared and can change after use** | RR-node-04, RR-node-08, RR-x-03 | A `Config` that cannot change after construction |
| **C++ structure that C# does not need** | RR-style-03, RR-algorithm-06, RR-algorithm-07, RR-node-09 | Direct values, direct calls, and typed callbacks |
| **The same fact is written in several places** | RR-node-07, RR-style-04, RR-style-08 | Each type copies and resets its own fields; one setter helper |
| **Code that only tests use, or nothing uses** | RR-node-05, RR-node-10, RR-style-02, RR-style-05, RR-algorithm-09, RR-x-02 | Deletion |
| **Engine members are public** | RR-node-06 | Make them internal, with an API baseline |
| **Value types were ported one at a time** | RR-style-07 | The same equality and formatting rule in each |
| **Tests and benchmarks do not measure what their names say** | RR-consumer-01, RR-consumer-06, RR-algorithm-08, RR-conformance-04 | Real children, real changes, and the shared benchmark command |
| **Build and release steps are copied into each repository** | RR-tooling-01, RR-tooling-02, RR-tooling-03, RR-tooling-04 | Shared steps from `TimeWarp.Nuru.DevCli` |
| **Files left from the project's setup, or facts copied by hand into documents** | RR-consumer-02, RR-consumer-03, RR-consumer-04, RR-consumer-05, RR-consumer-07, RR-style-09, RR-tooling-05, RR-tooling-06 | Deletion, and links instead of copies |

RR-node-03 and RR-style-02 are also upstream fixes the port lacks. They are listed under the cause that their
recommended fix removes.

## Ranking

### Violations that happen today

| Rank | Finding | Effect |
|------|---------|--------|
| 1 | RR-x-01 | Growing items with different minimums get unequal sizes; Terminal builds such rows |
| 2 | RR-algorithm-01 | A row can overflow or stay mostly empty, depending on child order; Terminal builds such rows |
| 3 | RR-algorithm-05 | 114 of 671 current Yoga tests fail, and the suite is green. Most individual triggers are constructed |
| 4 | RR-tooling-01 | Some merges get no CI run on `master`, which can block a release |
| 5 | RR-consumer-01 | Benchmarks mostly measure cached results, so performance claims cannot be checked |
| 6 | RR-consumer-02 | Agents never see this repository's instructions |
| 7 | RR-tooling-03 | A failed build reports success |

### Violations with a constructed trigger

| Rank | Finding | Effect |
|------|---------|--------|
| 8 | RR-algorithm-02 | Item widths in the millions |
| 9 | RR-node-01 | Layout stays stale after `Display.Contents` is set |
| 10 | RR-style-01 | A size keyword is read back as another value |
| 11 | RR-node-02 | Four public methods leave the tree inconsistent |
| 12 | RR-node-03 | `ClearChildren` can damage another tree |
| 13 | RR-algorithm-03 | Children are laid out in less space than their container has |
| 14 | RR-node-04 | A config change can keep an old layout |
| 15 | RR-style-07 | Setting an undefined value causes a needless layout |
| 16 | RR-algorithm-04 | Wrong basis with an experimental feature turned on |
| 17 | RR-style-02 | Two different styles compare as equal; nothing compares styles |

### Opportunities

Ordered by the code or risk each one removes.

| Rank | Findings | Gain |
|------|----------|------|
| 18-19 | RR-conformance-02, RR-conformance-03 | Needed before upstream tests can be taken |
| 20-22 | RR-node-05, RR-style-03, RR-style-05 | Each deletes hundreds of lines or more |
| 23 | RR-node-06 | Engine changes stop being breaking changes |
| 24-25 | RR-consumer-03, RR-consumer-04 | Wrong published guidance, and 3,017 lines about another product |
| 26-27 | RR-tooling-02, RR-algorithm-08 | A safer release, and tests that cover the riskiest code |
| 28-31 | RR-x-02, RR-node-08, RR-node-07, RR-style-04 | Fewer illegal states and less work for each node |
| 32 | RR-consumer-06 | Performance changes can be compared |
| 33-37 | RR-algorithm-06, RR-algorithm-07, RR-node-10, RR-algorithm-09, RR-style-08 | Smaller deletions in the library |
| 38-39 | RR-node-09, RR-x-03 | Typed callbacks, and a recorded threading rule |
| 40-46 | RR-tooling-04, RR-tooling-05, RR-consumer-05, RR-consumer-07, RR-style-09, RR-tooling-06, RR-conformance-04 | Cleanup |

## Order between fixes

The recommendations phase builds the task list. These are the dependencies it needs:

- RR-conformance-03, then RR-conformance-02, then the upstream tests for RR-algorithm-05.
- RR-algorithm-01 and RR-x-01 in one change, with RR-algorithm-02 in the same pass. They do not need to wait for
  the converter, because their tests can be ported by hand.
- RR-consumer-01 before any performance claim is accepted: RR-node-05, RR-style-03, RR-algorithm-07. Deleting the
  events is justified without a speed gain.
- RR-node-08 before RR-node-04, which mostly disappears once `Config` cannot change.
- RR-x-02 or RR-style-03 fixes RR-style-01. If both are rejected, RR-style-01 needs its small fix.
- RR-style-03 before RR-node-07, because copying a style then becomes array copies.
- RR-algorithm-06, RR-node-05, and RR-node-08 before RR-x-03.
- RR-tooling-03 together with the `runfiles/overview.md` part of RR-consumer-04.

## Gaps not raised as findings

`architecture.md` lists four evidence gaps. The Yoga revision is RR-algorithm-05 and threading is RR-x-03. The
other two have no known harm:

- **Direction between the library folders.** The cycles match Yoga's own structure and sit in one assembly.
- **The dev CLI restores a published Flexbox through Terminal.** Nothing found says whether that is intended. A
  sentence in the Design region of `tools/dev-cli/dev.cs` would settle it.

## Method and limits

- Read again in the source: the free-space passes, the layout cache, flex basis resolution, size keywords, events,
  the benchmarks, and the line-length settings.
- Compared the snapshot's library source with tag `v2.0.0-beta.5`. Only parameter and local names differ, so
  results from that package apply to the snapshot.
- One scratch program ran outside the repository, for RR-x-01. No build, test, or audit ran on the repository.
- Findings not named under **Corrections** are carried forward as their reviewer wrote them. They were not checked
  again here.

Status: complete
