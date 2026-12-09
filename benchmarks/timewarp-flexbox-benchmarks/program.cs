#region Purpose
// Benchmark entry point.
#endregion

namespace TimeWarp.Flexbox.Benchmarks;

public static class Program
{
  public static void Main() => BenchmarkRunner.Run<LayoutBenchmarks>();
}
