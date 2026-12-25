# Disposition

Written by claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281, 2026-12-23.
Snapshot: see `scope.md`. Library paths are relative to `source/timewarp-flexbox/`, or are file names in it.
Other paths are from the repository root unless another repository is named.

## Result

- 46 open findings: 44 `Accept`, 2 `Revise`, 0 `Reject`, 0 `Escalate`. No debate or ballot is needed.
- The two revised findings are **RR-tooling-05** (from round 2) and **RR-consumer-04** (from this session).
- RR-style-06 and RR-conformance-01 are merged, so they have no row. RR-node-06 and RR-algorithm-05 cover them.

## Independence

- This session raised none of these findings and challenged none. It does run on the same model that raised all
  of them, which is not the preferred case. The launcher gave this unit to that model, and the work was not
  handed to another one.
- The independent support for each `Accept` is the round 1 challenge by grok-4.7, a different model.
- Round 2 of RR-tooling-05 was a fresh session on the round 1 challenger's model.
- The correction to RR-consumer-04 is new here, so no challenger has checked it. It rests on the audit source
  cited below.

## Method

- Read cited source again for every finding, but not every cited line. Nothing was built, tested, or audited.
- Checked fixes against rules that `ganda repo audit` enforces, read in `timewarp-ganda` at `8cc46e5e8`. That is
  how the problem in RR-consumer-04 was found.
- The source checkout is now at `cdf59ea`. The only change since the reviewed revision is this review's own
  `task.md`.
- "Trigger stays constructed" means that no org repository was found with that setup.

## Verdicts

| ID | Verdict | Challenge | Rationale | Written by |
|----|---------|-----------|-----------|------------|
| RR-algorithm-01 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-algorithm-01) | `FlexDistribution.cs:63-66,80-82,93-95,109` divides by totals that the same loop reduces, and `RemainingFreeSpace` changes only after the loop. Terminal builds such rows. Accepted as corrected in synthesis: fix it in one change with RR-x-01. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-algorithm-02 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-algorithm-02) | `FlexDistribution.cs:171-182` guards the division with `== 0` only, so a tiny leftover total becomes the divisor. The trigger stays constructed. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-algorithm-03 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-algorithm-03) | `LayoutHelpers.cs:92-102` applies the minimum and then the maximum. `BoundAxis.cs:55-63` raises a size below the minimum even when the maximum is lower. With minimum 100, maximum 50, and 40 available, the node gets 100 and its children get 50. The trigger stays constructed. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-algorithm-04 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-algorithm-04) | `FlexBasis.cs:331-334` sets the basis to 0 and does not record the generation that lines 89-91 read. It matters only with `WebFlexBasis` on. The trigger stays constructed. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-algorithm-05 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-algorithm-05) | No Purpose region names a Yoga revision, and the layout cache key at `CalculateLayout.cs:215-218` has no owner size. The challenger confirmed three rows of the missing-fix table. The count of 114 failures comes from one run by the `conformance` reviewer, and nobody has repeated it. The fix does not depend on the exact number. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-algorithm-06 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-algorithm-06) | The callbacks are set at `CalculateLayout.cs:38-44`, and `FlexDistribution.cs:297` skips layout silently when one is missing. The Design regions behind constraint C6 ask for the callbacks only to avoid a circular dependency, which C# allows inside one assembly. Update those regions in the same change. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-algorithm-07 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-algorithm-07) | `FlexLine.cs:60` allocates a wrapper on each read, and lines 203-206 copy the list. The `goto Finalize` at 163-169 cannot run, because `ProcessChild` returns false only when the line already has an item. That this affects speed is still a hypothesis. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-algorithm-08 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-algorithm-08) | `FlexDistributionTests.cs` and `JustifyContentTests.cs` contain no `InsertChild` or `AddItemInFlow` call. Keep the justify tests that check leading space, as the finding says. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-algorithm-09 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-algorithm-09) | `ToSizingMode` has no caller. The folder has 43 `ThrowIfNull` calls, one of them at the public entry. `CalculateLayout.cs:152-160` writes the empty cache entry by hand. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-node-01 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-node-01) | `Style.cs:181-192` changes `Display` without updating the stored count, and `LayoutHelpers.cs:128-131` returns early when the count is zero. Compute the value instead of storing it. The trigger stays constructed. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-node-02 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-node-02) | `Node.cs:325-338,398-438,495-503` change the child list without the owner and dirty steps, and `IsReferenceBaseline` at 157 is a plain property. The trigger stays constructed. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-node-03 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-node-03) | `Node.cs:512-524` tests only `ChildrenInternal[0].Owner` and then resets every child. The trigger stays constructed. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-node-04 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-node-04) | `Config.cs:85` does not change `Version`, and `Node.cs:303-306` stamps the new version without checking the old one. If RR-node-08 makes `Config` immutable, most of this goes away. The trigger stays constructed. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-node-05 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-node-05) | `Event.Publish` takes a process-wide lock before it knows whether anyone listens, and only tests subscribe. Deletion is justified without a speed gain, which has not been measured. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-node-06 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-node-06) | `Node.cs:286-394` and `LayoutResults.cs:21-32` expose layout engine setters. Accepted with the merged `Style` queries from RR-style-06, and with the synthesis correction that `MarkDirtyAndPropagate` stays public. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-node-07 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-node-07) | `Node.cs:808-952` lists the fields of `Style` and `LayoutResults` by hand in four methods. No field is missing today. Do RR-style-03 first, because it shortens this work. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-node-08 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-node-08) | `Config.cs:71` is one shared instance with public setters. Terminal sets its config in an object initializer, so `init` properties do not break it. `ScaleChangeTests.cs` and `ConfigTests.cs` change a config after use, so they must build a new config and call `SetConfig`. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-node-09 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-node-09) | `Config.cs:21` and `log.cs:13` use `object` for types in the same assembly. `Node.cs:721,746` turns a wrong return type into null and uses the default clone. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-node-10 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-node-10) | `LayoutResults.cs:105-188` compares with a tolerance but hashes exact values, and layout never compares results. `LayoutableChildren<T>` is used with `Node` only. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-style-01 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-style-01) | `StyleValuePool.cs:200-213` writes the keyword into the slot, but `StyleValueHandle.cs:89-92` compares the slot number. RR-x-02 or RR-style-03 removes the cause, so a separate fix is needed only if neither is done. The trigger stays constructed. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-style-02 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-style-02) | `GetLength` (`StyleValuePool.cs:91-115`) reads a keyword as a percentage, and `Style` equality uses it for sizes. Nothing outside the tests compares styles, so delete the equality members. The trigger stays constructed. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-style-03 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-style-03) | The three storage files have 558 lines, and RR-style-01 is a defect in their encoding. The case for deletion is less code. The memory and speed figures are estimates until RR-consumer-01 is fixed. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-style-04 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-style-04) | `YGEnums.cs:24` says `Align` has 10 members, and the enum has 9. `OrdinalCount` at 266-272 reads the attribute by reflection on every call. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-style-05 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-style-05) | A search finds no use of `FloatOptional.Zero`, `UndefinedStyleValueHandle`, or the two extension classes outside their own files, and `ToCssString` is called only from tests. `YGValue` is public, but no org caller was found. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-style-07 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-style-07) | `StyleLength.cs:90-93` compares the unused number, so `default` does not equal `Undefined`. Lines 112-123 format with the current culture, unlike `FloatOptional.cs:84`. The `YGValue` part goes away with RR-style-05. The trigger stays constructed. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-style-08 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-style-08) | The enum setters in `Style.cs:60-205` repeat one block. `StoreNumber`, `StoreLength`, and `StoreSize` at 320-345 already show the helper shape. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-style-09 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-style-09) | `Errata.Classic` is 2147483646, which leaves out `StretchFlexBasis`, not `None`. The parameterless constructor statement in `FloatOptional.cs:11` is out of date. The `ToCssString` row goes away with RR-style-05. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-conformance-02 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-conformance-02) | `port-generated-tests.cs:53,94-95,340-363` fixes the file name pattern, writes the `using` lines in the wrong order, and does not check enum members. The effects on Yoga main come from one run by the reviewer. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-conformance-03 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-conformance-03) | Accepted as corrected in synthesis: write converter output as `*.g.cs`. The audit rule skips that suffix (`source-file-line-cap-rules.cs`), and `.gitignore` does not match it. The converted files use no nullable annotations, so being treated as generated code adds no warning there. `IntrinsicSizeMeasure.cs` is hand-written and keeps its name. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-conformance-04 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-conformance-04) | `MeasureTests.cs:551,559` use `Should.Throw<Exception>`. `YogaAssertException` is the exception thrown. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-tooling-01 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-tooling-01) | `workflow.yml:8-16` leaves out files that the package or build uses, and a run list for `f978a5b` is still empty. The release guard exempts only `kanban/`, so `paths-ignore: ['kanban/**']` matches it. The `workflow-file` audit check allows a push filter. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-tooling-02 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-tooling-02) | `workflow-command.cs` pushes the package before the command returns, and the AOT smoke test is a later step at `workflow.yml:94-101`. An empty key skips the push and still prints success. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-tooling-03 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-tooling-03) | `runfiles/build.cs:21-25` discards the exit code and always prints success. Delete the file, because `dev build` does the job. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-tooling-04 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-tooling-04) | The two files have 525 lines and serve one runfile sample. No sample project exists, the argument file does not use `{outdir}`, and the framework the code reads is the shared default. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-tooling-05 | Revise | [Round 2: Revise](challenge/round-2/grok-01a2a2f5-a6a3-70e1-8009-15010bb0d7d5.md#RR-tooling-05) | Round 2 verdict, recorded as written. See [RR-tooling-05](#rr-tooling-05) below. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-tooling-06 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-tooling-06) | `source/Directory.Build.props:8-9` packs version `2.0.0-beta.6` with notes about `2.0.0-beta.2`. No audit check needs the property. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-consumer-01 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-consumer-01) | `layout-benchmarks.cs:31-64` marks only the root as changed, and `Node.cs:654-662` marks parents, not children. Accepted with the synthesis correction that a first-layout case is required. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-consumer-02 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-consumer-02) | The repository has `agents.md` and no `AGENTS.md` or `CLAUDE.md`, and its content is out of date. The `kebab-path-names` audit check allows `AGENTS.md`. Rename and correct it in the same change. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-consumer-03 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-consumer-03) | The skill offers the size keywords, returns `Math.Min(80, width)` for an undefined width, and installs beta.2. The readme says "no reflection". Accepted with the synthesis corrections. The fix edits documents only. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-consumer-04 | Revise | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-consumer-04) | The finding holds, but its fix fails an audit check. See [RR-consumer-04](#rr-consumer-04) below. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-consumer-05 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-consumer-05) | `.opencode/agent/kanban.md:62-77` tells the agent to pick task numbers by hand and move tasks with `mv`. `ganda kanban` now owns both. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-consumer-06 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-consumer-06) | `program.cs:9` takes no arguments, and `tools/` registers no benchmark. Do RR-consumer-01 first. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-consumer-07 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-consumer-07) | `test-shrink.cs` uses `FlexLayoutEngine` and `FlexValue`, which do not exist. `tests/` has other content, so removing its `.gitkeep` does not fail the `directory-structure` audit check. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-x-01 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-x-01) | `FlexDistribution.cs:49,152` and `FlexLine.cs:129` start from the limited basis. A comment in Terminal's `table-widget.widths.cs:315-317` expects an even split that this breaks. The four example rows were run once by the synthesis session, and the challenger derived the first from the code. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-x-02 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-x-02) | `StyleSizeLength.cs:83-92` resolves all three keywords to undefined. Constraint C10 covers names, not which members must exist, and the challenger agreed. `agents.md:10` says not to skip anything from Yoga. That is a document, not an intent source, so record this exception in the Design region of `StyleSizeLength.cs` and in the rewritten `AGENTS.md`. Backlog task 148 concerns an experimental feature, not these keywords. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |
| RR-x-03 | Accept | [Round 1: Uphold](challenge/round-1/grok-01a2a2ed-b560-70c0-9db1-3b51efbb8641.md#RR-x-03) | Evidence gap. `CalculateLayout.cs:26,38-49` holds process-wide state, and no Design region states a threading rule. Do RR-algorithm-06, RR-node-05, and RR-node-08 first. | claude-opus-5-6 / c674c0a8-02a9-4c92-9267-cae0c930c281 (raiser's model) |

## Revised findings

This is the text that recommendations use.

### RR-tooling-05

**Delete configuration that nothing reads**

Recorded from [round 2](challenge/round-2/grok-01a2a2f5-a6a3-70e1-8009-15010bb0d7d5.md#RR-tooling-05) as written. That file gives the reason for each row.

- **Delete:**
  - `tools/dev-cli/source/Directory.Build.props`
  - `msbuild/repository.props:4,6,8-11`: `RepositoryName`, `SolutionFile`, `TestsDirectory`, `SamplesDirectory`,
    `BenchmarksDirectory`, `RunfilesDirectory`
  - `.editorconfig:64-66,127,149`, `.editorconfig:416-418`, and `.editorconfig:420-421`
  - The `TWA002` entry for `.editorconfig` in `.tools/timewarp/ganda/audit/suppression-baseline.json`, in the same
    change
  - `.tools/timewarp/dev-cli/dev.jsonc:4`
  - `source/.gitkeep`
  - `test/timewarp-flexbox-tests/timewarp-flexbox-tests.csproj:3-6`
  - `source/Directory.Build.props:19`
- **Keep:** `RepositoryRoot`, `SourceDirectory`, `ArtifactsDirectory`, and `PackagesDirectory` in
  `msbuild/repository.props`; `PackageOutputPath` in the root `Directory.Build.props:10`; and
  `.editorconfig:150-161`.
- **Do not** rename the `TWA002` key to `TW0002`, and do not add `:warning` to line 157 as part of this cleanup.

One fact from this session, which does not change the verdict: `ganda repo audit` looks up the four directory
names in `repository.props` when it checks `#:project` lines (`audit-context.cs:157-175`). It skips a name that is
not defined, and no `#:project` line here points into those folders.

### RR-consumer-04

**Documentation drift: most of the documentation describes a different product**

- **Unchanged:** the location, trigger, and impact. The 24 files have 3,017 lines, and the challenger confirmed the
  drift: "The documents disagree with the code. The fix is to edit the documents."
- **What was wrong:** the fix deletes every file in `documentation/`, so Git no longer has that folder. The
  `directory-structure` audit check requires it and fails with an error (`RequiredDirectories` in
  `audit-check-constants.cs:28`, read by `directory-structure-check.cs`).
- **Corrected fix:**
  1. Move the Fixie conventions and test filtering from `standards/testing.md` into the agent instructions
     (RR-consumer-02).
  2. Delete the 24 files.
  3. Add `documentation/.gitkeep`, which is what `ganda repo audit --fix` creates.
- **Recurrence:** unchanged, a proposed audit check that relative links in tracked markdown resolve.

## Notes for recommendations

- The order between fixes in `synthesis.md` stands. Nothing here changes it.
- Some deletions remove files or suppressions that are counted in the audit baselines, for example
  `runfiles/build.cs`, `SmallValueBuffer.cs`, and `LayoutResultsTests.cs`. The baselines may only shrink, so lower
  those entries in the same change.
- RR-x-01 and RR-algorithm-01 change the sizes Terminal gets. Its tests need an update when it takes that version.
- Performance claims in RR-algorithm-07, RR-node-05, and RR-style-03 stay hypotheses until RR-consumer-01 is
  fixed. Their tasks should not promise a speed gain.

Status: complete
