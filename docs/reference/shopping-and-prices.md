# Pantry, shopping and Belgian price data

## Pantry and basket rules

Track dated pantry adjustments, quantity, unit and expiry. Subtract usable
stock from planned recipe demand. Convert units with compatible units of
measure and explicit yield or pack size. Round up to purchasable packs.
Display the product, pack, quantity, aisle and substitution hints. Keep
amounts in decimal EUR and distinguish unit price from cost per pack.

Schedule trips around the user's shopping day, work and activity, store
hours, stock and perishables. Offer an opt-in location reminder, evening
summary, at most one follow-up when incomplete, and an in-store checklist.
When a trip is skipped, propose meals supported by pantry data and show the
difference. Preserve a list revision when inputs change.

## Source and ingest policy

1. Seek retailer-approved Colruyt and Carrefour feeds, exports or written
   permission for the chosen acquisition path.
1. Import Open Prices daily and allow moderators to verify specific receipt
   or shelf observations. Keep attribution and reuse terms with records.
1. Consider Daltix only with approved budget and in-app redistribution
   rights. Do not ship automated scraping or public receipt uploads.
1. Keep source, barcode, store or zone, channel, pack/unit, currency,
   observed-at and explicit confirmed-at, import time, promo conditions
   and expiry. Store immutable observations and a derived latest view.

Compare shelf, pickup and delivery only within the same channel.
An unknown store price cannot stand in for a known local one. See
[Colruyt's price information][colruyt],
[Carrefour Belgium's online terms][carrefour] and the
[Open Prices guide][open-prices].

## Jobs and freshness

Check capable retailer feeds at 00:00, 06:00, 12:00 and 18:00 Europe/Brussels
within provider constraints. Import once after publication for a daily
source. Import Open Prices daily. Use a logical source and observation key
to make repeated imports safe. Record last good import, coverage, quarantined
records, retry budget and terminal failure in the admin back office.
Reimporting the same observation never increases its freshness.

- **Fresh:** age under 24 hours.
- **Recent:** age from 24 hours to under 72 hours. Show observation date.
- **Stale estimate:** age from 72 hours to under seven days. Exclude from
  cheapest-basket rankings.
- **Unavailable:** age of seven days or more or no usable observation.

Use the source's observed or explicitly confirmed time, not job time.
Respect a promotion's end and verify minimum quantity, loyalty or other
conditions before applying it. Compare a basket only if both stores have
fresh or recent prices for all equivalent quantities and the same channel.
For incomplete baskets show the priced subtotal, missing item count and
estimated lines separately. The same coverage rule applies to split-basket
savings. Scope public coverage to verified sources and store areas.

[colruyt]: https://www.colruytgroup.com/en/our-brands/consumer-brands/colruyt-lowest-prices
[carrefour]: https://www.carrefour.be/fr/help-page-terms.html
[open-prices]: https://github.com/openfoodfacts/open-prices/blob/main/docs/guides/data.md
