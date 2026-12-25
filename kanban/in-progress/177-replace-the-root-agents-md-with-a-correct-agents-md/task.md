# Replace the root agents.md with a correct AGENTS.md

## Description

The root `agents.md` has the wrong name, so agents do not load it, and parts of it are wrong.

## Checklist

- [ ] **Change:** rename the file, correct it in the same change, and add a `CLAUDE.md` that points to it. Keep it
      short: the rule to follow Yoga's logic and names, the `dev` commands, and the Fixie conventions and test
      filtering from `documentation/developer/standards/testing.md`.

## Constraints

- **Yoga revision:** task 181 adds the pointer to it. Link to the recorded value and do not copy it.
- Audit baselines may only shrink. Lower an entry in `.tools/timewarp/ganda/audit/` when this deletes what it counts.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T3 of the repository review in task 174. Read `repo-review/recommendations.md` there, and the findings RR-consumer-02 in `repo-review/disposition.md` and the files that `repo-review/findings.md` links, first. Library paths are relative to `source/timewarp-flexbox/`. The review looked at the code of 2026-12-23, so check that each place still looks the same.
