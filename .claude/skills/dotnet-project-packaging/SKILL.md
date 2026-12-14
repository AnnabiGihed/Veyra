---
name: dotnet-project-packaging
description: Maintain .NET project packaging and publish metadata. Use when creating projects, changing NuGet metadata, versioning libraries, or configuring application publish outputs.
---

# .NET project packaging

Inspect the repository's build props, central package versions, license, release process, and project roles first.
Apply `framework-selection` before adding framework-dependent package references.

- Set `IsPackable` intentionally: reusable libraries may be packages; application hosts and test projects usually are not.
- Keep shared author, repository, license, and version metadata in the existing central location.
- Use real project names and factual descriptions. Never assign an author or license from an example.
- Follow the repository's versioning scheme, including tag-derived versions; do not add per-project versions that override it.
- Keep dependency versions in central package management when enabled and use exact approved versions.
- Distinguish NuGet packaging from self-contained application publishing. Select target RIDs from supported platforms.
- Keep test projects marked as tests; preserve documentation/analyzer settings when adjusting publish artifacts.

After changes, inspect evaluated properties with `dotnet msbuild <project.csproj> -getProperty:PackageId,Version,IsPackable,Description`.
Build affected projects. For package changes, inspect the produced archive; for application changes, inspect and
start the published output on a supported platform. Record checks that could not run.
