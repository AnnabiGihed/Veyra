# Contributing to Veyra

Use Git and Python 3.12 or later to refresh the development configuration.
Maintainers with access to the shared configuration collection can check it out
next to Veyra. From the Veyra root, run the following commands. Adjust the script
and requirements paths if the collection is elsewhere.

```powershell
python -m pip install -r ../AI-Configuration/scripts/requirements.txt
python ../AI-Configuration/scripts/setup-project.py . --dry-run
python ../AI-Configuration/scripts/setup-project.py .
```

The installer remembers the selected tools and skill groups. It installs local
Git hooks and refreshes the generated project files. Use
[AGENTS.md](AGENTS.md) for the branch and review workflow and the Veyra stack
guidance.

## Solution prerequisites

- Install the .NET SDK pinned in [global.json](global.json). Install a
  compatible Android workload and Android SDK for the MAUI project.
- For a fresh restore of Pivot libraries, set
  `NuGetPackageSourceCredentials_pivot` in your environment using NuGet's
  `Username=<GitHub username>;Password=<package-read token>` format.
  Keep the token outside source control.
- Run `dotnet build Veyra.slnx` from the repository root to build the
  full solution. To build just the server hosts, target
  `src/Containers/Aspire/Hosting/Veyra.AppHost`.
- Use `dotnet workload restore Veyra.slnx` if the Android workload is
  missing. This command installs workloads for the selected SDK.
- Use the repository root as the Docker build context. Pass
  `--secret id=pivot_credentials,env=NuGetPackageSourceCredentials_pivot`
  when building the API or jobs image that restores Pivot packages.

Read the [approved scope](docs/reference/release-scope.md) and
[architecture decision records](docs/adr/README.md) before scaffolding.
Use the [development and verification guide](docs/how-to/develop-and-verify.md)
to plan the first implementation slices and their acceptance evidence.

## Commits and pull requests

Use Conventional Commits, for example `docs(system): document offline sync`.
Include the work-item ID when one exists. Use the branch and review rules in
[AGENTS.md](AGENTS.md). Squash merge into the base branch after independent
approval and required checks pass. The pull request author leaves the merge to
an authorized reviewer or maintainer.

## Security reports

Contact the maintainer privately through an existing trusted channel. If you
need a private contact route, open a [GitHub issue][issues] requesting one and
leave out security details, reproduction steps, and affected user data.

[issues]: https://github.com/AnnabiGihed/Veyra/issues
