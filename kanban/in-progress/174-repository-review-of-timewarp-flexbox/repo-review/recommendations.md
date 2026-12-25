# Recommendations

Written by claude-opus-5-6 / fe9e7abb-5d69-4061-9113-efbaf74b084b, 2026-12-23.
Snapshot: see `scope.md`. Library paths are relative to `source/timewarp-flexbox/`, or are file names in it.
Other paths are from the repository root.

These are proposals. Nothing has been filed or changed. A person picks what to file.

## Result

- 21 candidate tasks cover all 46 open findings: 44 `Accept` and 2 `Revise`.
- **Start with T1.** It corrects sizes that `timewarp-terminal` gets wrong today, and it waits for nothing.
- T2 to T5 fix the other problems that happen today, except the missing Yoga fixes (T8 and T9). None of them
  waits for another task.
- T9 is the largest task. It should be a parent with one child for each step.
- T10 to T18 change the library's structure. T19 to T21 are release and cleanup work.

## Candidate tasks (proposal only)

Tasks are listed so that each one comes after everything it depends on.

| # | Task | Depends on | Findings |
|---|------|------------|----------|
| T1 | Share out free space from the flex basis, whatever the child order | - | RR-x-01, RR-algorithm-01, RR-algorithm-02, RR-algorithm-08 |
| T2 | Run CI on every merge to `master` that is not only kanban | - | RR-tooling-01 |
| T3 | Replace `agents.md` with a correct `AGENTS.md` | - | RR-consumer-02 |
| T4 | Benchmark real layouts through `dev benchmark run` | - | RR-consumer-01, RR-consumer-06 |
| T5 | Delete `runfiles/build.cs`, and let `dev test` run selected tests | - | RR-tooling-03 |
| T6 | Correct the published skill and the readme | - | RR-consumer-03 |
| T7 | Fix two places where the code differs from the Yoga it was ported from | - | RR-algorithm-03, RR-algorithm-04 |
| T8 | Record the Yoga revision, and make the converter work with current Yoga | - | RR-algorithm-05 (part 1), RR-conformance-02, RR-conformance-03 |
| T9 | Port the missing Yoga fixes, one step at a time | T1, T8 | RR-algorithm-05 (part 2) |
| T10 | Use one attach step and one detach step for every tree change | - | RR-node-01, RR-node-02, RR-node-03, RR-conformance-04 |
| T11 | Delete the event system | - | RR-node-05 |
| T12 | Make `Config` unchangeable after construction, and type its callbacks | - | RR-node-04, RR-node-08, RR-node-09 |
| T13 | Call layout directly, and simplify `FlexLine` | T1 | RR-algorithm-06, RR-algorithm-07, RR-algorithm-09 |
| T14 | Record and test the rule for parallel layout | T11, T12, T13 | RR-x-03 |
| T15 | Delete the size keywords that do nothing | T8 | RR-x-02, RR-style-01 |
| T16 | Delete library members that only tests use, or nothing uses | - | RR-style-02, RR-style-05, RR-style-09, RR-node-10 |
| T17 | Store style values directly, and let each type copy and reset itself | T11, T15, T16 | RR-style-03, RR-style-04, RR-style-07, RR-style-08, RR-node-07 |
| T18 | Make layout engine members internal, and check the public API | T10, T11, T12, T15, T16, T17 | RR-node-06 (includes RR-style-06) |
| T19 | Publish the package that CI already tested | T2 | RR-tooling-02 |
| T20 | Delete documentation about a different product | T3, T5 | RR-consumer-04 |
| T21 | Delete unused configuration, tooling code, and leftover files | - | RR-tooling-04, RR-tooling-05, RR-tooling-06, RR-consumer-05, RR-consumer-07 |

```mermaid
flowchart LR
  T1 --> T9
  T8 --> T9
  T1 --> T13
  T11 --> T14
  T12 --> T14
  T13 --> T14
  T8 --> T15
  T11 --> T17
  T15 --> T17
  T16 --> T17
  T10 --> T18
  T11 --> T18
  T12 --> T18
  T15 --> T18
  T16 --> T18
  T17 --> T18
  T2 --> T19
  T3 --> T20
  T5 --> T20
```

T4, T6, T7, and T21 have no edges, so they are not drawn.

## Rules for every task

- **Audit baselines may only shrink.** When a task deletes a file, a suppression, or lines that a baseline in
  `.tools/timewarp/ganda/audit/` counts, lower that entry in the same change.
- **Breaking changes are fine.** The package is a beta. Neither `timewarp-terminal` nor `timewarp-tui` was found
  to use a member these tasks remove.
- **Promise no speed gain** in T11, T13, or T17 unless `dev benchmark run` shows one, which needs T4 first. Each
  task is justified without it.
- **Avoid conflicts.** T1, T7, T9, and T13 edit the same `algorithm/` files, so do not run them at the same time.
  The same goes for T10, T12, T16, T17, and T18, which edit `node/`, `config/`, or `style/`.

## Task details

Each finding's full text is linked from `findings.md`. `synthesis.md` and `disposition.md` correct some of them.

### T1. Share out free space from the flex basis, whatever the child order

- **Change:** port Yoga `b6c58a63` and `73bebc0d` together, because both change the first pass over the items.
  Add the shrink-total guard from `433d4634` and `aa6ede70`. Yoga keeps the old behavior by default behind
  errata. This library's default is no errata, so the fixes can be unconditional.
- **Tests:** port the tests from those commits by hand, without waiting for T8. Add the same children in both
  orders. Delete the distribution tests that use empty lines and the six duplicates that RR-algorithm-08 lists.
  Keep the justify tests that check leading space.
- **Done when:** with grow 1 and basis 0, a 200-wide row with minimums 50 and 0 gives 100 and 100, and an 80-wide
  row with minimums 20 and 4 gives 40 and 40.
- **Follow-up in another repository:** Terminal's column widths change, so its tests need an update when it takes
  this version.

### T2. Run CI on every merge to `master` that is not only kanban

- **Change:** in `.github/workflows/workflow.yml:8-16`, replace the list of paths with
  `paths-ignore: ['kanban/**']`. The release check makes the same exception.
- **Cost:** about two minutes of CI for each merge that changes only documentation.

### T3. Replace `agents.md` with a correct `AGENTS.md`

- **Change:** rename the file, correct it in the same change, and add a `CLAUDE.md` that points to it. Keep it
  short: the rule to follow Yoga's logic and names, the `dev` commands, and the Fixie conventions and test
  filtering from `documentation/developer/standards/testing.md`.
- **Yoga revision:** T8 adds the pointer to it. Link to the recorded value and do not copy it.

### T4. Benchmark real layouts through `dev benchmark run`

- **Change:** measure a first layout (build the tree and calculate) and an update (change a deep child's style,
  then calculate) for each tree. Register them with `DevBenchmarks.AddRepoBenchmarks`.
- **Decision in the task:** keep one benchmark tool. Deleting the BenchmarkDotNet project is the simpler choice.
- **Done when:** the setup fails if a measured layout does not reach a deep leaf's measure function.

### T5. Delete `runfiles/build.cs`, and let `dev test` run selected tests

- **Change:** delete `runfiles/build.cs`, which reports success when the build fails. `dev build` replaces it. Add
  a filter option to `dev test`. Then delete `runfiles/test.cs` and `.config/dotnet-tools.json`.
- **Also:** delete `runfiles/overview.md`, which describes these scripts. It is one of the 24 files in
  RR-consumer-04.
- **Check:** T3 describes how to filter tests. Whichever of T3 and T5 lands second updates that text.

### T6. Correct the published skill and the readme

- **Change:** remove the size keywords from the skill, return 80 when `widthMode` is `Undefined`, and remove
  version numbers and test counts. Remove "no reflection" from the readme. T17 can put it back.
- **Tests:** add the skill's examples to the test project with the same expected values.
- **Check:** `timewarp-software` publishes a copy of the skill. It was not compared.

### T7. Fix two places where the code differs from the Yoga it was ported from

- **Change:** in `LayoutHelpers.cs:92-102`, apply the maximum first and then the minimum. In
  `FlexBasis.cs:331-334`, record the generation when the single-child shortcut sets the basis.
- **Tests:** one with a minimum above the maximum, and one that repeats layout with `WebFlexBasis` on.

### T8. Record the Yoga revision, and make the converter work with current Yoga

- **Record:** Yoga `d0396793b301` (2026-06-30). The converter reproduces all 25 generated files from it, apart from
  the order of two `using` lines. Keep the value in one place beside the converter, and have the converter write
  it into each generated header.
- **Also record** the later Yoga commits that are already ported, such as those in T1. Otherwise the revision
  understates what the port contains.
- **Converter:** translate the `YGErrataNone` and `WebFlexBasis` lines, skip tests that use enum members the port
  lacks, accept any file name, fix the `using` order, and list skipped tests in the header. Add a `--check` option.
- **Output names:** write `*.g.cs`, and delete the 16 pairs of line limits in `.editorconfig` and
  `line-cap-baseline.json`. `IntrinsicSizeMeasure.cs` is hand-written and keeps its name.
- **Done when:** the suite is regenerated at the recorded revision with the same 542 tests, and they pass.

### T9. Port the missing Yoga fixes, one step at a time

- **Shape:** a parent task with one child for each step. Each child moves the recorded revision forward in Yoga's
  commit order, ports every layout fix up to it, regenerates the tests, and ends with a green suite.
- **Known work:** the nine fixes in the RR-algorithm-05 table, and the commits under "Upstream commits behind the
  failures" in the `conformance` file. T1 will already have ported `b6c58a63`.
- **First step:** list Yoga's layout commits since `d0396793b301`. The review did not make a full comparison, so
  there may be more. Choose the steps from that list.
- **Not included:** tasks 148 and 149 already cover `FixFlexBasisFitContent` and automatic minimum size. Grid
  layout is a new feature.
- **Size:** at the review's Yoga revision, `314274dac769`, 114 of 671 converted tests failed. That was one run, so
  count again after T1 and T8.

### T10. Use one attach step and one detach step for every tree change

- **Change:** add one private attach method and one private detach method, and use them in every method that
  changes children. Delete both `ReplaceChild` overloads. Make `RemoveChild(int)` call `RemoveChild(Node)`.
  `ClearChildren` checks the owner of each child.
- **Also:** compute `HasContentsChildren` instead of storing a count. Mark the node dirty when
  `IsReferenceBaseline` changes. Keep an internal raw `SetChildren` for the two persistence tests that need it.
- **Tests:** lay out again after each kind of change, and set `Display.Contents` before and after insertion. In
  `MeasureTests.cs:551,559`, expect `YogaAssertException`.

### T11. Delete the event system

- **Change:** delete `event/Event.cs`, its tests, every publish call, and the two parameters passed through layout
  only for events.
- **Why now:** only tests subscribe, and every publish takes a process-wide lock. If diagnostics are wanted later,
  use a .NET `EventSource` or `ActivitySource`.

### T12. Make `Config` unchangeable after construction, and type its callbacks

- **Change:** use `init` properties, then delete `Version` and the invalidation check where nothing needs them.
  `SetConfig` must still drop a cached layout when the new config changes the result. Use `Node` and `Config` in
  the clone and log callbacks instead of `object`.
- **Tests:** `ScaleChangeTests.cs` and `ConfigTests.cs` change a config after use. They must build a new config and
  call `SetConfig`.

### T13. Call layout directly, and simplify `FlexLine`

- **Change:** delete the two static callbacks and call `CalculateLayoutInternal`. Update the three Design regions
  that ask for the callbacks. Give `FlexLine` one list, and delete its unreachable branch and equality members.
  Delete `ToSizingMode` and the 42 internal null checks. Create the empty cache entry in one place.
- **Order:** finish this before T9 starts, or between two of its steps.

### T14. Record and test the rule for parallel layout

- **Change:** state in the Design region of `CalculateLayout.cs` that separate trees may be laid out in parallel
  and one tree may not. By then the generation counter should be the only shared state.
- **Tests:** lay out many separate trees in parallel and compare them with a serial run.

### T15. Delete the size keywords that do nothing

- **Change:** delete `MaxContent`, `FitContent`, and `Stretch` from `StyleSizeLength`, with their `Unit` members and
  storage code. This also removes the cause of RR-style-01.
- **Converter:** write `Auto` for them. Five tests in `IntrinsicSizeTests` use the keywords, and no expected value
  should change.
- **Record the exception** to following Yoga in the Design region of `StyleSizeLength.cs` and in `AGENTS.md`.
- **If this is declined:** RR-style-01 still needs its small fix, or T17.

### T16. Delete library members that only tests use, or nothing uses

- **Change:** delete `Style` equality, `LayoutResults` equality, `YGValue` and its conversions, `ToCssString`, the
  bit helpers, the unused extension classes, and `FloatOptional.Zero`. Replace `LayoutableChildren<T>` and
  `ILayoutableNode` with a version for `Node` only. Delete the duplicate tests.
- **Leave for T17:** the unused parts of `SmallValueBuffer` and `StyleValueHandle`.
- **Also:** correct the two wrong Design region statements that remain, at `YGEnums.cs:12` and
  `FloatOptional.cs:11`.

### T17. Store style values directly, and let each type copy and reset itself

- **First:** give `StyleLength` and `StyleSizeLength` one rule for equality and formatting. The setters use that
  equality to decide whether a value changed.
- **Then:** store the values directly in `Style`, and delete `SmallValueBuffer`, `StyleValueHandle`,
  `StyleValuePool`, and their tests. Record the choice in the Design region of `Style.cs`.
- **Then:** replace the enum count attribute with constants. Move copy and reset into `Style` and `LayoutResults`.
  Use one helper for the eleven enum setters.
- **Tests:** set every property to a non-default value, then check that the node became dirty and that clone and
  reset are correct.
- **Size:** this may be two pull requests, split before the copy and reset step.

### T18. Make layout engine members internal, and check the public API

- **Change:** make the listed members of `Node`, `LayoutResults`, and `Style` internal, including the 38 layout
  queries on `Style`. `MarkDirtyAndPropagate` stays public, because a node whose measured content changes has no
  other way to ask for a new layout.
- **Keep public:** the computed results that callers read. `timewarp-tui` reads them through `Node.Layout`.
- **Check:** add a public API baseline, so that each new public member is a deliberate choice.
- **Why last:** the baseline then records the smaller API once.

### T19. Publish the package that CI already tested

- **Change:** on a release, use `TagAssertion` and `CiRunPromotion` from `TimeWarp.Nuru.DevCli` to publish the
  package from the merge run. Fail when the API key is missing. Correct the Design region that says this command
  mirrors Terminal.
- **Why after T2:** the release needs a CI run for the merged commit.

### T20. Delete documentation about a different product

- **Change:** delete the 23 files that remain after T5: `documentation/` and the overviews in `benchmarks/`,
  `samples/`, `test/`, and `spikes/`. Add `documentation/.gitkeep`, because `ganda repo audit` requires the folder.
- **Why after T3:** the testing conventions move to `AGENTS.md` first.
- **Not challenged:** the `.gitkeep` step was added in disposition from the audit source.

### T21. Delete unused configuration, tooling code, and leftover files

- **Configuration:** follow the exact delete and keep lists under RR-tooling-05 in `disposition.md`. Remove the
  `TWA002` entry from the suppression baseline in the same change.
- **Release notes:** delete `PackageReleaseNotes`, or point it at the GitHub releases page.
- **`verify-samples`:** delete the parts for sample projects, `{outdir}`, and reading the framework. Keep runfile
  discovery, timeouts, the argument file, and the output check.
- **Leftover files:** `.opencode/agent/`, `.opencode/command/`, `.opencode/themes/`, `spikes/`, the
  `oracle-ci-fix-1` prompt file, and `tests/.gitkeep`. If T21 lands before T20, it also removes
  `spikes/overview.md`.

## Follow-ups in other repositories

The findings suggest these checks to stop repeats. They are not needed for any task above.

| Where | Proposal | Finding |
|-------|----------|---------|
| `ganda repo audit` | The push trigger may skip only `kanban/` | RR-tooling-01 |
| `ganda repo audit` | A root `agents.md` or `claude.md` must use the uppercase name | RR-consumer-02 |
| `ganda repo audit` | Relative links in tracked markdown must resolve | RR-consumer-04 |
| Amuru analyzer | Report a `RunAsync` call whose exit code is discarded | RR-tooling-03 |
| `TimeWarp.Nuru.DevCli` | Own the release steps, so repositories do not keep copies | RR-tooling-02 |
| Shared templates | Ignore `oracle-*.prompt.md`, and stop creating `tools/dev-cli/source/Directory.Build.props` | RR-consumer-07, RR-tooling-05 |

## Limits

- One model raised every finding and also wrote the disposition and this list. A different model, grok-4.7,
  challenged each finding in round 1. Nobody has challenged the grouping into tasks.
- Nothing was built, tested, or audited for this file. New checks, all by reading or searching:
  - The shared types named in T4 and T19 exist in `TimeWarp.Nuru.DevCli` 4.0.0-beta.28.
  - The `Style` setters compare values with the equality that T17 changes.
  - A name search of `timewarp-terminal` and `timewarp-tui` (`7bc3758`) for the main members these tasks remove. It
    covered names, not a build against the changed API.

Status: complete
