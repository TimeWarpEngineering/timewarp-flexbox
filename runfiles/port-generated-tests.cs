#!/usr/bin/env -S dotnet --
#:package TimeWarp.Amuru
#:project $(SourceDirectory)timewarp-flexbox/timewarp-flexbox.csproj
#:property TreatWarningsAsErrors=false
#:property CodeAnalysisTreatWarningsAsErrors=false
#:property EnablePreviewFeatures=true
#:property NoWarn=CA1303;CA2007;CA1305;IDE0028;IDE0211;RS0030

#region Purpose
// Convert Yoga generated gtests to C# Fixie tests. Run from the Flexbox repo root.
// dotnet run --file runfiles/port-generated-tests.cs -- [--check] <yoga-repo> [FlexDirection YGAndroidNewsFeed.cpp ...]
// With no names, convert YG*Test.cpp (the 25 suites at the port baseline).
// --check compares without writing and exits nonzero on missing or different output.
//
// Writing requires Yoga HEAD at PortRevision. --check also accepts other revisions.
// Later ports are independent of the generated suite. Task 175 (Flexbox 2b0b106) ports
// Yoga b6c58a6325ca (flex base sizes), 73bebc0d35ca (min-width order),
// 433d4634d11c and aa6ede70b273 (shrink guards).
#endregion

#region Design
// When run via `dotnet run`, AppContext.BaseDirectory points into an artifacts directory, so the
// repo root falls back to the current directory.
// A test with any untranslatable line is skipped whole and reported, never half-ported.
// Config is immutable. Errata.None is its default and WebFlexBasis must be enabled at construction.
// YGNodeFree* and YGConfigFree calls are dropped (the GC frees nodes), and the trailing blank they
// leave is collapsed.
// Intrinsic text measurement passes the text via node context and measures it with the shared
// test/timewarp-flexbox-tests/generated/IntrinsicSizeMeasure.cs helper.
// Yoga names nodes root, root_child0, root_child0_child1. TWA0023 wants a Node local to end with
// Node and the repo uses camelCase, so RenameNodes turns root_child0 into rootChild0Node.
#endregion

using TimeWarp.Amuru;
using TimeWarp.Flexbox;
using System.Text;
using System.Text.RegularExpressions;

const string PortRevision = "d0396793b301";
bool check = args.Contains("--check");
string[] inputs = [.. args.Where(arg => arg != "--check")];
if (inputs.Length == 0)
{
  Console.WriteLine("Usage: port-generated-tests.cs [--check] <yoga-repo-path> [TestName or filename.cpp ...]");
  return 1;
}

CommandOutput commandOutput = await Shell.Builder("git")
  .WithArguments("-C", inputs[0], "rev-parse", "--verify", "HEAD")
  .CaptureAsync();
string head = commandOutput.Stdout.Trim();
if (!commandOutput.Success || head.Length == 0)
{
  if (!string.IsNullOrWhiteSpace(commandOutput.Stderr))
  {
    await Console.Error.WriteLineAsync(commandOutput.Stderr.TrimEnd());
  }

  await Console.Error.WriteLineAsync($"ERROR: Cannot determine Yoga HEAD in {inputs[0]}.");
  return 1;
}

if (!head.StartsWith(PortRevision, StringComparison.OrdinalIgnoreCase))
{
  string severity = check ? "WARNING" : "ERROR";
  await Console.Error.WriteLineAsync($"{severity}: Yoga HEAD {head} differs from PortRevision {PortRevision}.");
  if (!check)
  {
    await Console.Error.WriteLineAsync("Check out the baseline or update PortRevision before regenerating.");
    return 1;
  }
}

string sourceDir = Path.Combine(inputs[0], "tests", "generated");
string repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
if (!Directory.Exists(Path.Combine(repoRoot, "test")))
{
  repoRoot = Directory.GetCurrentDirectory();
}

string outputDir = Path.Combine(repoRoot, "test", "timewarp-flexbox-tests", "generated");
string[] files = [.. inputs.Skip(1).Select(arg => arg.EndsWith(".cpp", StringComparison.Ordinal)
  ? Path.GetFileName(arg) : $"YG{arg}Test.cpp")];
if (files.Length == 0 && Directory.Exists(sourceDir))
{
  files = [.. Directory.GetFiles(sourceDir, "YG*Test.cpp").Select(path => Path.GetFileName(path)).Order()];
}

if (files.Length == 0)
{
  Console.WriteLine($"ERROR: no YG*Test.cpp in {sourceDir}");
  return 1;
}

int exitCode = 0;
HashSet<string> outputs = new(StringComparer.OrdinalIgnoreCase);
foreach (string file in files)
{
  string sourcePath = Path.Combine(sourceDir, file);
  string stem = Path.GetFileNameWithoutExtension(file);
  Match conventionalMatch = Regex.Match(stem, @"^YG(.+)Test$");
  string name = Regex.Replace(conventionalMatch.Success ? conventionalMatch.Groups[1].Value : stem, @"[^a-zA-Z0-9_]", "_");
  if (name.Length == 0 || char.IsDigit(name[0]))
  {
    name = "_" + name;
  }

  if (!outputs.Add(name))
  {
    Console.WriteLine($"ERROR: duplicate output for {file}");
    exitCode = 1;
    continue;
  }

  if (!File.Exists(sourcePath))
  {
    Console.WriteLine($"ERROR: {sourcePath} not found");
    exitCode = 1;
    continue;
  }

  ConversionResult conversionResult = Converter.ConvertFile(sourcePath, name, PortRevision);
  string outputPath = Path.Combine(outputDir, $"{name}Tests.g.cs");
  if (check)
  {
    if (!File.Exists(outputPath) || !(await File.ReadAllBytesAsync(outputPath)).SequenceEqual(Encoding.UTF8.GetBytes(conversionResult.Output)))
    {
      Console.WriteLine($"ERROR: missing or stale {outputPath}");
      exitCode = 1;
    }
  }
  else
  {
    Directory.CreateDirectory(outputDir);
    await File.WriteAllTextAsync(outputPath, conversionResult.Output);
  }

  Console.WriteLine($"{name}: {conversionResult.Converted} tests converted, {conversionResult.Skipped.Count} skipped -> {Path.GetRelativePath(repoRoot, outputPath)}");
  foreach (string skipped in conversionResult.Skipped)
  {
    Console.WriteLine($"  SKIPPED {skipped}");
  }
}

return exitCode;

internal sealed record ConversionResult(string Output, int Converted, List<string> Skipped);

internal static partial class Converter
{
  public static ConversionResult ConvertFile(string sourcePath, string name, string revision)
  {
    string[] lines = File.ReadAllLines(sourcePath);
    StringBuilder outputStringBuilder = new();
    List<string> skipped = new();
    int converted = 0;

    outputStringBuilder.AppendLine("#region Purpose");
    outputStringBuilder.AppendLine("// TimeWarp.Flexbox - C# port of Facebook Yoga");
    outputStringBuilder.AppendLine("//");
    outputStringBuilder.AppendLine($"// @generated by runfiles/port-generated-tests.cs from yoga/tests/generated/{Path.GetFileName(sourcePath)}");
    outputStringBuilder.AppendLine("// (itself generated by gentest from HTML fixtures). Do not edit by hand;");
    outputStringBuilder.AppendLine("// re-run the converter instead.");
    outputStringBuilder.AppendLine($"// Yoga port baseline: {revision}");
    int skipPosition = outputStringBuilder.Length;
    outputStringBuilder.AppendLine("#endregion");
    outputStringBuilder.AppendLine();
    outputStringBuilder.AppendLine("namespace TimeWarp.Flexbox.Tests.Generated;");
    outputStringBuilder.AppendLine();
    outputStringBuilder.AppendLine("using FlexConfig = TimeWarp.Flexbox.Config;");
    outputStringBuilder.AppendLine("using FlexNode = TimeWarp.Flexbox.Node;");
    outputStringBuilder.AppendLine();
    outputStringBuilder.AppendLine($"public class {name}Tests");
    outputStringBuilder.AppendLine("{");

    int i = 0;
    bool first = true;
    while (i < lines.Length)
    {
      Match testStartMatch = TestStartRegex().Match(lines[i]);
      if (!testStartMatch.Success)
      {
        i++;
        continue;
      }

      string testName = testStartMatch.Groups[1].Value;

      List<string> body = new();
      int j = i + 1;
      while (j < lines.Length && lines[j] != "}")
      {
        body.Add(lines[j]);
        j++;
      }

      (List<string>? translated, string? blocker) = TranslateBody(body);
      if (translated is null)
      {
        skipped.Add($"{testName} (unsupported: {blocker})");
      }
      else
      {
        if (!first)
        {
          outputStringBuilder.AppendLine();
        }

        first = false;
        outputStringBuilder.AppendLine($"  public void {testName}()");
        outputStringBuilder.AppendLine("  {");
        foreach (string line in translated)
        {
          outputStringBuilder.AppendLine(RenameNodes(line));
        }

        outputStringBuilder.AppendLine("  }");
        converted++;
      }

      i = j + 1;
    }

    outputStringBuilder.AppendLine("}");
    outputStringBuilder.Insert(skipPosition, string.Concat(skipped.Select(item => $"// SKIPPED {item}\n")));
    return new ConversionResult(outputStringBuilder.ToString().ReplaceLineEndings("\n"), converted, skipped);
  }

  private static (List<string>? Result, string? Blocker) TranslateBody(List<string> body)
  {
    const string EnableWebFlexBasis = "YGConfigSetExperimentalFeatureEnabled(config, YGExperimentalFeatureWebFlexBasis, true);";
    bool webFlexBasis = body.Any(raw => raw.Trim() == EnableWebFlexBasis);
    List<string> result = new();
    foreach (string raw in body)
    {
      string line = raw.Trim();
      if (line.Length == 0)
      {
        result.Add("");
        continue;
      }

      if (line == EnableWebFlexBasis || line == "YGConfigSetErrata(config, YGErrataNone);")
      {
        continue;
      }

      string? translated = TranslateLine(line, webFlexBasis);
      if (translated is null)
      {
        return (null, line);
      }

      if (translated.Length > 0)
      {
        result.Add("    " + translated);
      }
    }

    while (result.Count > 0 && result[^1].Length == 0)
    {
      result.RemoveAt(result.Count - 1);
    }

    return (result, null);
  }

  private static string? TranslateLine(string line, bool webFlexBasis)
  {
    Match mMatch;

    if (line.StartsWith("YGNodeFreeRecursive(", StringComparison.Ordinal) ||
        line.StartsWith("YGConfigFree(", StringComparison.Ordinal))
    {
      return "";
    }

    if (line == "YGConfigRef config = YGConfigNew();")
    {
      return webFlexBasis
        ? "FlexConfig config = new() { EnabledExperiments = new ExperimentalFeatureSet().Set(ExperimentalFeature.WebFlexBasis, true) };"
        : "FlexConfig config = new();";
    }

    mMatch = Regex.Match(line, @"^YGNodeRef (\w+) = YGNodeNewWithConfig\(config\);$");
    if (mMatch.Success)
    {
      return $"FlexNode {mMatch.Groups[1].Value} = new(config);";
    }

    mMatch = Regex.Match(line, "^YGNodeSetContext\\((\\w+), \\(void\\*\\)\"(.*)\"\\);$");
    if (mMatch.Success)
    {
      return $"{mMatch.Groups[1].Value}.Context = \"{mMatch.Groups[2].Value}\";";
    }

    mMatch = Regex.Match(line, @"^YGNodeSetMeasureFunc\((\w+), &facebook::yoga::test::IntrinsicSizeMeasure\);$");
    if (mMatch.Success)
    {
      return $"{mMatch.Groups[1].Value}.SetMeasureFunc(IntrinsicSizeMeasure.Measure);";
    }

    mMatch = Regex.Match(line, @"^YGNodeInsertChild\((\w+), (\w+), (\d+)\);$");
    if (mMatch.Success)
    {
      return $"{mMatch.Groups[1].Value}.InsertChild({mMatch.Groups[2].Value}, {mMatch.Groups[3].Value});";
    }

    mMatch = Regex.Match(line, @"^YGNodeStyleSet(FlexDirection|JustifyContent|AlignItems|AlignSelf|AlignContent|PositionType|FlexWrap|Overflow|Display|Direction|BoxSizing)\((\w+), YG(\w+)\);$");
    if (mMatch.Success)
    {
      string prop = mMatch.Groups[1].Value;
      string node = mMatch.Groups[2].Value;
      string? enumValue = TranslateEnumValue(prop, mMatch.Groups[3].Value);
      return enumValue is null ? null : $"{node}.Style.{prop} = {enumValue};";
    }

    mMatch = Regex.Match(line, @"^YGNodeStyleSet(Min|Max)?(Width|Height)(Percent|Auto|MaxContent|FitContent|Stretch)?\((\w+)(?:, ([\w.+-]+))?\);$");
    if (mMatch.Success)
    {
      string method = mMatch.Groups[1].Value switch
      {
        "Min" => "SetMinDimension",
        "Max" => "SetMaxDimension",
        _ => "SetDimension",
      };
      string axis = mMatch.Groups[2].Value;
      string? value = SizeLengthValue(mMatch.Groups[3].Value, mMatch.Groups[5].Value);
      return value is null ? null : $"{mMatch.Groups[4].Value}.Style.{method}(Dimension.{axis}, {value});";
    }

    mMatch = Regex.Match(line, @"^YGNodeStyleSetFlexBasis(Percent|Auto|MaxContent|FitContent|Stretch)?\((\w+)(?:, ([\w.+-]+))?\);$");
    if (mMatch.Success)
    {
      string? value = SizeLengthValue(mMatch.Groups[1].Value, mMatch.Groups[3].Value);
      return value is null ? null : $"{mMatch.Groups[2].Value}.Style.FlexBasis = {value};";
    }

    mMatch = Regex.Match(line, @"^YGNodeStyleSet(FlexGrow|FlexShrink|Flex|AspectRatio)\((\w+), ([\w.+-]+)\);$");
    if (mMatch.Success)
    {
      string? value = FloatLiteral(mMatch.Groups[3].Value);
      return value is null ? null : $"{mMatch.Groups[2].Value}.Style.{mMatch.Groups[1].Value} = {value};";
    }

    mMatch = Regex.Match(line, @"^YGNodeStyleSet(Margin|Padding|Border|Position)(Percent|Auto)?\((\w+), YGEdge(\w+)(?:, ([\w.+-]+))?\);$");
    if (mMatch.Success)
    {
      string prop = mMatch.Groups[1].Value;
      string? value = LengthValue(mMatch.Groups[2].Value, mMatch.Groups[5].Value);
      return value is null || !Enum.IsDefined(typeof(Edge), mMatch.Groups[4].Value)
        ? null : $"{mMatch.Groups[3].Value}.Style.Set{prop}(Edge.{mMatch.Groups[4].Value}, {value});";
    }

    mMatch = Regex.Match(line, @"^YGNodeStyleSetGap(Percent)?\((\w+), YGGutter(\w+), ([\w.+-]+)\);$");
    if (mMatch.Success)
    {
      string? value = LengthValue(mMatch.Groups[1].Value, mMatch.Groups[4].Value);
      return value is null || !Enum.IsDefined(typeof(Gutter), mMatch.Groups[3].Value)
        ? null : $"{mMatch.Groups[2].Value}.Style.SetGap(Gutter.{mMatch.Groups[3].Value}, {value});";
    }

    mMatch = Regex.Match(line, @"^YGNodeCalculateLayout\((\w+), ([\w.+-]+), ([\w.+-]+), YGDirection(LTR|RTL)\);$");
    if (mMatch.Success)
    {
      string? width = FloatLiteral(mMatch.Groups[2].Value);
      string? height = FloatLiteral(mMatch.Groups[3].Value);
      return width is null || height is null
        ? null
        : $"CalculateLayout.Calculate({mMatch.Groups[1].Value}, {width}, {height}, Direction.{mMatch.Groups[4].Value});";
    }

    mMatch = Regex.Match(line, @"^ASSERT_FLOAT_EQ\(([\w.+-]+), YGNodeLayoutGet(Left|Top|Right|Bottom|Width|Height)\((\w+)\)\);$");
    if (mMatch.Success)
    {
      string? expected = FloatLiteral(mMatch.Groups[1].Value);
      if (expected is null)
      {
        return null;
      }

      string accessor = mMatch.Groups[2].Value switch
      {
        "Width" => "GetDimension(Dimension.Width)",
        "Height" => "GetDimension(Dimension.Height)",
        var edge => $"GetPosition(PhysicalEdge.{edge})",
      };
      return $"{mMatch.Groups[3].Value}.Layout.{accessor}.ShouldBe({expected});";
    }

    return null;
  }

  private static string? SizeLengthValue(string suffix, string value) => suffix switch
  {
    "Percent" => FloatLiteral(value) is string p ? $"StyleSizeLength.Percent({p})" : null,
    "Auto" => "StyleSizeLength.Auto",
    "MaxContent" => "StyleSizeLength.MaxContent",
    "FitContent" => "StyleSizeLength.FitContent",
    "Stretch" => "StyleSizeLength.Stretch",
    "" => value == "YGUndefined"
      ? "StyleSizeLength.Undefined"
      : FloatLiteral(value) is string v ? $"StyleSizeLength.Points({v})" : null,
    _ => null,
  };

  private static string? LengthValue(string suffix, string value) => suffix switch
  {
    "Percent" => FloatLiteral(value) is string p ? $"StyleLength.Percent({p})" : null,
    "Auto" => "StyleLength.Auto",
    "" => value == "YGUndefined"
      ? "StyleLength.Undefined"
      : FloatLiteral(value) is string v ? $"StyleLength.Points({v})" : null,
    _ => null,
  };

  private static string? FloatLiteral(string token)
  {
    if (token == "YGUndefined")
    {
      return "float.NaN";
    }

    string number = token.EndsWith('f', StringComparison.OrdinalIgnoreCase) ? token[..^1] : token;
    return float.TryParse(number, System.Globalization.CultureInfo.InvariantCulture, out _) ? $"{number}f" : null;
  }

  private static string? TranslateEnumValue(string property, string ygValue)
  {
    Type? type = property switch
    {
      "FlexDirection" => typeof(FlexDirection),
      "JustifyContent" => typeof(Justify),
      "AlignItems" or "AlignSelf" or "AlignContent" => typeof(Align),
      "PositionType" => typeof(PositionType),
      "FlexWrap" => typeof(Wrap),
      "Overflow" => typeof(Overflow),
      "Display" => typeof(Display),
      "Direction" => typeof(Direction),
      "BoxSizing" => typeof(BoxSizing),
      _ => null,
    };

    if (type is null || !ygValue.StartsWith(type.Name, StringComparison.Ordinal))
    {
      return null;
    }

    string member = ygValue[type.Name.Length..];
    return Enum.IsDefined(type, member) ? $"{type.Name}.{member}" : null;
  }

  private static string RenameNodes(string line) =>
    NodeNameRegex().Replace(line, match =>
    {
      string[] parts = match.Value.Split('_');
      return parts[0] + string.Concat(parts.Skip(1).Select(p => char.ToUpperInvariant(p[0]) + p[1..])) + "Node";
    });

  [GeneratedRegex(@"\broot\d*(?:_child\d+)*\b")]
  private static partial Regex NodeNameRegex();

  [GeneratedRegex(@"^TEST\(YogaTest, (\w+)\) \{$")]
  private static partial Regex TestStartRegex();
}
