# Develop and verify Veyra

The repository is at the documentation stage. There are no application
projects, migrations, containers or generated OpenAPI yet. Review
[contributing guidance](../../CONTRIBUTING.md) to refresh the development
configuration.

## Before scaffolding

1. Read the [release scope](../reference/release-scope.md) and review the
   ADRs that affect the slice.
1. Verify the pinned .NET 11 SDK, Android workload, Radzen integration and
   chosen Pivot dependencies. Test install and restore together. Confirm
   published package identity, version and license and the intended
   distribution terms. The sibling Pivot source at revision `ca36761`
   indicates .NET 11, Google token verification and PostgreSQL support.
   Source inspection does not establish a published package or build pin.
1. Use synthetic fixtures with separate development credentials. Record the
   actual restore, migration, run and test commands once projects exist.
1. Plan the vertical slice around one observable outcome. Include its API
   contract, accessibility, data ownership, tests and docs in the same work.

## Delivery sequence

1. Validate the highest-risk paths first. Exercise native alarm permissions
   and locked-device behavior. Confirm real store coverage and usage rights
   for the initial two chains.
1. Establish the modular service, Google-only identity, consent, demo,
   feature controls and basic Today response.
1. Deliver profile and safety, confirmed sleep plans, alarms and checklists.
   Exercise plan conflicts, calendar handling and versioned re-sync.
1. Deliver recipes, meal planning, shopping and the source and admin jobs.
   Integrate pantry and credible price comparison.
1. Complete nutrition, hydration, exercise, professional guidance and
   supplement tracking, Health Connect, widget, location and weather.
   Exercise feature opt-out and applicable offline actions in each slice.
1. Re-estimate delivery from verified dependencies and approve the release
   evidence before distribution.

## Release evidence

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
- **Safety and privacy:** record professional formula and wording review,
  data-rights approval, accessibility evidence, applicable privacy review,
  deletion testing and Google Play declarations.

The [operations guide](deploy-and-recover.md) defines the infrastructure
checks. See [ASP.NET Core OpenAPI generation][openapi] for build integration.

[openapi]: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/aspnetcore-openapi?view=aspnetcore-11.0
