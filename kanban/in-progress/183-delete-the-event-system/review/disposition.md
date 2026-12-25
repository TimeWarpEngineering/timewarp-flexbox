# Disposition — task 183

**Date:** 2026-12-25
**Outcome:** accepted-exceptions
**Rounds:** 1
**Final open count:** 0

## Summary

The event system, its tests, every publish call, and the two event-only layout parameters are gone. Layout,
caching, and measurement logic is unchanged. Two nits are recorded and do not hold the walk.

## Exception log

| ID | Severity | Rationale | Decided by |
|----|----------|-----------|------------|
| M1 | nit | No Design region says Yoga's events are left out on purpose. The events were internal, so no caller sees a difference, and tasks 174 (T11, RR-node-05) and 183 record the decision. | reviewer |
| M2 | nit | The `.editorconfig` line limit for `FlexDistributionTests.cs` is 554 and the file has 133 lines. The entry was out of date before this task (137 lines). | reviewer |

## Escalations

- None.
