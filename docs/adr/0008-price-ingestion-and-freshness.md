# ADR-0008: Use provenance-based Belgian price observations

- Status: Proposed
- Date: 2026-12-14
- Deciders: @AnnabiGihed

## Context

The shopping planner needs store and channel-specific prices. Retail feed
rights and coverage are external dependencies.

## Decision

We prioritize approved Colruyt and Carrefour feeds. We use attributed Open
Prices and admin-verified observations where needed, preserve source
provenance and compare only complete comparable baskets. Check retailer
sources every six hours where supported, import daily sources daily, and
evaluate freshness from observation or explicit confirmation. Show incomplete
basket subtotals and exclude stale estimates from rankings.

## Consequences

### Positive

Users see which store, channel and age support a price and where coverage is
missing.

### Negative

Source contracts, promotion rules and missing data limit the geographic reach
and frequency of comparisons.

## Alternatives considered

Automated scraping is outside the approved first release. A weekly
hand-curated price table is achievable but provides weaker freshness and
coverage. A commercial feed remains conditional on rights and budget.
