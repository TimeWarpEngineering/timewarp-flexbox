# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 0f8f43997b2617c10cbbd306f823e4279bef3eb0..280706032361e9f997179198cf3e9a23f46a9e27
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: tools/dev-cli/endpoints/test-command.cs:21

Opportunity. A filter with a missing or empty value runs the whole suite without a warning. Trigger: `./bin/dev test --filter` or `./bin/dev test --filter ""`, for example from an unset shell variable. No org script does this today. Because the property is `string?`, Nuru treats the option's value as optional and accepts a bare `--filter`. An empty pattern becomes the Fixie regex `$`, which matches every test. Impact: the caller gets more tests than asked, but failures are still reported and the exit code is correct. Targeted check: ran `bin/dev test --filter` from /tmp, outside any repository, to see whether the parser rejects a missing value without starting tests. It was accepted and stopped only at the repository root check. Fix if wanted: make the option's value required when the flag is present, and reject an empty pattern. Recurrence: a required option value in the Nuru route rejects the bare flag at parse time. Wontfix rationale: it errs toward running more tests and cannot report a false success, so it does not hold the walk.

## Reviewer summary

Round 1 review of task 178 finds no blocking problems. The change meets the task: `runfiles/build.cs`, `runfiles/test.cs`, `runfiles/overview.md` and `.config/dotnet-tools.json` are deleted, `dev test` has a `--filter` option, and the audit baseline only shrank. The implementer's restatement matches the task, so there is no misread to record.

One nit (M1) is recorded as wontfix. `./bin/dev test --filter` with no value, or an empty value, runs the whole suite instead of reporting an error. It runs more tests than asked and never hides a failure.

I did not run the build, tests or audit. The implementer recorded a clean build, the three filter examples passing with 1, 37 and 1 tests, exit 1 when nothing matches, and a clean audit. There is no recorded run of the full, unfiltered `dev test`, whose code was rearranged. I read that path and it behaves as before, and CI runs it through `dev workflow`, so CI must be green before merge.

Follow-up: PR #36 (task 177) is still open, and its AGENTS.md tells readers to use `dotnet tool restore` and `dotnet fixie --tests`. Those stop working once this change lands. Whichever pull request merges second must switch that text to `./bin/dev test --filter`. This is noted in work.md, but nothing enforces it.

I added the review disposition to work.md and wrote review/disposition.md. Both are unstaged for the host.
