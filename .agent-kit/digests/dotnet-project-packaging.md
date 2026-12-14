# dotnet-project-packaging (digest)

Maintain .NET project packaging and publish metadata. Use when creating projects, changing NuGet metadata, versioning libraries, or configuring application publish outputs.

- Set `IsPackable` intentionally: reusable libraries may be packages; application hosts and test projects usually are not.
- Keep shared author, repository, license, and version metadata in the existing central location.
- Use real project names and factual descriptions.
- Follow the repository's versioning scheme, including tag-derived versions; do not add per-project versions that override it.
- Keep dependency versions in central package management when enabled and use exact approved versions.
- Distinguish NuGet packaging from self-contained application publishing.
- Keep test projects marked as tests; preserve documentation/analyzer settings when adjusting publish artifacts.

Full skill with explanations and examples: `dotnet-project-packaging/SKILL.md` in the installed skill folder.
