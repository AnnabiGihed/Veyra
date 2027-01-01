# API and integration design

This page explains the design rules. The [HTTP ADR](../adr/0005-versioned-http-and-openapi.md)
defines the protocol. The generated [OpenAPI document](../api/openapi.json) is
the field- and status-level reference. To update it after a change, follow
[Develop and verify](../how-to/develop-and-verify.md#update-the-api-contract).

## Contract rules

- Use JSON via HTTPS under `/api/v1`. Build the OpenAPI 3.x document from
  endpoint metadata, validate it in CI and regenerate a typed Android client.
  Verify the chosen generator against the selected OpenAPI version.
- Declare operation IDs, auth policy, pagination, status codes, schema
  formats and examples. Use stable Problem Details types and codes. Keep
  errors safe for users and omit sensitive details from responses and logs.
- Authenticate each personal request. Derive account scope from the verified
  session. The admin surface enforces staff roles server-side. Rate-limit
  sensitive login, export, deletion and import actions and apply per-user
  and per-IP limits where appropriate.
- Use private cache validators for authenticated reads that can be cached.
  A validator belongs to the account, resource, representation and locale.
  Return 304 only when the representation is unchanged and the requester
  still has access. Use expected versions to guard replace or confirm actions.
- Require stable operation IDs on approved offline writes. Bind the ID to
  the account, command type and canonical request fingerprint. A duplicate
  with the same payload gets the stable saved result. A reused ID with
  another payload is a conflict. Distinguish invalid authorization,
  disabled feature, replaced target, expiry and retryable failure.
- Preserve backward compatibility within a major version. Test an older
  supported client against the new API and announce retirement before
  removing supported formats.

## Capability groups

- **Session and account.** Google sign-in exchange and session controls,
  preferences and consent, account export and deletion, device registrations.
  `/api/v1/account-deletions` deletes an account without a session, for the
  public deletion page.
- **Today and profile.** Screen-ready Today, profile and goal edits, weight
  history, targets, health check preferences and professional guidance.
- **Sleep, routines and alarms.** Schedule inputs, proposal and confirmation,
  actual sleep, overrides, routine actions and versioned alarm snapshots.
- **Meals and food.** Recipes, meal generation and swaps, food search and
  barcode lookup, nutrition logs and supported tracking actions.
- **Hydration, activity and supplements.** Plans, logs, approved imports,
  summaries and preferences.
- **Shopping.** Pantry, store lookup, shopping list and item actions, trips,
  estimates and comparable baskets. A store lookup takes either a position or
  words of the name or address, and never both. See
  [shops](shopping-and-prices.md#shops).
- **Administration.** Curation, product mappings, price observations, source
  status and import recovery controls. Require explicit roles and audit
  authorized admin mutations.

## Integration contracts

- Google identity authenticates the person. The app session controls Veyra
  access. Verify Google token signing, issuer, audience and expiry server-side
  and bind mobile challenges appropriately before issuing app sessions.
  [Google backend token verification][google-tokens]
- Firebase sends an opaque sync hint. Android pulls authorized, versioned
  state. Push delivery, arrival order and duplicates cannot change state by
  themselves or convey health information.
- Pricing and weather adapters retain source identity and honest
  observation timestamps. Timeouts use bounded retry where safe and
  a labeled degraded result. Verify usage and redistribution rights.
- Health Connect imports require module opt-in and applicable permissions.
  Retain source and stable import identity, deduplicate retries, and stop
  collection on access revocation.

[google-tokens]: https://developers.google.com/identity/sign-in/android/backend-auth
