#region Purpose
// Builds and runs every sample under samples/ and checks the files a sample declares.
#endregion
#region Design
// SampleDiscovery finds each runfile and project under samples/.
// Each entry is built, then run, on every TFM it declares. No pin means one
// build and run on the TFM MSBuild resolves (Directory.Build.props for a project).
// Library projects are built only.
// dotnet build and dotnet run go through TimeWarp.Amuru Shell.Builder with a timeout.
// --artifacts-path keeps compile output in a temp directory. A sibling verify-samples.args
// may pass {out} and {outdir}; {out} must exist and be non-empty when the sample exits.
// The temp directory is deleted afterward so the working tree stays clean.
// A build error, non-zero exit, timeout, or missing output sets the process exit code,
// which stops dev workflow.
#endregion

namespace DevCli.Commands;

[NuruRoute("verify-samples", Description = "Build and run every sample")]
internal sealed class VerifySamplesCommand : ICommand<Unit>
{
  internal sealed class Handler : IRequestHandler<VerifySamplesCommand, Unit>
  {
    private static readonly TimeSpan BuildTimeout = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan RunTimeout = TimeSpan.FromMinutes(2);

    private readonly ITerminal Terminal;
    private CancellationToken CancellationToken;
    private string RepoRoot = null!;

    public Handler(ITerminal terminal)
    {
      Terminal = terminal;
    }

    public async ValueTask<Unit> Handle(VerifySamplesCommand command, CancellationToken ct)
    {
      _ = command;
      CancellationToken = ct;

      if (!FindRepoRoot())
      {
        return Unit.Value;
      }

      string samplesDirectory = Path.Combine(RepoRoot, "samples");
      if (!Directory.Exists(samplesDirectory))
      {
        Terminal.WriteErrorLine("verify-samples: samples/ does not exist.".Red());
        SetExitCode(1);
        return Unit.Value;
      }

      List<SampleEntry> samples = SampleDiscovery.Discover(samplesDirectory);
      if (samples.Count == 0)
      {
        Terminal.WriteErrorLine("verify-samples: samples/ has no runfiles or projects to verify.".Red());
        SetExitCode(1);
        return Unit.Value;
      }

      Terminal.WriteLine($"Verifying {samples.Count} sample(s)...");
      foreach (SampleEntry sampleEntry in samples)
      {
        CancellationToken.ThrowIfCancellationRequested();
        if (!await VerifySampleAsync(sampleEntry))
        {
          return Unit.Value;
        }
      }

      Terminal.WriteLine("\nSamples verified successfully!".Green());
      return Unit.Value;
    }

    private bool FindRepoRoot()
    {
      string? root = Git.FindRoot();
      if (root is null)
      {
        Terminal.WriteErrorLine("Error: could not find repository root.");
        SetExitCode(1);
        return false;
      }

      RepoRoot = root;
      return true;
    }

    private async Task<bool> VerifySampleAsync(SampleEntry sampleEntry)
    {
      if (sampleEntry.Frameworks.Length == 0)
      {
        return await VerifyFrameworkAsync(sampleEntry, framework: null);
      }

      foreach (string framework in sampleEntry.Frameworks)
      {
        if (!await VerifyFrameworkAsync(sampleEntry, framework))
        {
          return false;
        }
      }

      return true;
    }

    private async Task<bool> VerifyFrameworkAsync(SampleEntry sampleEntry, string? framework)
    {
      string relative = Path.GetRelativePath(RepoRoot, sampleEntry.EntryPath);
      string label = framework ?? "default TFM";
      string scratch = Path.Combine(Path.GetTempPath(), "timewarp-flexbox-verify-samples", Guid.NewGuid().ToString("N"));
      string artifactsPath = Path.Combine(scratch, "artifacts");
      string outputDirectory = Path.Combine(scratch, "output");
      string outputFile = Path.Combine(outputDirectory, "output.html");
      Directory.CreateDirectory(artifactsPath);
      Directory.CreateDirectory(outputDirectory);

      try
      {
        Terminal.WriteLine($"  Building {relative} ({label})...");
        CommandOutput buildCommandOutput = await RunDotNetAsync(BuildArguments(sampleEntry, framework, artifactsPath), BuildTimeout);
        if (!AcceptProcess(buildCommandOutput, relative, label, "build", BuildTimeout))
        {
          return false;
        }

        if (!sampleEntry.RunAfterBuild)
        {
          Terminal.WriteLine($"  Built {relative} ({label}); library projects are not run.");
          return true;
        }

        string[] applicationArguments = SampleDiscovery.BindArguments(
          sampleEntry.ArgumentTemplate,
          outputFile,
          outputDirectory,
          out string[] expectedOutputs);
        Terminal.WriteLine($"  Running {relative} ({label})...");
        CommandOutput runCommandOutput = await RunDotNetAsync(RunArguments(sampleEntry, framework, artifactsPath, applicationArguments), RunTimeout);
        if (!AcceptProcess(runCommandOutput, relative, label, "run", RunTimeout))
        {
          return false;
        }

        if (!CheckOutputs(relative, label, expectedOutputs))
        {
          return false;
        }

        string outputNote = expectedOutputs.Length == 0
          ? string.Empty
          : $", checked {expectedOutputs.Length} output file(s)";
        Terminal.WriteLine($"  {relative} ({label}) ok{outputNote}");
        return true;
      }
      finally
      {
        DeleteScratch(scratch);
      }
    }

    private Task<CommandOutput> RunDotNetAsync(List<string> arguments, TimeSpan timeout)
    {
      return DotNet.Builder()
        .WithArguments([.. arguments])
        .WithWorkingDirectory(RepoRoot)
        .WithNoValidation()
        .WithTimeout(timeout)
        .CaptureAsync(CancellationToken);
    }

    private bool AcceptProcess(CommandOutput commandOutput, string relative, string label, string action, TimeSpan timeout)
    {
      if (commandOutput.TimedOut)
      {
        int seconds = (int)timeout.TotalSeconds;
        Terminal.WriteErrorLine($"verify-samples: {relative} ({label}) {action} timed out after {seconds}s.".Red());
        WriteToolOutput(commandOutput);
        SetExitCode(CommandResult.TimeoutExitCode);
        return false;
      }

      if (!commandOutput.Success)
      {
        Terminal.WriteErrorLine($"verify-samples: {relative} ({label}) {action} failed (exit {commandOutput.ExitCode}).".Red());
        WriteToolOutput(commandOutput);
        SetExitCode(commandOutput.ExitCode == 0 ? 1 : commandOutput.ExitCode);
        return false;
      }

      return true;
    }

    private bool CheckOutputs(string relative, string label, string[] expectedOutputs)
    {
      foreach (string expected in expectedOutputs)
      {
        if (!File.Exists(expected) || new FileInfo(expected).Length == 0)
        {
          Terminal.WriteErrorLine($"verify-samples: {relative} ({label}) did not write expected output {expected}.".Red());
          SetExitCode(1);
          return false;
        }
      }

      return true;
    }

    private void WriteToolOutput(CommandOutput commandOutput)
    {
      if (!string.IsNullOrWhiteSpace(commandOutput.Combined))
      {
        Terminal.WriteErrorLine(commandOutput.Combined);
      }
    }

    private void DeleteScratch(string scratch)
    {
      try
      {
        if (Directory.Exists(scratch))
        {
          Directory.Delete(scratch, recursive: true);
        }
      }
      catch (IOException ioException)
      {
        Terminal.WriteLine($"Could not delete {scratch}: {ioException.Message}".Yellow());
      }
    }

    private static void SetExitCode(int exitCode)
    {
      NuruCallContext.CurrentExitCode = exitCode;
      Environment.ExitCode = exitCode;
    }

    private static List<string> BuildArguments(SampleEntry sampleEntry, string? framework, string artifactsPath)
    {
      List<string> arguments =
      [
        "build", sampleEntry.EntryPath,
        "-c", "Release",
        "--artifacts-path", artifactsPath,
        "-p:GeneratePackageOnBuild=false",
        "-v", "q"
      ];
      AppendFramework(arguments, framework);
      return arguments;
    }

    private static List<string> RunArguments(SampleEntry sampleEntry, string? framework, string artifactsPath, string[] applicationArguments)
    {
      List<string> arguments =
      [
        "run",
        sampleEntry.IsRunfile ? "--file" : "--project",
        sampleEntry.EntryPath,
        "-c", "Release",
        "--artifacts-path", artifactsPath,
        "--no-build",
        "--no-launch-profile"
      ];
      AppendFramework(arguments, framework);
      if (applicationArguments.Length > 0)
      {
        arguments.Add("--");
        arguments.AddRange(applicationArguments);
      }

      return arguments;
    }

    private static void AppendFramework(List<string> arguments, string? framework)
    {
      if (framework is null)
      {
        return;
      }

      arguments.Add("-f");
      arguments.Add(framework);
    }
  }
}
