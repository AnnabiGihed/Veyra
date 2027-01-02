# Develop and verify Veyra

The [solution](../../Veyra.slnx) holds the API, the admin web, the jobs worker
and the Android app. The three server hosts run with PostgreSQL. The Android
app starts on its own.
See the [contributor guide](../../CONTRIBUTING.md) for SDK and restore setup.

## Solution layout

- `src/Core/` contains Domain, Application and IntegrationEvents.
  Application depends inward on the other two. They have no host reference.
- `src/Infrastructure/` contains Infrastructure and
  Persistence.EntityFrameworkCore. Both depend on application contracts.
- `src/Containers/` contains the API, jobs, admin web, Android app, shared UI
  and view-model libraries, and local Aspire orchestration.
- `test/` mirrors the source structure.

Some test projects hold no tests yet:

- **Persistence and ServiceDefaults.** The API and Jobs tests cover them against
  a real PostgreSQL.
- **Mobile.** The Shared and ViewModels tests cover the logic of the app. Check
  the Android code [on a phone](test-on-a-phone.md).
- **IntegrationEvents.** The project has no events yet.
- **AppHost and end-to-end.** No automated test covers them.

## Run the solution

1. Start Docker, then use the [README](../../README.md) to start Aspire. It
   starts PostgreSQL, the API, the admin web and the worker. The API reference
   is available in Development.
1. Build or run `Veyra.Mobile` separately with an installed Android
   workload and a configured emulator or device. The launcher package ID
   is provisional for local development.
1. Run `python .agent-kit/verify.py` from the root to build the solution
   and run every test. The database tests start their own PostgreSQL
   containers, so Docker must be running.

## Update the API contract

A test compares the served contract with `docs/api/openapi.json`. After an
intended change, rewrite the file and commit it with the change:

```powershell
$env:VEYRA_UPDATE_CONTRACT = "1"
dotnet test test/Containers/API/Veyra.ApiService.Tests --filter OpenApiContractTests
Remove-Item Env:VEYRA_UPDATE_CONTRACT
```

## Show the test coverage in SonarQube Cloud

The automatic analysis of SonarQube Cloud runs no tests, so it reports 0.0%
coverage. The [analysis workflow](../../.github/workflows/sonarqube.yml) runs
the tests and sends the coverage. It is skipped until an administrator of the
repository sets it up once:

1. In SonarQube Cloud, open the Veyra project, then **Administration** >
   **Analysis Method**, and switch **Automatic Analysis** off. The two kinds of
   analysis cannot run together.
1. Create an analysis token in your SonarQube Cloud account.
1. In the GitHub repository settings, add the token as the Actions secret
   `SONAR_TOKEN`.
1. Add the Actions variable `SONAR_ANALYSIS` with the value `true`.
1. After the first successful run, make the SonarQube Cloud check required on
   `main`. It then blocks a merge that adds bugs, weak security or duplicated
   code. It does not ask for a minimum coverage.

## Before implementing a feature

1. Read the [release scope](../reference/release-scope.md) and the
   [architecture decision records](../adr/README.md) that affect the feature.
1. Before you add a package, confirm its published version, its license and
   that it restores with the pinned .NET 11 SDK.
1. Use invented data and separate development credentials in tests.
1. Plan the work around one observable outcome. Include its API contract,
   accessibility, data ownership, tests and docs in the same change.
1. Test that the feature can be turned off, and that its offline actions
   replay once.

## Release evidence

Collect this evidence before you distribute the app:

- **Domain and API:** approved rule fixtures, unit and PostgreSQL
  integration tests, concurrent replay, access-denial and stale version
  cases, generated OpenAPI compatibility and typed client validation.
- **Android:** signed build and accessibility checks. Verify locked-device
  alarms, boot, clock changes, denied and revoked permissions, fallback,
  expired schedules, duplicate push, offline retry and Google account
  switching. Use at least five devices from different manufacturers.
- **Admin:** exercise staff access, account data separation, moderation
  and import monitoring. Test failed feeds and partial, stale or
  incompatible baskets.
- **Operations:** prove deployment and restore, alarms and dashboard checks,
  load headroom and incident readiness in staging.
- **Safety and privacy:** record the professional review of the formulas and
  wording, or the owner's acceptance of the exact policy version
  ([ADR-0022](../adr/0022-release-health-estimates-and-open-data.md)),
  data-rights approval, accessibility evidence, applicable privacy review,
  deletion testing and Google Play declarations.

The [operations guide](deploy-and-recover.md) defines the infrastructure
checks. See [ASP.NET Core OpenAPI generation][openapi] for build integration.

[openapi]: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/aspnetcore-openapi?view=aspnetcore-11.0
