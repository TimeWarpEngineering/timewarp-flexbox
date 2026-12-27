## Session

- Implementation under ganda task work 200 on 2026-12-28 for wave 20261227T201055Z-924303.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T20:34:33Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 58a454fa-c3e2-470d-b5b4-fae01ca6e504, max-turns 80, artifacts verdict.json — 2026-12-27T20:36:03Z

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-flexbox.
- Filter: TimeWarp.*
- Outdated:
- TimeWarp.Amuru 3.0.0-beta.18 -> 3.0.0-beta.19 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Amuru.Tools 3.0.0-beta.18 -> 3.0.0-beta.19 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Terminal 2.0.0-beta.10 -> 2.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Build.Tasks 2.0.1-beta.4 -> 2.0.1-beta.5 (dev-only: PrivateAssets=all on Directory.Build.props)
- TimeWarp.Nuru 4.0.0-beta.30 -> 4.0.0-beta.31 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Nuru.DevCli 4.0.0-beta.30 -> 4.0.0-beta.31 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.SourceGenerators 1.0.0-beta.23 -> 1.0.0-beta.24 (dev-only: PrivateAssets=all on Directory.Build.props)
- Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
- Edit Directory.Packages.props in this repo only.

## Spec corrections

- Original line was “Edit Directory.Packages.props in this repo only.” All package edits stayed there. The task’s diagnostic repair instruction also required a one-line dev CLI change for CS1503 when the audit compiled the new Amuru API.

## Results

Updated seven development-only TimeWarp dependencies and kept Flexbox at 2.0.0-beta.6. The workflow command now passes the numeric GitHub Actions run ID directly to Amuru when downloading a package artifact.

### How to validate

- Smoke — Run `dotnet run --file tools/dev-cli/dev.cs -- self-install` and `./bin/dev workflow --help`. Both passed.
- Expect — The CLI installs and shows the workflow command with its optional API key. This check does not trigger a release or download artifacts.
- `./bin/dev build` passed with zero warnings and errors on both the package update and the repaired CLI tree.
- No test files changed or reference WorkflowCommand or CiRunPromotion. CI runs the full suite.
- `ganda repo fix CS1503 --dry-run` offered zero edits for the CLI compilation failure, so the obsolete string conversion was removed by hand.
- `ganda repo audit --fix` initially failed verify-build on CS1503. After the repair, 47 checks passed and none failed. Warnings covered the project URL returning 404, OIDC permissions and four unmatched documentation paths.

### Review disposition

- Round 1, effort 1, roster `general` (Claude Opus 5.6). Reviewed at 310b8462c6325847b23db794c03dc439e87f6e56.
- Disposition: clean, 0 open. Counts: bug 0, suggestion 0, nit 1 fixed.
- M1 (nit, fixed): the results above left out a third product edit. `BannedSymbols.txt` line 3 now names the `tw-amuru` skill instead of `amuru`. The new text matches the ganda audit baseline (`audit-check-constants.cs`, `ProcessGuidance`). It changes only the diagnostic's message; `ProcessStartInfo` stays banned.
- Review files: `review/review-framework.md` and `review/round-1/`.

## Review

- Round 1: Done
