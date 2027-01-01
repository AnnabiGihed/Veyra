# ADR-0023: Ship Belgian shops from OpenStreetMap

- Status: Accepted
- Date: 2027-01-01
- Deciders: @AnnabiGihed

## Context

A person chooses the shops to compare by name, place or position. The server
knew only the shops that appear in Open Prices reports or that staff entered.
Most searches therefore found nothing.

Retailers publish no open list of their shops. OpenStreetMap holds the name,
address, position and opening hours of most Belgian supermarkets. It is
available under the Open Database License (ODbL), which asks for credit and
for sharing changes to the database under the same terms.

The options were:

1. Ask OpenStreetMap at each search.
1. Ship a list with the API and add the missing shops at each start.
1. Let staff enter the shops.

## Decision

We ship a list of shops of 13 Belgian supermarket chains, taken once from
OpenStreetMap, and the API adds the missing ones at each start.

- The list is a file in the repository. The server and the app send no request
  to OpenStreetMap, so no search or position reaches it.
- A start never changes a shop that is already stored and never repeats one
  that staff entered.
- Each shop keeps its OpenStreetMap identifier. The Open Prices import uses it
  to recognize the shop.
- The app and the [third-party notices](../../THIRD-PARTY-NOTICES.md) credit
  the OpenStreetMap contributors.

## Consequences

### Positive

- A search by name, place or position works from the first day and without
  another service.

### Negative

- The list ages. A new, moved or closed shop stays wrong until someone
  replaces the file or staff correct the shop.
- Opening hours can be missing or wrong, and nobody at Veyra checked them.
- A known shop does not mean known prices. Few shops have recent reports, so
  many baskets stay incomplete.
- The list is a derived database. Changes to it must stay under the ODbL.

## Alternatives considered

- **Ask OpenStreetMap at each search.** Rejected. It would send positions and
  search terms to a third party and depend on a public service.
- **Let staff enter the shops.** Rejected. There are about 3,000 of them.
- **Ship only Colruyt and Carrefour.** Rejected by the owner, because people
  also shop elsewhere.
