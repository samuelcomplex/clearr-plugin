# Contributing to Clearr for Jellyfin

Almost everything (the rules for what gets cleared, the UI, the translations and the safety tests) lives in
[Clearr](https://github.com/samuelcomplex/clearr), which this plugin includes as the `external/clearr` submodule.
Changes to those belong there; read [Clearr's CONTRIBUTING.md](https://github.com/samuelcomplex/clearr/blob/main/CONTRIBUTING.md).
The plugin picks up new Clearr versions by itself.

Changes to the plugin itself (`src/Jellyfin.Plugin.Clearr`: the Jellyfin API, scheduled tasks, config page) go here.

## Before you open a pull request

```sh
git submodule update --init
dotnet run --project tests/PluginTests                                     # plugin tests
dotnet build src/Jellyfin.Plugin.Clearr -c Release -p:ContinuousIntegrationBuild=true   # warnings are errors
```

Without access to NuGet, add `-p:UseStubs=true` to build against the bundled stand-ins for Jellyfin's packages.

**New features and bug fixes come with automated tests** in the same pull request (a bug fix with a test that fails
without it). Every pull request must pass the checks (tests, lint, CodeQL) before it's merged.

Bugs and ideas: [open an issue](https://github.com/samuelcomplex/clearr-plugin/issues). Security problems: see
[SECURITY.md](SECURITY.md).
