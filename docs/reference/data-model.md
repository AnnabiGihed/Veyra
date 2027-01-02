# Data ownership and lifecycle

These are logical records and ownership rules for the accepted architecture.
Do not store data that a released feature does not use.

## Database schemas

Each group of records has its own PostgreSQL schema:

- `accounts` holds accounts, sessions, consents and feature choices.
- `operations` holds operation receipts, the audit log and erasure records.
- `planning` holds sleep, routines, schedules and alarms.
- `health` holds the profile, weights, targets and professional guidance.
- `tracking` holds food, water, activity and supplement records.
- `catalog` and `meals` hold recipes, foods and meal plans.
- `pantry`, `retail` and `shopping` hold stock, prices and shopping lists.
- `notifications` holds reminder settings, push tokens and push attempts.
- `hangfire` belongs to the jobs worker and holds no account data.

## Record owners

- **Accounts and privacy.** Account, verified external identity, session,
  device, purpose consent, feature and notification preference, export
  request and erasure state. One external issuer and subject identify one
  personal account. Email is display or contact data. The name is optional
  text that the person typed, and identifies nobody.
- **Profile and health.** Profile revision, weight entry, goal, approved
  target, check-in preference, professional recommendation, supplement or
  medication log. Keep the formula or policy revision that produced a target.
- **Sleep and reminders.** Work schedule, commute, routine task, dependency,
  sleep preference, holiday and override, proposal, confirmed plan, task
  occurrence, sleep log, schedule revision and alarm instance. A confirmation
  binds the input versions, reasons and approved results.
- **Food and meals.** Sourced food and nutrient records, ingredient, recipe,
  ingredient quantities and units, preparation steps, allergens and storage,
  meal plan and revisions, held entries and batch preparation tasks.
- **Tracking.** Food entry with nutrient snapshot, water entry, activity plan,
  session with its gym exercises, gym routine and imported Health Connect
  record. Preserve historical quantities and provenance when a recipe or a food
  definition changes. A routine is a plan: it never changes a session.
- **Retail and pantry.** Chain, store, price zone, product, barcode and pack,
  ingredient mapping, source grant and price observation. Pantry stock,
  quantity, unit and expiry, shopping list revision, item occurrence, trip,
  substitution and actual spending. A list line records the replaced
  ingredient, which values the user edited and how much of the need the user
  gave up by lowering the amount. A list also records the needs that the user
  removed.
- **Operations.** Durable work intent, import attempt, operation receipt and
  minimum necessary audit event. Track failures with stable codes and
  redacted diagnostics.

## Relationships and invariants

- An account owns private profiles, plans, records and device sessions.
  Account scope comes from authentication. Every private query, command and
  background effect must enforce ownership, including joins, exports and
  reads by identifier.
- A plan version contains dated tasks or entries. A new approved version
  retains its predecessor for history. A schedule version contains stable
  alarm instances for that confirmed plan. Use local date and time, IANA
  zone such as Europe/Brussels, and an unambiguous UTC execution instant.
- Meal plans reference recipe and ingredient versions. Shopping lists
  reference meal and pantry inputs and stable item occurrences. Prices are
  EUR decimals with their unit basis, store or zone, channel and timestamp.
  Observations are append-only and the latest usable price is derived.
- Store idempotency receipts with the authenticated account, operation ID,
  command kind, request fingerprint and stable outcome. The mutation and
  acknowledgement must be one transaction. Retain receipts past the valid
  replay window and remove them under the approved retention policy.
- Today is a read composition. It exposes the confirmed state and filters
  disabled modules. It does not own mutable copies of domain records.

## Data lifecycle

Classify records before schema approval. Define purpose, encryption, roles,
retention and deletion for each class. Consent withdrawal and feature opt-out
must stop future work even if old jobs remain queued. Account deletion
revokes sessions, ends access, cancels schedules and retireable jobs, and
removes or expires data under the approved policy. The recovery process must
not undo accepted deletion or consent changes.

Separate licensed and community price data by provenance. Erase or retain
import proofs based on applicable rights and health-data policy. Prefer
redacted proof references over retaining receipts with personal information.
