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
#endregion

#region Design
// ScriptContext switches to the repo root and restores the directory on dispose.
// DotNet.Tool().Run has no working-directory option, so the script changes into the
// test project directory before running fixie; ScriptContext restores it.
#endregion

using TimeWarp.Amuru;
using static System.Console;

using ScriptContext scriptContext = ScriptContext.FromRelativePath("..");

WriteLine($"Script location: {scriptContext.ScriptDirectory}");
WriteLine($"Working from: {Directory.GetCurrentDirectory()}");

WriteLine("\nRestoring dotnet tools...");
await DotNet.Tool().Restore().RunAsync();

WriteLine("\nRunning TimeWarp.Flexbox tests...");
Directory.SetCurrentDirectory("./test/timewarp-flexbox-tests");
await DotNet.Tool().Run("fixie")
  .WithArguments([.. args])
  .RunAsync();

WriteLine("\nAll tests passed!");
