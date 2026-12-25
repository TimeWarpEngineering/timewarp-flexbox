# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: b5fb214e975156794580e031ffc3ea53f99559f2..bc7625f1bd09167de2e65e7c1f96dcf2ab2af23c
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: tools/dev-cli/endpoints/verify-samples-command.cs:241

Violation, now fixed. verify-samples rebuilt the library in a temp folder and repacked it over the package from dev build, so the promoted package held a DLL the test suite did not run. Fix in 0dc6126: BuildArguments passes -p:GeneratePackageOnBuild=false, the workflow-command.cs Design region says only dev build packs, and workflow.yml compares the packaged DLL's hash with the test output copy after the AOT smoke test and before upload. Results record matching package, source and test hashes after build, verify-samples and a focused test. I confirmed the three hashes match in this worktree. Targeted command and reason: ran the workflow step's PowerShell with pwsh to check that it neither fails on a good package nor passes a bad one. It exited 0 on the real package and 1 on a mismatched test DLL.

## Reviewer notes

I reviewed the fix commit 0dc6126, the master merge 18c1a11 and the later kitchen commits. For context I read the full workflow.yml, the workflow, verify-samples, test and build commands, the MSBuild props and the test project.

The product delta is three files. The sample build no longer packs, and the sample run uses --no-build, so it cannot repack either. The AOT publish already had packing disabled. That leaves dev build as the packing step; any repack from the test step's own incremental build would use the same Release output, and the hash check covers it.

The new CI step runs for every non-release event that builds, so pull requests exercise it as well as master pushes. It compares against the test project's copy of the DLL, so an AOT rebuild of the library cannot hide a mismatch. A missing DLL or package entry stops the step. An empty package folder passes the loop, but the upload step's if-no-files-found: error catches that on a push.

The merge from master changed no task 191 product file, and the branch's product diff against master is still only workflow.yml, verify-samples-command.cs and workflow-command.cs. No audit baseline differs from master. The three commits master has gained since are kanban only.

The release path from round 1 is unchanged. The recorded Results cover the fix, except that the hash check has not yet run after a full test run with coverage. That is a follow-up for the pull request's CI, not a defect. The restatement matches the task. No new findings.
