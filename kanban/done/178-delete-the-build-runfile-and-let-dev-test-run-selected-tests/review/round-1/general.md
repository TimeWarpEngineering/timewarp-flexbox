# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 0f8f43997b2617c10cbbd306f823e4279bef3eb0..280706032361e9f997179198cf3e9a23f46a9e27
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: tools/dev-cli/endpoints/test-command.cs:21

Opportunity. A filter with a missing or empty value runs the whole suite without a warning. Trigger: `./bin/dev test --filter` or `./bin/dev test --filter ""`, for example from an unset shell variable. No org script does this today. Because the property is `string?`, Nuru treats the option's value as optional and accepts a bare `--filter`. An empty pattern becomes the Fixie regex `$`, which matches every test. Impact: the caller gets more tests than asked, but failures are still reported and the exit code is correct. Targeted check: ran `bin/dev test --filter` from /tmp, outside any repository, to see whether the parser rejects a missing value without starting tests. It was accepted and stopped only at the repository root check. Fix if wanted: make the option's value required when the flag is present, and reject an empty pattern. Recurrence: a required option value in the Nuru route rejects the bare flag at parse time. Wontfix rationale: it errs toward running more tests and cannot report a false success, so it does not hold the walk.

## Reviewer notes

Reviewed the full diff from master to 2807060 against the task, the implementer restatement, recommendation T5 and finding RR-tooling-03 in task 174.

Restatement: it matches the task, with no misread.

Deletions: all four files are gone. Outside the kanban records, no tracked file still refers to them, to `dotnet fixie` or to `dotnet tool restore`. The suppression baseline drops exactly the two entries for the deleted scripts.

Filter: decompiling Fixie 4.2.0 confirmed that the test executable reads FIXIE_TESTS_PATTERN and has a no-match message for patterns that select nothing. The recorded no-match run exited 1. The pattern is passed as a single argument, so wildcards are safe. Failures set a non-zero exit code in both normal and quiet mode. The only gap is a missing or empty filter value (M1).

Full run: the shared run step was moved into its own method. The coverage folder is still recreated first, and a missing Cobertura file still fails the command. The kitchen has no recorded unfiltered run, but CI runs `dev test` through `dev workflow`, so this is not a finding.

Documentation: testing.md and test/overview.md now show the new command, and the examples match the recorded runs. The outdated xUnit content in test/overview.md was there before this change.

Task 177: PR #36 is still open with the old Fixie commands in AGENTS.md. The task assigns that update to whichever lands second, and work.md records it.
