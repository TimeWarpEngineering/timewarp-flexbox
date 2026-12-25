#region Purpose
// Finds runfiles under samples/ and reads their arguments.
#endregion
#region Design
// Skip bin/ and obj/. A runfile starts with a dotnet shebang or a #: directive.
// Each argument containing {out} names a file the runfile must create.
#endregion

namespace DevCli.Commands;

internal static class SampleDiscovery
{
  private const string ArgumentFileName = "verify-samples.args";

  internal static List<SampleEntry> Discover(string samplesDirectory)
  {
    List<SampleEntry> samples = [];
    foreach (string source in Directory.EnumerateFiles(samplesDirectory, "*.cs", SearchOption.AllDirectories))
    {
      if (IsUnderBuildOutput(source) || !IsFileBasedApp(source))
      {
        continue;
      }

      string? sourceDirectory = Path.GetDirectoryName(source);
      samples.Add(new SampleEntry(
        source,
        ArgumentTemplate: ReadArgumentTemplate(sourceDirectory!)));
    }

    samples.Sort((leftSampleEntry, rightSampleEntry) => string.CompareOrdinal(leftSampleEntry.EntryPath, rightSampleEntry.EntryPath));
    return samples;
  }

  internal static string[] BindArguments(
    string[] template,
    string outputFile,
    out string[] expectedOutputs)
  {
    List<string> bound = [];
    List<string> expected = [];
    foreach (string token in template)
    {
      string replaced = token.Replace("{out}", outputFile, StringComparison.Ordinal);
      bound.Add(replaced);
      if (token.Contains("{out}", StringComparison.Ordinal))
      {
        expected.Add(replaced);
      }
    }

    expectedOutputs = [.. expected];
    return [.. bound];
  }

  private static bool IsFileBasedApp(string path)
  {
    foreach (string raw in File.ReadLines(path).Take(80))
    {
      string line = raw.Trim();
      if (line.Length == 0 || line.StartsWith("//", StringComparison.Ordinal))
      {
        continue;
      }

      if (line.StartsWith("#!", StringComparison.Ordinal) && line.Contains("dotnet", StringComparison.Ordinal))
      {
        return true;
      }

      if (line.StartsWith("#:", StringComparison.Ordinal))
      {
        return true;
      }

      return false;
    }

    return false;
  }

  private static bool IsUnderBuildOutput(string path)
  {
    return path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
      || path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal);
  }

  private static string[] ReadArgumentTemplate(string directory)
  {
    string path = Path.Combine(directory, ArgumentFileName);
    if (!File.Exists(path))
    {
      return [];
    }

    List<string> tokens = [];
    foreach (string raw in File.ReadAllLines(path))
    {
      string line = raw.Trim();
      if (line.Length == 0 || line.StartsWith('#'))
      {
        continue;
      }

      tokens.AddRange(line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }

    return [.. tokens];
  }
}

internal sealed record SampleEntry(string EntryPath, string[] ArgumentTemplate);
