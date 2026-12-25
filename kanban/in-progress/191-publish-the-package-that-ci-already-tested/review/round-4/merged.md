# Review round 4 — merged

Written by the host from review/round-4/verdict.json.

- Scope reviewed: a1c394ba6defd2ee68331d2734ecb90231903a51..0b1e1ebc226816ded113e335e42592e21cf6c81b
- Round: 4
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
- Location: tools/dev-cli/endpoints/verify-samples-command.cs:219

Violation, fixed. verify-samples rebuilt the library and repacked it over the package from dev build, so the promoted package held a DLL the test suite did not run. Trigger (produced, every master push): dev workflow runs build, then verify-samples, then test, and the sample references the packable library. Impact: a release would publish a DLL the tests did not load. Fix, still present and unchanged since round 3: BuildArguments passes -p:GeneratePackageOnBuild=false, the AOT publish passes the same property, and workflow.yml compares the packaged DLL hash with the test output copy before upload. Recurrence: that CI hash check fails the run when the packaged DLL differs.

## Reviewer summary

Round 4 reviewed the changes since round 3 (cc23179 through 0b1e1eb). There are no new findings, M1 stays fixed, and the disposition is clean.

The only product change in this range is commit beb0973, which copies the task 189 files onto this branch to meet the lower line caps. Those files are already on master through PR #52 and match both a0949f0 and origin/master at 09530fa. A trial merge with origin/master has no conflicts. Outside the kanban, the merged tree differs from master only in workflow.yml, workflow-command.cs and verify-samples-command.cs. None of those three has changed since round 3.

The goal restatement matches the task, so there is no misread. I did not run a build, tests or an audit. The recorded Results cover this change with a clean build, focused tests for the four copied test files and an audit with zero failures.

Two things to know. The branch does not yet contain task 186's CalculateLayout.cs comment and test, which arrive when it merges with master. The check that the packaged DLL matches the tested DLL has not yet run after a full test run with coverage; the pull request's CI will be the first to do that. I added the round 4 disposition to work.md and left it unstaged.
