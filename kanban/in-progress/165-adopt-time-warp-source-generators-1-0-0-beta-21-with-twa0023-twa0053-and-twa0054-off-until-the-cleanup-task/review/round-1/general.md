# Round 1 — general
**Date:** 2026-12-07
**Scope reviewed:** branch `task/165-adopt-time-warp-source-generators-1-0-0-beta-21` vs `master` (196 lines), checked against the original task and `## Goal (implementer restatement)`.

## Summary

The pin move and the opt-out match the task. `Directory.Packages.props` pins `TimeWarp.SourceGenerators` at 1.0.0-beta.21. The `[*.cs]` section of `.editorconfig` (the section that starts at line 37 and runs to `[ganda.audit]`) contains the prescribed three `severity = none` lines, one per rule, each naming task 166. No older line sets those severities. Source edits are the six TW0007 file-level usings the Results describe: `BitArray` still resolves through `global using System.Collections`, `CultureInfo.InvariantCulture` through `global using System.Globalization`, benchmark attributes through the new benchmarks `global-usings.cs`, and `List<T>` in `MeasureModeTests` through `ImplicitUsings` enable in `Directory.Build.props`. The AOT smoke program sits in `TimeWarp.Flexbox.AotSmoke` and uses types from the enclosing `TimeWarp.Flexbox` namespace. Those projects are in `timewarp-flexbox.slnx`. No source edit satisfies TWA0023, TWA0053, or TWA0054. The restatement matches the original task, so there is no misread under `## Learnings`.

Build and test are recorded and were not re-run: `./bin/dev build` green after the TW0007 fix, and `dotnet test` on `timewarp-flexbox-tests` with 1468 passed and 0 failed. The dev CLI self-install and `dotnet build runfiles/build.cs` are recorded for the Nuru and Amuru bumps. `ganda repo audit` is not in that record. The checklist item that asks for `package-pin-currency` is still open, while `### How to validate` states the audit as an expected outcome. That record does not cover the currency claim. This review did not run the audit.

## Issues

### Issue 1 — Severity: bug
- File: kanban/in-progress/165-adopt-time-warp-source-generators-1-0-0-beta-21-with-twa0023-twa0053-and-twa0054-off-until-the-cleanup-task/task.md:65
- Description: The task exists so `package-pin-currency` passes. The checklist item `ganda repo audit` passes, with `package-pin-currency` green, is still open. `## Results` claims the bumped pins (SourceGenerators 1.0.0-beta.21, Nuru and Nuru.DevCli 4.0.0-beta.20, Amuru and Amuru.Tools 3.0.0-beta.12, Terminal 2.0.0-beta.6) are the newest on nuget.org, and `### How to validate` expects `ganda repo audit` to report `package-pin-currency` green. The gates list records build, dev CLI self-install, the runfile build, and the 1468-test run. It does not record `ganda repo audit`. Pins that the audit still names (for example `TimeWarp.Build.Tasks` at 2.0.1-beta.2, left unchanged in `Directory.Packages.props`) are not shown to be current. This review did not run the audit.
- Suggestion: Run `ganda repo audit` and record the `package-pin-currency` result under `## Results`. Check the checklist item when that result is green. If the audit names further stale pins, bump the ones that build clean in this same change and record those builds. Do not treat this review as having run the gate.
- Status: open
