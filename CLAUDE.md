# Clearr for Jellyfin — notes for Claude

The Jellyfin plugin edition of Clearr. Almost all logic and the UI live in Clearr itself, included here as the
submodule `external/clearr` (github.com/samuelcomplex/clearr): **read `external/clearr/CLAUDE.md` first** —
its rules (testing, deletion safety, verifying every workflow in both repos, commit style) apply here too.

- Change shared code in the Clearr repo, not in `external/clearr`. This repo's "Sync with Clearr and release"
  workflow pulls new Clearr commits every 6 hours (and on pushes to `src/**`), tests, builds against Jellyfin
  10.11, packages, updates `manifest.json` and pushes — that is the release. Don't release by hand unasked.
- Plugin-specific code: `src/Jellyfin.Plugin.Clearr` (`Api/ClearrController.cs`, `ClearrHost.cs`, the cleanup
  task, `JellyfinInternalSource`, `configPage.html`).
- Tests: `dotnet run --project tests/PluginTests` (add `-p:UseStubs=true` where NuGet isn't reachable).
- Lint (as in CI, real packages + analyzers, warnings = errors):
  `dotnet build src/Jellyfin.Plugin.Clearr -c Release -p:ContinuousIntegrationBuild=true`
- Name clash: inside the plugin use `global::Clearr.Core.RootFolders`.
