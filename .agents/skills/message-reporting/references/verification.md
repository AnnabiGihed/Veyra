# Reporting verification

Use the active reporting contract; the following are test categories, not fixed product defaults.

- Filters: first visit, applied versus edited state, reset, cancellation, empty and boundary date ranges.
- Queries: authorization, stable ordering, bounded pagination, recipient normalization, and all relevant statuses.
- Navigation: in-app Back and browser Back restore the agreed filters and fetch/cache behavior.
- Exports: same applied query and permissions, correct scope/order, preserved identifiers, formula-injection handling.
- Fixtures: deterministic dates and synthetic identities; refuse production seeding.
- Concurrency: data changing between pages, export cancellation, retries, and duplicate action prevention.
- Contracts: errors, field limits, and historical records remain compatible across model changes.

Record actual checks and any unavailable environment. Do not treat a local fixture result as production validation.
