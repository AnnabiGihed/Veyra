# Veyra

Veyra is a planned health-routine planner for Belgium with an ASP.NET Core
API, an Android MAUI app, and a Blazor admin app. It uses Pivot.Framework
and Radzen.

Status: Experimental. Owner: [@AnnabiGihed](https://github.com/AnnabiGihed).
The [solution](Veyra.slnx) contains the project skeletons. Start the server
hosts through Aspire from the repository root after setting up the SDK and
package access described in the [contributor guide](CONTRIBUTING.md).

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
[architecture decision records](docs/adr/README.md).

## Tooling deviations

The [SA1514 waiver](docs/adr/0014-preserve-pivot-region-spacing.md) preserves
Pivot region spacing in specific bootstrap files until March 14, 2027.
