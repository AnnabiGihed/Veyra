---
paths:
  - "**/appsettings*.json"
  - "**/parameters/*.json"
  - "**/Config/*.json"
---

# Configuration files

Follow `framework-selection.instructions.md` before framework-dependent work. Apply this profile
within the user's scope and the consuming project's adopted conventions.

Keep configuration aligned with the actual binding classes, schema and deployment model. Preserve the
project's naming and override hierarchy; avoid copying constant values into every environment file.

- Never commit real secrets, credentials, tokens, private keys or credential-bearing connection strings.
  Use the project's secret store, environment injection or local development secret mechanism. Key Vault
  and managed identity apply only where that Azure design is adopted.
- Clearly label synthetic development fixtures. Development-only STS fixtures must authenticate no real
  environment and must never become production defaults. Do not introduce LocalSts for a Pivot project.
- Validate required values and fail clearly on missing deployment configuration. Use safe example values;
  do not generate credentials or display secrets to fill configuration gaps.
- Select environment names, subscriptions, CIDRs, tags, image naming and regions from the actual project
  contract. For adopted FAVV landing zones, consult `azure-landing-zones` and
  `azure-application-infrastructure`; their conventions are conditional, not general JSON rules.
- Check dependent runtime, test and deployment settings when changing a shared configuration contract.
  Document new keys, defaults, secret handling and migration requirements.
