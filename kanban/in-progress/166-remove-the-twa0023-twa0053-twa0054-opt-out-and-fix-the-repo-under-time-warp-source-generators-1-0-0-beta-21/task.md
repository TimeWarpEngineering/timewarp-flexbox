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

## Checklist

- [ ] The three `dotnet_diagnostic.TWA00xx.severity = none` lines that name this task are gone from `.editorconfig`
- [ ] The `TWA0023`, `TWA0053` and `TWA0054` entries under `.editorconfig` in `.timewarp/suppression-baseline.json` are gone (task 165 added them by hand)
- [ ] The build is clean under TWA0023, TWA0053 and TWA0054 at their default severity
- [ ] The CS1591 choice for shipped projects is made and recorded in `## Results`
- [ ] No public API name changes in a shipped package, or each one is listed in `## Results`
- [ ] `ganda nuget outdated` reports no outdated package
- [ ] Build and tests pass on the updated packages
- [ ] `ganda repo audit` passes

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven
- Spec: 66f00046-912a-409c-82d5-a0d99e037a1e (2026-12-09), package updates added at Steven's request
