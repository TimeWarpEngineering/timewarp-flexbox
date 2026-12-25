# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: b5fb214e975156794580e031ffc3ea53f99559f2..bc7625f1bd09167de2e65e7c1f96dcf2ab2af23c
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: tools/dev-cli/endpoints/verify-samples-command.cs:241

Violation, now fixed. verify-samples rebuilt the library in a temp folder and repacked it over the package from dev build, so the promoted package held a DLL the test suite did not run. Fix in 0dc6126: BuildArguments passes -p:GeneratePackageOnBuild=false, the workflow-command.cs Design region says only dev build packs, and workflow.yml compares the packaged DLL's hash with the test output copy after the AOT smoke test and before upload. Results record matching package, source and test hashes after build, verify-samples and a focused test. I confirmed the three hashes match in this worktree. Targeted command and reason: ran the workflow step's PowerShell with pwsh to check that it neither fails on a good package nor passes a bad one. It exited 0 on the real package and 1 on a mismatched test DLL.

## Reviewer summary

Round 2 reviewed the changes since b5fb214, up to bc7625f. M1 is fixed, there are no new findings, and the disposition is clean. I found no misread between the restatement and the task.

`dev verify-samples` now builds samples with `GeneratePackageOnBuild=false`, so it no longer replaces the package from `dev build`. CI also compares the DLL inside the package with the test output's copy before uploading, and fails if they differ.

I ran one targeted check: the new workflow step's PowerShell, copied from workflow.yml, because a broken check would either block every CI run or let a mismatch through. It passed on the real local package and exited 1 on a deliberately mismatched test DLL. The packaged, source and test DLLs in this worktree all hash to f62420d1, which matches the recorded Results. I did not run a build, the test suite or an audit.

One thing has not been observed yet: the hash check after a full test run with coverage. The recorded validation used a filtered test, which skips coverage, and coverlet temporarily rewrites the test copy of the DLL and then restores it. If the restore ever failed, CI would fail rather than publish a wrong package. The pull request's own CI is the first run of that sequence, so check it before merging.

work.md still has a `## Blocked` section about the task 180 merge. That merge is in and the audit passed, so the section is out of date. I left it alone and added the review disposition to Results. My check left a small scratch folder at /tmp/tmp.Y076Gey3Sf.
