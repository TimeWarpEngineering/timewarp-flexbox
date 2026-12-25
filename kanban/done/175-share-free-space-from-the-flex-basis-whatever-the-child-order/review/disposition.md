# Disposition — task 175

**Date:** 2026-12-25
**Outcome:** accepted-exceptions
**Rounds:** 1
**Final open count:** 0

## Summary

The change ports the four Yoga commits correctly and gives the sizes the task asks for. Three nits are recorded. Each needs a row that no org repo was found to build, so none of them blocks.

## Exception log

| ID | Severity | Rationale | Decided by |
|----|----------|-----------|------------|
| M1 | nit | Constructed trigger: fractional grow factors, all items at their maximum. It existed before this change, and Yoga's ported commits have it too. | reviewer |
| M2 | nit | Constructed trigger: a percentage maximum in a container narrower than its owner. Yoga fixed it in a later commit, `0b5e81fa`. | reviewer |
| M3 | nit | Constructed trigger: three growing items with unequal minimums above their basis. Yoga's two-pass design, which the task asks to follow and the Design region states. | reviewer |
