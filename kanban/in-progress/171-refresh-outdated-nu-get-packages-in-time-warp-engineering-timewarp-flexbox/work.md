# Work — task 171

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-flexbox (filter TimeWarp*).
- Bump TimeWarp.Terminal 2.0.0-beta.8 -> 2.0.0-beta.9 (dev-only: tools/dev-cli/Directory.Build.props).
- Bump TimeWarp.Build.Tasks 2.0.1-beta.3 -> 2.0.1-beta.4 (dev-only: PrivateAssets=all on Directory.Build.props).
- Bump TimeWarp.SourceGenerators 1.0.0-beta.22 -> 1.0.0-beta.23 (dev-only: PrivateAssets=all on Directory.Build.props).
- Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump.
- For each new diagnostic id run `ganda repo fix <ID> --dry-run`; when it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff.
- Hand-fix only the ids it reports with no code fix and the sites it leaves; hand-fix ids whose fix deletes text (TWA0053).
- Edit Directory.Packages.props in this repo only.
