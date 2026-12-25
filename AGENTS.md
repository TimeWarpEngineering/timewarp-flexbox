# TimeWarp.Flexbox

Before changing the C# port, check the [Yoga C++ source](https://github.com/facebook/yoga)
at the [revision recorded in task 181](https://github.com/TimeWarpEngineering/timewarp-flexbox/blob/fd83877189221cc304eaa58a1815c860b6cc954d/kanban/to-do/181-record-the-yoga-revision-and-make-the-test-converter-work-with-current-yoga/task.md#checklist).
Preserve Yoga's logic and behavior. Keep its names unless C# conventions require a change.

## Development

From the repository root, use `./bin/dev build` to build, `./bin/dev test` for the full
suite and `./bin/dev verify-samples` to check samples.

## Focused tests

TimeWarp.Fixie discovers public methods on public test classes without a `[Test]`
attribute. Assert with Shouldly. Use `[Input]` for cases, `[Skip("reason")]` to skip,
`[TestTag]` for tags and `[NotTest]` for helper classes. `Setup` and `Cleanup` run
for each case.

Restore the local tools with `dotnet tool restore` if needed. Filter by method,
class or wildcard from the test project directory.

```bash
cd test/timewarp-flexbox-tests
dotnet fixie --tests 'YGValueTests.SupportsEqualitySamePercentValuesAreEqual'
dotnet fixie --tests 'YGValueTests.*'
dotnet fixie --tests '*SamePercent*'
```

why: Task 177 restores the porting rule and corrects stale commands found in review RR-consumer-02.
