---
paths:
  - "**/nuget.config"
  - "**/NuGet.Config"
  - "**/nuget.Config"
---

## Scope and precedence

Follow `framework-selection.instructions.md` before framework-dependent work. This file cannot choose Bricks or Pivot.Framework. Concrete provider guidance applies only to the explicitly selected family. Project/user constraints govern infrastructure and workflow; FAVV-only platform conventions do not apply to unrelated personal projects.


# NuGet configuration

For Bricks only, follow the feed guidance below and `bricks-environment-bootstrap`. For Pivot.Framework, inspect its actual package/feed configuration instead. Never rewrite an unrelated NuGet source merely because it differs from the Bricks registry.

## Bricks source (only after Bricks selection)

The `FASFC.Bricks.*` packages come from the enterprise GitHub Packages registry:

```text
https://nuget.favv-afsca.ghe.com/favv-afsca-ghe/index.json
```

This enterprise uses GitHub Enterprise Cloud with **data residency**, so the registry is on the enterprise subdomain. It is **not** `nuget.pkg.github.com` (github.com's registry, which does not hold these packages) and **not** `pkgs.dev.azure.com` (the retired Azure Artifacts feed).

## Bricks registry configuration (conditional)

- Preserve required project sources. Use `<clear />` only when deliberately defining the complete source set; do not remove other approved feeds.
- **Package source mapping** routing `FASFC.*` and `Bricks.*` to the enterprise source and `*` to nuget.org.
- Credentials via `packageSourceCredentials` reading `%PACKAGES_READ_USER%` / `%PACKAGES_READ_TOKEN%` from the environment — NuGet expands these at read time, so the file stays inert and safe to commit.

## Never

- **Never commit a literal token, password or PAT** in this file.
- For this Bricks enterprise registry, do not substitute the retired feed or github.com registry. Other packages and framework generations may legitimately use different feeds; verify ownership and availability before replacing sources.
- Never add a local `.nupkg` folder source or vendored packages as a workaround for a restore failure. Report the blockage instead.
- Never leave a floating `Version="*"`; pin exact versions once the feed resolves.

## Diagnosing failures

`NU1101` with only nuget.org registered suggests a missing package source. A `401` may indicate missing or invalid
credentials. A `404 NAME_UNKNOWN`, even with a reachable service index, can mean missing package/version,
incorrect registry, or insufficient access. Verify those possibilities before requesting a permission change.
A DNS failure can mean a wrong hostname, resolver/network failure, or environment restriction; do not claim
an allowlist problem without evidence. Follow the approved registry and least-privilege credential policy.
