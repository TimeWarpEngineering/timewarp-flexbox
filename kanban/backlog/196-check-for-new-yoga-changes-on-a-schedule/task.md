# Check for new Yoga changes on a schedule

## Description

This library is a port of Yoga, and it fell half a year behind without anyone noticing. Once it has caught up, check Yoga regularly so that it stays current in small steps.

## Depends on

- 195

## Checklist

- [ ] On a schedule, compare the recorded Yoga revision with Yoga's main branch and list the new commits that touch layout
- [ ] Sort them into fix, new feature, not needed (only C++, Java, JavaScript or build changes) and unclear, with a reason for each
- [ ] Regenerate the tests at the new revision with the converter's `--check` option and report which fail
- [ ] When there are fixes to port, file one ganda task for the batch. Do not file a second one while the first is open
- [ ] File one backlog task for each new Yoga feature, even if nothing of ours uses it, unless an open task already covers it
- [ ] When there is nothing to port, record the checked revision and stay quiet
- [ ] Choose where the schedule runs and how often, and record why. Monthly is the suggested start

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven, 2026-12-25: "The age of AI and scheduled tasks, why not keep it up to date." Later the same day: do not leave features out, even the ones we do not use right now.

Yoga made 114 commits to its `yoga/` source from 2026-07 to 2026-12-25, against 30 in the 12 months before.
