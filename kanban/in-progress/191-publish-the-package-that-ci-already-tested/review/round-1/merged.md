# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 33cdf0030434e0bba67c44f4b30ae58337b21f18..b5fb214e975156794580e031ffc3ea53f99559f2
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: tools/dev-cli/endpoints/verify-samples-command.cs:241

Violation. The package CI uploads, and a release now promotes, does not contain the DLL the test suite ran. Trigger (produced, every master push): `dev workflow` runs build, then verify-samples, then test. `BuildArguments` in verify-samples runs `dotnet build <sample> -c Release --artifacts-path <temp>`. The sample references timewarp-flexbox.csproj, which gets GeneratePackageOnBuild=true and an explicit PackageOutputPath of artifacts/packages from source/Directory.Build.props. The library is therefore recompiled in the temp folder and repacked over the package from the build step. Evidence from master push run 51820845700, artifact Packages-95: the CI log shows the build step finishing at 17:20:04 and the sample build running from 17:20:05 to 17:20:12. The packed DLL is stamped 17:20:06 and the nupkg 17:20:08. The packed DLL's embedded PDB names the `obj/release` artifacts-path layout, while the normal build output, which the tests use, names `obj/Release/net11.0`. Targeted commands and reason: `gh run download 51820845700 -n Packages-95`, `zipinfo -T` and an embedded PDB string dump, to check whether a later step overwrites the package. Impact: the task goal, publish the package CI tested, is not met. The workflow-command.cs Design region and the work.md Notes, which credit the Release build as the package source, are wrong. The change disabled packing for the AOT publish but missed this step. Fix: add `-p:GeneratePackageOnBuild=false` to `BuildArguments` in verify-samples-command.cs, as the AOT step does, and state in the Design region that only `dev build` packs. Then record in Results that the DLL inside the nupkg has the same hash as source/timewarp-flexbox/bin/Release/net11.0/TimeWarp.Flexbox.dll after build, verify-samples and test. Recurrence: have the CI workflow compare those two hashes before Upload Artifacts, or make packing an explicit step so that no dependent build can repack.

## Reviewer summary

Round 1 reviewed b5fb214 against task 191 and its restatement, and found one open bug. I found no misread between the restatement and the task.

The release path is sound. A missing API key, a wrong tag, a missing SHA, a missing artifact or a mismatched package set each fails before any push. The package comes from the successful master push run at the release SHA. The repository token and the site rebuild token are kept separate.

The open bug (M1) is that the uploaded package is not the build the tests ran against. `dev verify-samples` runs between build and test. It rebuilds the library in a temporary folder and repacks it over `artifacts/packages`. I confirmed this on the package from master CI run 51820845700: its DLL was compiled during the sample step, while the tests use the normal build output. This change turned off the AOT step's repack but not the sample step's, so a release would still publish a DLL the test suite never loaded. The source and Release configuration are the same, so this is a gap in the tested-package guarantee, not a known functional fault.

I did not run a build, the tests or an audit. I read the CI log, downloaded and unpacked that one CI artifact to a temporary folder (now deleted), and compared its layout with the local build output. The recorded Results cover build, self-install, audit and release smoke checks, but not the sample step's effect on the package.

## Reviewer detail

fix pass needed for open findings M1
