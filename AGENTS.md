# TimeWarp.Flexbox

Before changing the C# port, check the [Yoga C++ source](https://github.com/facebook/yoga)
at the revision recorded as [`PortRevision`](runfiles/port-generated-tests.cs).
Preserve Yoga's logic and behavior. Keep its names unless C# conventions require a change.

## Development

From the repository root, use `./bin/dev build` to build, `./bin/dev test` for the full
suite and `./bin/dev verify-samples` to check samples.

## Focused tests

TimeWarp.Fixie discovers public methods on public test classes without a `[Test]`
attribute. Assert with Shouldly. Use `[Input]` for cases, `[Skip("reason")]` to skip,
`[TestTag]` for tags and `[NotTest]` for helper classes. `Setup` and `Cleanup` run
for each case.

Filter by method, class or wildcard from the repository root.

```bash
./bin/dev test --filter 'StyleLengthTests.PointsCreatesPointValue'
./bin/dev test --filter 'StyleLengthTests.*'
./bin/dev test --filter '*PointsCreates*'
```

why: Task 177 restores the porting rule and corrects stale commands found in review RR-consumer-02. Task 181 review M5 points to the converter so the link follows revision changes.
why: Task 178 replaces the local Fixie tool with the dev test filter.

why: Task 188 removed YGValueTests on 2026-12-26.
