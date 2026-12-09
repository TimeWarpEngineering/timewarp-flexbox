# Bump TimeWarp.Flexbox to 2.0.0-beta.4

## Description

`dev check-version` on master refuses a release: 2.0.0-beta.3 is already on NuGet. Steven asked
on 2026-12-09 to bump and release. This task is the bump. The release is cut from master with
`dev release` after this merges and the master CI run is green.

Change `<Version>` in `source/Directory.Build.props` from `2.0.0-beta.3` to `2.0.0-beta.4`.
Change nothing else in product code.

Make no hand commits on the branch after the bump commit. An unattested branch tip fails the
release job's attestation gate.

## Goal (implementer restatement)

2.0.0-beta.3 is already published, so `dev check-version` refuses a release from master. Raise the
package version so the next `dev release` can publish.

Acceptance criteria:

- `source/Directory.Build.props` sets `<Version>2.0.0-beta.4</Version>`; no other product file changes.
- `./bin/dev build` succeeds.
- `./bin/dev check-version` reports the source version is new.
- The host audit (`ganda repo audit`) passes on the pushed head; this pass does not run it.

## Checklist

- [x] `<Version>` in `source/Directory.Build.props` is `2.0.0-beta.4`
- [x] `dev check-version` passes
- [ ] `ganda repo audit` passes

## Session

- Created: 66f00046-912a-409c-82d5-a0d99e037a1e (2026-12-09)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session dd465347-d185-4629-a7d1-cee833e39ce2, max-turns 500, Done — 2026-12-09T08:52:17Z
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25a00-ee14-7261-b46a-76f022e569e5, max-turns 80, artifacts none — 2026-12-09T08:52:28Z
- Review complete: effort 1, roster general, round 1, disposition clean. Artifacts: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md` (2026-12-09)
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25a01-0eaa-7b52-b811-3cd231ea88a9, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-09T08:56:14Z

## Results

Bumps TimeWarp.Flexbox from 2.0.0-beta.3 to 2.0.0-beta.4 in `source/Directory.Build.props`, so
`dev check-version` accepts a release (2.0.0-beta.3 is already on NuGet). No other product file
changes. After this merges and master CI is green, cut the release from master with `dev release`.

Gates:

- `./bin/dev build`: succeeded, 0 warnings, 0 errors.
- Tests: no test file covers the package version, so no test file was run; CI runs the full suite.
- `./bin/dev check-version`: passed ("Version in source: 2.0.0-beta.4, Latest NuGet version: 2.0.0-beta.3 ... safe to release").
- `./bin/dev deps check`: not run; no package reference changed.

### How to validate

- Smoke: `./bin/dev check-version`
  - Expect: "Version in source: 2.0.0-beta.4" and "Version in source is new — safe to release."
- Smoke: `grep '<Version>' source/Directory.Build.props`
  - Expect: `<Version>2.0.0-beta.4</Version>`

### Review

Round 1, effort 1, roster `general`. Counts: bug 0, suggestion 0, nit 0 (all statuses 0). Disposition: `clean`. No wontfix items and no escalations. The implementer restatement matches the original task; no misread.

- Framework: `review/review-framework.md`
- Round 1: `review/round-1/general.md`, `review/round-1/merged.md`
- Disposition: `review/disposition.md`

## Review

- Round 1: Done
