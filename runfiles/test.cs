#!/usr/bin/env -S dotnet --
#:property TreatWarningsAsErrors=false
#:property CodeAnalysisTreatWarningsAsErrors=false
#:package TimeWarp.Amuru
#:package TimeWarp.Amuru.Tools
#:property EnablePreviewFeatures=true
#:property NoWarn=CA1303;CA2007;RS0030

#region Purpose
// Run TimeWarp.Flexbox tests using Fixie
// Usage: ./runfiles/test.cs [filter]
// Example: ./runfiles/test.cs
// Example: ./runfiles/test.cs --tests FlexValueTests.*
// Runner smoke test (37 tests, exit 0): ./runfiles/test.cs --tests 'TimeWarp.Flexbox.Tests.YGValueTests.*'
#endregion

#region Design
// ScriptContext switches to the repo root and restores the directory on dispose.
// Fixie runs from the test project directory. Its exit code is the script's exit code,
// so a failing or misinvoked run fails the script instead of printing success.
#endregion

using TimeWarp.Amuru;
using static System.Console;

using ScriptContext scriptContext = ScriptContext.FromRelativePath("..");

WriteLine($"Script location: {scriptContext.ScriptDirectory}");
WriteLine($"Working from: {Directory.GetCurrentDirectory()}");

WriteLine("\nRestoring dotnet tools...");
await DotNet.Tool().Restore().RunAsync();

WriteLine("\nRunning TimeWarp.Flexbox tests...");
int exitCode = await DotNet.Tool()
  .WithWorkingDirectory("./test/timewarp-flexbox-tests")
  .Run("fixie")
  .WithArguments([.. args])
  .RunAsync();

if (exitCode != 0)
{
  WriteLine($"\nTests failed (fixie exit code {exitCode}).");
  return exitCode;
}

WriteLine("\nAll tests passed!");
return 0;
