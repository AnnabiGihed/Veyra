# ADR-0022: Release labelled health estimates and open data

- Status: Proposed
- Date: 2027-01-01
- Deciders: @AnnabiGihed
- Supersedes: ADR-0009 (in part: specialist review before calculated targets
  are released), ADR-0012 (in part: the health safety review as release
  evidence)

## Context

Without a professional review, the public server refused every health
calculation. Meal planning needs the same policy, so it was refused too. The
catalogue was filled in Development only. People who installed the app could
not get a meal, a shopping list or a daily target.

ADR-0009 requires a specialist review before health content is released.
ADR-0012 asks for a safety review as release evidence. No dietitian has
reviewed the numbers, and no review is planned. The numbers are general
estimates for healthy adults.

Barcode lookups and price imports were built but stayed off. Their sources,
Open Food Facts and Open Prices, publish under the Open Database License
(ODbL). The license asks for credit and for sharing changes to the database
under the same terms.

## Decision

We release meal planning and calculated targets with the unreviewed policy,
and we label every calculated target as a general estimate that no dietitian
reviewed.

- The owner accepts one policy by its version and its content hash. Changed
  numbers need a new decision. Until then the calculations are closed.
- The safety limits stay: adults from 18 to 75 years, minimum calories, no
  target for a person who reports a health concern, and a confirmation before
  a target applies.
- The acceptance is not a professional approval. The API keeps reporting the
  policy as unreviewed.

We ship starter foods, recipes and products. The API adds the missing ones at
each start and never changes an existing one.

We turn on Open Food Facts lookups and the daily Open Prices import. We send
only the barcode, never account data. The app credits both sources. We show
no price when the sources have none.

## Consequences

### Positive

- A new user gets meals, a shopping list and a target on the first day.
- A change of a health number cannot reach users without a new decision.

### Negative

- People can follow a target that no professional checked. A label reduces
  that risk but does not remove it.
- Allergen and storage data of the starter recipes are not reviewed either.
  The user still has to read the label of each product.
- Open Prices has few recent reports for Belgium. Most products have no
  price, and baskets are often incomplete.
- Lookups depend on a public service without an availability promise.
- Removing these settings closes the calculations and stops new lookups and
  imports. The seeded catalogue, the source permission and the imported prices
  stay in the database.

## Alternatives considered

- **Wait for a dietitian.** Rejected by the owner. The app would stay without
  its main features for an unknown time.
- **Release meals without targets.** Rejected by the owner.
- **Set `HealthPolicy:AllowUnreviewed` in production.** Rejected. It would
  accept every later change of the numbers.
- **Ship invented example prices.** Rejected. A person could plan a budget
  with them.
