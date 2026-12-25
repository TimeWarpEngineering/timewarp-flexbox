# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 33cdf0030434e0bba67c44f4b30ae58337b21f18..b5fb214e975156794580e031ffc3ea53f99559f2
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: tools/dev-cli/endpoints/verify-samples-command.cs:241

Violation. The package CI uploads, and a release now promotes, does not contain the DLL the test suite ran. Trigger (produced, every master push): `dev workflow` runs build, then verify-samples, then test. `BuildArguments` in verify-samples runs `dotnet build <sample> -c Release --artifacts-path <temp>`. The sample references timewarp-flexbox.csproj, which gets GeneratePackageOnBuild=true and an explicit PackageOutputPath of artifacts/packages from source/Directory.Build.props. The library is therefore recompiled in the temp folder and repacked over the package from the build step. Evidence from master push run 51820845700, artifact Packages-95: the CI log shows the build step finishing at 17:20:04 and the sample build running from 17:20:05 to 17:20:12. The packed DLL is stamped 17:20:06 and the nupkg 17:20:08. The packed DLL's embedded PDB names the `obj/release` artifacts-path layout, while the normal build output, which the tests use, names `obj/Release/net11.0`. Targeted commands and reason: `gh run download 51820845700 -n Packages-95`, `zipinfo -T` and an embedded PDB string dump, to check whether a later step overwrites the package. Impact: the task goal, publish the package CI tested, is not met. The workflow-command.cs Design region and the work.md Notes, which credit the Release build as the package source, are wrong. The change disabled packing for the AOT publish but missed this step. Fix: add `-p:GeneratePackageOnBuild=false` to `BuildArguments` in verify-samples-command.cs, as the AOT step does, and state in the Design region that only `dev build` packs. Then record in Results that the DLL inside the nupkg has the same hash as source/timewarp-flexbox/bin/Release/net11.0/TimeWarp.Flexbox.dll after build, verify-samples and test. Recurrence: have the CI workflow compare those two hashes before Upload Artifacts, or make packing an explicit step so that no dependent build can repack.

## Reviewer notes

I reviewed the diff of workflow.yml and workflow-command.cs, the build, test and verify-samples commands, the MSBuild props, and the TimeWarp.Nuru.DevCli 4.0.0-beta.28 sources for TagAssertion, CiRunPromotion, PropsVersionReader, PackableProjectService and the release command's Design region. I also read the task, the restatement and the recorded Results.

The release path is correct. It requires a non-blank API key, checks the tag against the props version, and requires GITHUB_SHA. It then runs check-version and lists only successful master push runs of workflow.yml at that SHA. It takes the live Packages-* artifact into a fresh temp directory, verifies the exact package set, and pushes only those files. `dev release` is documented to tag only a commit that has a live Packages-* artifact, so kanban-only commits at the head of master do not break promotion. Uploading packages only on a successful push matches what promotion looks for. `actions: read` and the split between GH_TOKEN and REBUILD_TOKEN are right, and the site dispatch stays non-fatal. The Design region no longer claims to mirror Terminal. The old pack path and the duplicate version reader are deleted. No audit baseline changed.

One violation remains, M1. verify-samples repacks the library over the package from the build step, so the promoted package holds a DLL the test suite did not run. The recorded validation did not check this. The restatement matches the task, so there is no misread to record.
