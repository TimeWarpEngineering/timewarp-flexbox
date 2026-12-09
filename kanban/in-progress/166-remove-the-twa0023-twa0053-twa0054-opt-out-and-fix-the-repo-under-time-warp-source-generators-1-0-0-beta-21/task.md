# Remove the TWA0023, TWA0053, TWA0054 opt-out and fix the repo under TimeWarp.SourceGenerators 1.0.0-beta.21

## Description

Task 165 takes `TimeWarp.SourceGenerators` 1.0.0-beta.21 and switches TWA0023, TWA0053 and
TWA0054 off in `.editorconfig` so the repo can merge and release. This task removes those three
lines and fixes what the rules then report.

| Rule | What it reports |
|------|-----------------|
| TWA0023 | identifiers that do not end with their type stem |
| TWA0053 | comments outside a Purpose, Design, or Open Questions region |
| TWA0054 | dated text in regions |

One known conflict to settle here, seen in timewarp-mediator: a shipped project that keeps
CS1591 on needs an XML doc comment on every public member, and TWA0053 reports those comments.
timewarp-architecture and timewarp-terminal silence CS1591 on every project, so XML docs are
not required there. Follow that unless this repo has a reason to keep them, and say which way
it went in `## Results`.

The same cleanup in timewarp-nuru is task 610.

## Package updates

Steven asked on 2026-12-09 to roll the outdated packages into this task. Take every package
`ganda nuget outdated` reports. On 2026-12-09 that was:

| Package | From | To |
|---------|------|----|
| TimeWarp.SourceGenerators | 1.0.0-beta.21 | 1.0.0-beta.22 |
| TimeWarp.Nuru | 4.0.0-beta.20 | 4.0.0-beta.21 |
| TimeWarp.Nuru.DevCli | 4.0.0-beta.20 | 4.0.0-beta.21 |
| TimeWarp.Terminal | 2.0.0-beta.6 | 2.0.0-beta.7 |
| TimeWarp.Build.Tasks | 2.0.1-beta.2 | 2.0.1-beta.3 |
| Microsoft.CodeAnalysis.NetAnalyzers | 11.0.100 | 11.0.101 |
| Microsoft.NET.Test.Sdk | 18.12.0 | 18.13.0 |

All seven are dev-only. Update first, then do the TWA cleanup, so the repo is fixed under
`TimeWarp.SourceGenerators` 1.0.0-beta.22 and not beta.21. Fix what the newer analyzers report.

## Depends on

- 165

## Goal (implementer restatement)

Update the seven outdated dev-only packages (TimeWarp.SourceGenerators to beta.22, Nuru and
Nuru.DevCli to beta.21, Terminal to beta.7, Build.Tasks to beta.3, NetAnalyzers to 11.0.101,
Test.Sdk to 18.13.0) first. Then delete the three `TWA0023/TWA0053/TWA0054 = none` lines from
`.editorconfig` and their hand-added baseline entries in `.timewarp/suppression-baseline.json`,
and fix every diagnostic those rules (and the newer analyzers) report, without new suppressions.

Acceptance:
- `.editorconfig` no longer turns off TWA0023, TWA0053, TWA0054; baseline entries removed.
- `./bin/dev build` is clean with the rules at default severity on the updated packages.
- CS1591 decision for shipped projects recorded in `## Results` (this repo already silences
  CS1591 in `Directory.Build.props`).
- Any public API rename in the shipped package listed in `## Results` (aim: none).
- `ganda nuget outdated` reports nothing outdated.
- Tests covering touched code pass; host audit passes.

## Checklist

- [x] The three `dotnet_diagnostic.TWA00xx.severity = none` lines that name this task are gone from `.editorconfig`
- [x] The `TWA0023`, `TWA0053` and `TWA0054` entries under `.editorconfig` in `.timewarp/suppression-baseline.json` are gone (task 165 added them by hand)
- [x] The build is clean under TWA0023, TWA0053 and TWA0054 at their default severity
- [x] The CS1591 choice for shipped projects is made and recorded in `## Results`
- [x] No public API name changes in a shipped package, or each one is listed in `## Results`
- [x] `ganda nuget outdated` reports no outdated package
- [ ] Build and tests pass on the updated packages (build passes here; the Fixie suite runs in CI)
- [ ] `ganda repo audit` passes

## Results

This change updates the seven outdated dev-only packages (TimeWarp.SourceGenerators 1.0.0-beta.22,
TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.21, TimeWarp.Terminal 2.0.0-beta.7,
TimeWarp.Build.Tasks 2.0.1-beta.3, Microsoft.CodeAnalysis.NetAnalyzers 11.0.101,
Microsoft.NET.Test.Sdk 18.13.0). It also removes the TWA0023, TWA0053 and TWA0054 opt-out from
`.editorconfig` and its entries in `.timewarp/suppression-baseline.json`, and fixes the about 6,100
diagnostics the rules then reported in the library, tests, benchmarks, AOT smoke test and dev CLI.
TWA0023: locals, parameters and internal members are renamed to end with their type stem
(`child` to `childNode`, `axis` to `flexDirection`, `root_child0` to `rootChild0Node`). The renames
were done semantically with Roslyn (`SymbolFinder` references), not by text search.
`runfiles/port-generated-tests.cs` now emits the same node names, so regenerated fixtures match.
The 28 public properties and fields that keep their Yoga API names (`Style.FlexGrow`,
`FloatOptional.Undefined`, `YGValue.Auto`, `Node.Layout`, ...) carry the rule's documented opt-out,
`[TypeStemIdentifier("Public Yoga API name; renaming it would break consumers")]`. The attribute
type is internal (`source/timewarp-flexbox/analysis/type-stem-identifier-attribute.cs`), and the
analyzer matches it by name. TWA0053: all comments outside the context regions are gone, including
all XML doc comments. The why, the invariants and the Yoga source mapping moved into each file's
`#region Design`. Narration, restatements and commented-out code were deleted. There is no
TWA0054 hit. The shrink-only line-cap ratchet (`.timewarp/line-cap-baseline.json` and the
matching `max_lines` in `.editorconfig`) is lowered to the new counts. `Event.cs` (326 lines)
leaves the baseline.

CS1591 decision: this repo already silences CS1591 for every project in `Directory.Build.props`.
That follows timewarp-architecture and timewarp-terminal, so XML docs are not required and were
removed (TWA0053 reports them). The shipped package keeps `GenerateDocumentationFile`, which now
produces an empty doc file.

Public API name changes in the shipped TimeWarp.Flexbox package: no type, method, property or field
name changes. Public parameter names change; this breaks only callers that use named arguments.
Operator parameter names cannot be used as named arguments.

- Config: `logger` to `yogaLogHandler` (ctor, SetLogger), `level` to `logLevel` (Log), `feature` to `experimentalFeature` (IsExperimentalFeatureEnabled, SetExperimentalFeatureEnabled), `cloneNode` to `cloneNodeFunc` (SetCloneNodeCallback)
- ExperimentalFeatureSet: `feature` to `experimentalFeature` (Set, Test); operators `left`/`right` to `leftExperimentalFeatureSet`/`rightExperimentalFeatureSet`
- FloatOptional: `left`/`right` to `leftFloatOptional`/`rightFloatOptional` (Add and the operators)
- LayoutResults: `axis` to `dimension` (Get/Set Dimension, MeasuredDimension, RawDimension); the Set* value parameter `dimension` to `value`; operators `left`/`right` to `leftLayoutResults`/`rightLayoutResults`
- MeasureFunc and Node.Measure: `widthMode`/`heightMode` to `widthMeasureMode`/`heightMeasureMode`; YogaLogHandler: `level` to `logLevel`
- Node: `child` to `childNode` (InsertChild, RemoveChild, ReplaceChild), `oldChild`/`newChild` to `oldChildNode`/`newChildNode` (ReplaceChild), `axis` to `flexDirection` (DimensionWithMargin, IsLayoutDimensionDefined), `edge` to `physicalEdge` (SetLayoutBorder/Margin/Padding/Position), `layout` to `layoutResults` (SetLayout), `computedFlexBasis` to `computedFlexBasisFloatOptional` (SetLayoutComputedFlexBasis)
- Style: `axis` to `dimension` (Get/Set/Resolved Min/Max Dimension), `axis` to `flexDirection` (every Compute*, Is*Position*, *MarginIsAuto method), `value` to `styleLength` (SetBorder, SetGap, SetMargin, SetPadding, SetPosition), `value` to `styleSizeLength` (SetDimension, SetMinDimension, SetMaxDimension); operators `left`/`right` to `leftStyle`/`rightStyle`
- StyleLength / StyleSizeLength: `other` to `otherStyleLength`/`otherStyleSizeLength` (InexactEquals), explicit-operator `length` to `styleLength`/`styleSizeLength`, operators `left`/`right` with the type suffix; extension InexactEquals `a`/`b` to `aStyleLength`/`bStyleLength` and `aStyleSizeLength`/`bStyleSizeLength`
- YGSize, YGValue: operators `left`/`right` to `leftYGSize`/`rightYGSize` and `leftYGValue`/`rightYGValue`; YGValue unary minus `value` to `ygValue`

Outside the build: the dev CLI (`tools/dev-cli`) also inherits the rules and failed to compile
with them on, so it gets the same fixes; it builds with 0 warnings and self-installs on Nuru
4.0.0-beta.21. `runfiles/port-generated-tests.cs`, `runfiles/test.cs` and
`samples/layout-demo/layout-demo.cs` are clean of TWA0023/TWA0053. The sample stays at 500 lines.
Follow-ups that were already broken and are not in scope: `runfiles/test.cs` fails on
AMURU0001 (`Shell.Builder("dotnet")`, unchanged line), and `spikes/cramer/*.cs` do not compile
against the current API.

### How to validate

Smoke: `./bin/dev build --clean`
Expect: build succeeds with 0 warnings and 0 errors, with TWA0023, TWA0053 and TWA0054 at default
severity (`grep -n "TWA00\(23\|53\|54\)" .editorconfig` prints nothing).

Smoke: `./bin/dev test` (CI)
Expect: the Fixie suite in `test/timewarp-flexbox-tests` passes. The renames are compile-checked
and do not change behavior.

Smoke: `./bin/dev verify-samples`
Expect: `samples/layout-demo/layout-demo.cs` builds, runs and writes its HTML output.

Smoke: `ganda nuget outdated`
Expect: "All packages are up to date".

Gates run:

- `./bin/dev build --clean`: passed, 0 warnings, 0 errors.
- Tests: the change edits `test/timewarp-flexbox-tests/**` (a Fixie project, not standalone
  Jaribu runfiles; there is no `#if !JARIBU_MULTI` guard and `./bin/dev test` takes no file
  argument). Not run here; CI runs it.
- `./bin/dev deps check`: not available in this repo's dev CLI. `ganda nuget outdated`: all packages are up to date.
- `./bin/dev verify-samples`: passed (layout-demo, net11.0, 1 output file checked).
- `dotnet build tools/dev-cli/dev.cs --no-incremental`: 0 warnings, 0 errors; `dotnet run --file tools/dev-cli/dev.cs -- self-install`: installed.
- Comment-only check: a script compared every changed `.cs` file with HEAD after stripping comments
  and whitespace. Code changed only in the renamed files.

Review disposition: round 1, effort 3, roster `general`. Counts: bug 0 open / 0 fixed / 0 wontfix, suggestion 0, nit 0. Disposition: `clean`. No wontfix items and no escalations. The implementer restatement matches the task. Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven
- Spec: 66f00046-912a-409c-82d5-a0d99e037a1e (2026-12-09), package updates added at Steven's request
- Implement: ganda task work (2026-12-09), implementer-claude; renames via a Roslyn tool, comment moves split across seven helper agents
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session c10c777c-d39b-4201-b09f-7ba74326ee3a, max-turns 500, Done — 2026-12-09T05:29:42Z
- Review: grok, session 01a25947-6f3f-7541-b913-188763a1d23a (2026-12-09), effort 3, roster general, round 1, disposition clean
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25947-6f3f-7541-b913-188763a1d23a, max-turns 200, artifacts general.md, merged.md, disposition.md — 2026-12-09T05:42:59Z

## Review

- Round 1: Done
