# Bump TimeWarp.Flexbox to 2.0.0-beta.4

## Description

`dev check-version` on master refuses a release: 2.0.0-beta.3 is already on NuGet. Steven asked
on 2026-12-09 to bump and release. This task is the bump. The release is cut from master with
`dev release` after this merges and the master CI run is green.

Change `<Version>` in `source/Directory.Build.props` from `2.0.0-beta.3` to `2.0.0-beta.4`.
Change nothing else in product code.

Make no hand commits on the branch after the bump commit. An unattested branch tip fails the
release job's attestation gate.

## Checklist

- [ ] `<Version>` in `source/Directory.Build.props` is `2.0.0-beta.4`
- [ ] `dev check-version` passes
- [ ] `ganda repo audit` passes

## Session

- Created: 66f00046-912a-409c-82d5-a0d99e037a1e (2026-12-09)
