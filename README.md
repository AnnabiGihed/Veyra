# Veyra

Veyra is a health-routine planner for Belgium with an ASP.NET Core
API, an Android MAUI app, and a Blazor admin app. It uses Pivot.Framework
and Radzen.

Status: Experimental. Owner: [@AnnabiGihed](https://github.com/AnnabiGihed).
Version 1.0 runs on the server, and the Android app is on the
[Releases page](https://github.com/AnnabiGihed/Veyra/releases). Not every
[check on a real phone](docs/how-to/test-on-a-phone.md) is done; see also
[how to publish a release](docs/how-to/deploy-and-recover.md#publish-a-release).

Start the server hosts through Aspire from the repository root after setting up
the SDK and package access described in the
[contributor guide](CONTRIBUTING.md). Docker
must run, because Aspire starts PostgreSQL in a container and keeps its data
in a volume. In Development, the API creates the tables.

```powershell
$appHost = "src/Containers/Aspire/Hosting/Veyra.AppHost"
dotnet run --project $appHost --launch-profile http
```

The Aspire dashboard is at `http://localhost:17103`. In Visual Studio,
set `Veyra.AppHost` as the startup project and choose the `http` or
`https` profile. The HTTPS dashboard uses port 17100 and requires a
trusted development certificate. The dashboard links to the API reference,
also available at `http://localhost:17111/scalar` in Development.

Start with the [system documentation](docs/index.md),
[approved release scope](docs/reference/release-scope.md), or
[architecture decision records](docs/adr/README.md). The
[changelog](CHANGELOG.md) lists what changed. Data sources and their licences
are in the [third-party notices](THIRD-PARTY-NOTICES.md).

## Tooling deviations

[ADR-0015](docs/adr/0015-extend-the-region-spacing-waiver.md) sets two
deviations in `.editorconfig` until March 14, 2027:

- SA1514 is off for all C# source, because it conflicts with the Pivot region
  spacing. This extends [ADR-0014](docs/adr/0014-preserve-pivot-region-spacing.md).
- CA1716 no longer checks namespaces, because the `Shared` folders produce a
  name that it rejects.

The [SonarQube Cloud analysis](.github/workflows/sonarqube.yml) leaves the
Android platform code of `Veyra.Mobile` out of the coverage, because that code
runs on a phone only.
