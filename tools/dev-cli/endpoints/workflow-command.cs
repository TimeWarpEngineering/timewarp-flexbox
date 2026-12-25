#region Purpose
// Executes the full CI/CD workflow
// For PR/push:  classify -> clean -> build -> verify-samples -> test
// For release: validate tag -> download successful master push packages -> verify -> push -> notify
#endregion
#region Design
// Only dev build packs the Release DLL. Sample builds and AOT publish disable
// GeneratePackageOnBuild. After the AOT smoke test, CI checks the packaged DLL
// against the test output before upload. A release promotes that artifact in a fresh
// directory so local build outputs cannot enter the package set.
// The timewarp-software dispatch is best-effort: a failure must never fail
// a release that already pushed (the site rebuilds nightly regardless).
// Classify is the shared PullRequestBuildClassifier (TimeWarp.Nuru.DevCli).
// On a pull request that changes only non-build paths (kanban, documentation,
// ...) it prints its message and the run exits 0. Other non-release events build.
// workflow.yml has no paths filter on pull_request, so every pull request
// reports CI. On a skip, requires_build=false goes to GITHUB_OUTPUT so the
// workflow's coverage upload and AOT smoke steps skip too. Packed and
// non-default build roots are declared in .tools/timewarp/dev-cli/dev.jsonc under
// pullRequestBuild.buildPaths. Task 160.
// GITHUB_OUTPUT is the GitHub Actions step output file; it is absent on a local run.
// bin/dev is a local self-install artifact and is not committed, so in CI (or before
// self-install) a step falls back to running the CLI as a runfile.
// GH_TOKEN reads this repository's runs. Only the site dispatch uses REBUILD_TOKEN.
#endregion

namespace DevCli.Commands;

[NuruRoute("workflow", Description = "Execute full CI/CD workflow")]
internal sealed class WorkflowCommand : ICommand<Unit>
{
  [Option("api-key", Description = "NuGet API key for publishing (from OIDC Trusted Publishing)")]
  public string? ApiKey { get; set; }

  internal sealed class Handler : IRequestHandler<WorkflowCommand, Unit>
  {
    private const string PackageId = "TimeWarp.Flexbox";

    private readonly ITerminal Terminal;
    private readonly IPackableProjectService PackableProjectService;
    private CancellationToken CancellationToken;
    private string RepoRoot = null!;
    private string DevBin = null!;

    public Handler(ITerminal terminal, IPackableProjectService packableProjectService)
    {
      Terminal = terminal;
      PackableProjectService = packableProjectService;
    }

    public async ValueTask<Unit> Handle(WorkflowCommand command, CancellationToken ct)
    {
      CancellationToken = ct;

      string? eventName = Environment.GetEnvironmentVariable("GITHUB_EVENT_NAME");
      bool isRelease = eventName == "release" || !string.IsNullOrEmpty(command.ApiKey);

      if (!FindRepoRoot(isRelease))
      {
        return Unit.Value;
      }

      if (isRelease)
      {
        await PromoteAsync(command.ApiKey);
        return Unit.Value;
      }

      PullRequestBuildDecision pullRequestBuildDecision = await PullRequestBuildClassifier.DecideAsync(RepoRoot, ct);
      Terminal.WriteLine(pullRequestBuildDecision.Message);
      if (!pullRequestBuildDecision.RequiresBuild)
      {
        await WriteSkipOutputAsync();
        return Unit.Value;
      }

      if (!await RunStepAsync("clean", "Clean failed!"))
      {
        return Unit.Value;
      }

      if (!await RunStepAsync("build", "Build failed!"))
      {
        return Unit.Value;
      }

      if (!await RunStepAsync("verify-samples", "Sample verification failed!"))
      {
        return Unit.Value;
      }

      if (!await RunStepAsync("test", "Tests failed!"))
      {
        return Unit.Value;
      }

      Terminal.WriteLine("\nWorkflow completed successfully!".Green());
      return Unit.Value;
    }

    private bool FindRepoRoot(bool isRelease)
    {
      string? root = Git.FindRoot();
      if (root is null)
      {
        Terminal.WriteErrorLine("Error: could not find repository root.");
        Environment.ExitCode = 1;
        return false;
      }

      RepoRoot = root;
      DevBin = Path.Combine(RepoRoot, "bin", "dev");
      Terminal.WriteLine(isRelease ? "Starting release workflow..." : "Starting CI workflow...");
      return true;
    }

    private async Task WriteSkipOutputAsync()
    {
      string? outputPath = Environment.GetEnvironmentVariable("GITHUB_OUTPUT");
      if (!string.IsNullOrEmpty(outputPath))
      {
        await File.AppendAllTextAsync(outputPath, "requires_build=false\n", CancellationToken);
      }
    }

    private async Task<bool> RunStepAsync(string subcommand, string failureMessage)
    {
      string[] runner = File.Exists(DevBin)
        ? [DevBin, subcommand]
        : ["dotnet", Path.Combine(RepoRoot, "tools", "dev-cli", "dev.cs"), subcommand];

      int exitCode = await Shell.Builder(runner[0])
        .WithArguments(runner[1..])
        .WithWorkingDirectory(RepoRoot)
        .WithNoValidation()
        .RunAsync(CancellationToken);

      if (exitCode != 0)
      {
        Terminal.WriteErrorLine(failureMessage.Red());
        Environment.ExitCode = exitCode;
        return false;
      }

      return true;
    }

    private async Task PromoteAsync(string? apiKey)
    {
      if (string.IsNullOrWhiteSpace(apiKey))
      {
        Fail("A release requires --api-key.");
        return;
      }

      string? version = PropsVersionReader.Read(RepoRoot);
      TagAssertionResult tagAssertionResult = TagAssertion.Validate(Environment.GetEnvironmentVariable("GITHUB_REF_NAME"), version);
      if (!tagAssertionResult.IsValid || version is null)
      {
        Fail($"Invalid release tag: {tagAssertionResult.Error}");
        return;
      }

      string? sha = Environment.GetEnvironmentVariable("GITHUB_SHA");
      if (string.IsNullOrWhiteSpace(sha))
      {
        Fail("A release requires GITHUB_SHA.");
        return;
      }

      if (!await RunStepAsync("check-version", "Version check failed!"))
      {
        return;
      }

      DirectoryInfo directoryInfo = Directory.CreateTempSubdirectory();
      try
      {
        if (!await DownloadAsync(sha, directoryInfo.FullName))
        {
          return;
        }

        IReadOnlyList<PackableProject> projects = await PackableProjectService.GetPackableProjectsAsync(RepoRoot, CancellationToken);
        string[] packages = Directory.GetFiles(directoryInfo.FullName, "*.nupkg", SearchOption.AllDirectories);
        string[] names = [.. packages.Select(path => Path.GetRelativePath(directoryInfo.FullName, path))];
        PackageSetVerification packageSetVerification = CiRunPromotion.VerifyPackageSet(names, projects, version);
        if (!packageSetVerification.IsMatch || packages.Length == 0)
        {
          Fail($"Package mismatch. Missing [{string.Join(", ", packageSetVerification.Missing)}], unexpected [{string.Join(", ", packageSetVerification.Unexpected)}].");
          return;
        }

        if (await PushAsync(apiKey, packages))
        {
          await NotifySoftwareSiteAsync(version);
          Terminal.WriteLine("\nRelease workflow completed successfully!".Green());
        }
      }
      finally
      {
        directoryInfo.Delete(recursive: true);
      }
    }

    private async Task<bool> DownloadAsync(string sha, string destination)
    {
      CommandOutput runsCommandOutput = await Gh.Run().List()
        .WithWorkflow("workflow.yml")
        .WithBranch("master")
        .WithEvent("push")
        .WithCommit(sha)
        .WithStatus("success")
        .WithJson("databaseId", "event", "headSha", "createdAt")
        .WithNoValidation()
        .CaptureAsync(CancellationToken);

      if (!runsCommandOutput.Success)
      {
        return Fail($"Could not list CI runs: {runsCommandOutput.Stderr}");
      }

      List<CiRunSummary>? candidates = JsonSerializer.Deserialize(runsCommandOutput.Stdout, DevCliJsonContext.Default.ListCiRunSummary);
      foreach (CiRunSummary ciRunSummary in CiRunPromotion.OrderCandidateRuns(candidates ?? [], sha))
      {
        CommandOutput artifactsCommandOutput = await Gh.Api($"repos/{{owner}}/{{repo}}/actions/runs/{ciRunSummary.DatabaseId}/artifacts")
          .WithNoValidation()
          .CaptureAsync(CancellationToken);

        if (!artifactsCommandOutput.Success)
        {
          return Fail($"Could not list artifacts for run {ciRunSummary.DatabaseId}: {artifactsCommandOutput.Stderr}");
        }

        RunArtifactListResponse? runArtifactListResponse = JsonSerializer.Deserialize(artifactsCommandOutput.Stdout, DevCliJsonContext.Default.RunArtifactListResponse);
        RunArtifact? runArtifact = CiRunPromotion.SelectPackagesArtifact(runArtifactListResponse?.Artifacts ?? []).RunArtifact;
        if (runArtifact is null)
        {
          continue;
        }

        Terminal.WriteLine($"Downloading {runArtifact.Name} from CI run {ciRunSummary.DatabaseId} at {sha}");
        int exitCode = await Gh.Run().Download(ciRunSummary.DatabaseId.ToString(System.Globalization.CultureInfo.InvariantCulture))
          .WithName(runArtifact.Name)
          .WithDirectory(destination)
          .WithNoValidation()
          .RunAsync(CancellationToken);

        return exitCode == 0 || Fail($"Could not download {runArtifact.Name}.");
      }

      return Fail($"No live Packages-* artifact from successful master push CI at {sha}. Re-run CI.");
    }

    private bool Fail(string message)
    {
      Terminal.WriteErrorLine(message.Red());
      Environment.ExitCode = 1;
      return false;
    }

    private async Task<bool> PushAsync(string apiKey, string[] packages)
    {
      Terminal.WriteLine("\nPushing packages to NuGet...");

      foreach (string package in packages)
      {
        string packageName = Path.GetFileName(package);
        Terminal.WriteLine($"  Pushing {packageName}...");

        int exitCode = await DotNet.NuGet()
          .WithWorkingDirectory(RepoRoot)
          .Push(package)
          .WithSource("https://api.nuget.org/v3/index.json")
          .WithApiKey(apiKey)
          .WithSkipDuplicate()
          .WithNoValidation()
          .RunAsync(CancellationToken);

        if (exitCode != 0)
        {
          Terminal.WriteErrorLine($"NuGet push failed: {packageName}".Red());
          Environment.ExitCode = exitCode;
          return false;
        }
      }

      Terminal.WriteLine("Packages pushed to NuGet.org".Green());
      return true;
    }

    private async Task NotifySoftwareSiteAsync(string version)
    {
      Terminal.WriteLine("\nNotifying timewarp-software to rebuild the site...");
      string? token = Environment.GetEnvironmentVariable("REBUILD_TOKEN");
      if (string.IsNullOrWhiteSpace(token))
      {
        Terminal.WriteLine("No rebuild token. The site will rebuild nightly.".Yellow());
        return;
      }

      int exitCode = await Gh.Api("repos/TimeWarpEngineering/timewarp-software/dispatches")
        .WithEnvironmentVariable("GH_TOKEN", token)
        .WithRawField("event_type", "rebuild")
        .WithRawField("client_payload[package]", PackageId)
        .WithRawField("client_payload[version]", version)
        .WithWorkingDirectory(RepoRoot)
        .WithNoValidation()
        .RunAsync(CancellationToken);

      if (exitCode == 0)
      {
        Terminal.WriteLine("timewarp-software rebuild dispatched".Green());
      }
      else
      {
        Terminal.WriteLine("Could not dispatch timewarp-software rebuild (non-fatal; the site rebuilds nightly)".Yellow());
      }
    }
  }
}
