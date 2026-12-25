# Run CI on every merge to master that is not only kanban

## Description

A merge to `master` can change the build or the package without getting a CI run, because the push trigger lists only some paths. That commit is never tested on `master`, and `dev release` then refuses because it waits for a run that never comes. Run CI on every push that is not only kanban.

This is recommendation T2 of the [repository review 174](../../in-progress/174-repository-review-of-timewarp-flexbox/repo-review/recommendations.md), finding `RR-tooling-01`.

## Evidence

Checked on 2026-12-25:

- The push trigger in `.github/workflows/workflow.yml` lists eight paths. It leaves out files that the build or package uses, such as `.editorconfig`, `BannedSymbols.txt`, `nuget.config`, `msbuild/`, `samples/`, `timewarp-flexbox.slnx`, `readme.md` and `assets/logo.png`.
- Pull request 33 changed `.editorconfig`. Its merge `f978a5b` still has no push run.
- The release check needs a green run for the newest commit that changes anything outside `kanban/`.

## Requirements

- Replace the path list of the push trigger with `paths-ignore: ['kanban/**']`. The release check makes the same exception, so the two cannot disagree.
- Leave the pull request trigger as it is.
- Update the comment above the trigger.

## Checklist

- [ ] Replace the push filter and its comment
- [ ] `ganda repo audit` passes
- [ ] After the merge, confirm that the merge commit got a push run

## Notes

- Cost: about two minutes of CI for each merge that changes only documentation.

## Session

- Created: c83e423b-394b-4f0a-9583-af70dfdd65e9 (2026-12-25)
