# Round 1 — general
**Date:** 2026-11-29
**Scope reviewed:** `git diff master...HEAD` — `Directory.Packages.props` plus the kitchen `task.md`.

## Summary

The change bumps exactly the six pins the task lists, in `Directory.Packages.props` only:
Amuru and Amuru.Tools 3.0.0-beta.10 → beta.11, Terminal 2.0.0-beta.2 → beta.3,
Build.Tasks 2.0.1-beta.1 → beta.2, Nuru and Nuru.DevCli 4.0.0-beta.17 → beta.18.
`TimeWarp.SourceGenerators` (not in the outdated list) and all non-TimeWarp pins are untouched,
and `source/Directory.Build.props` `<Version>` stays 2.0.0-beta.3. Every bumped pin is dev-only:
Build.Tasks is a `PrivateAssets="all"` reference in `Directory.Build.props`, and the rest are
consumed by `#:package` runfiles (`tools/dev-cli`, `runfiles/build.cs`, `runfiles/test.cs`,
`.githooks/*.cs`), so the shipped package's dependency graph does not change. Risk is low.

The goal restatement matches the task (no misread). The recorded Results cover dev CLI
self-install, `./bin/dev build` (0 warnings / 0 errors), and `ganda repo audit` (exit 0, one
advisory warning), with a How-to-validate block that reproduces each check. The other runfiles
that consume Amuru (`runfiles/*.cs`, git hooks) are not separately recorded, but `./bin/dev build`
and the task-branch commit exercise the same package set and CI runs the suite; not a finding.

No targeted command was run.

## Issues

None.
