# Work — task 168

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-flexbox (filter TimeWarp.Nuru*).
- TimeWarp.Nuru 4.0.0-beta.21 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- TimeWarp.Nuru.DevCli 4.0.0-beta.21 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- Every outdated pin is dev-only. Bump them.
- Do not change <Version> in source/Directory.Build.props.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`; apply shipped code fixes with `ganda repo fix <ID>`; hand-fix the rest (never auto-fix ids that delete text, e.g. TWA0053).
- Edit Directory.Packages.props in this repo only.
