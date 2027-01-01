# Pantry, shopping and Belgian price data

## Pantry and basket rules

Track dated pantry adjustments, quantity, unit and expiry. Subtract usable
stock from planned recipe demand. Convert units with compatible units of
measure and explicit yield or pack size. Round up to purchasable packs.
Display the product, pack, quantity, aisle and substitution hints. Keep
amounts in decimal EUR and distinguish unit price from cost per pack.

A list offers only substitutes that the user's allergies, diet, dislikes and
professional exclusions allow at that moment. The server checks again when the
user chooses one. A line whose ingredient is no longer allowed stays on the
list with a clear mark. This also applies when the Meals feature is off.

A recomputed list keeps the quantity, product and substitute that the user
chose. It shows the new need next to them. A substitute that is no longer
allowed goes back to the planned ingredient. These rules also apply:

- A bought line keeps its amount and price. When the need grows, the rest
  becomes a second line for the same ingredient.
- A check records the amount and packs that the user saw. When the line needs
  more by the time the check arrives, the rest stays open.
- A check for a line that now holds another ingredient is refused with 409 and
  the code `Shopping.Line.Changed`. When only the product differs, the amount
  is recorded without product and packs.
- A second check keeps the recorded price unless it names a new one. To remove
  a price, uncheck the line.
- A lowered amount stands for the difference that the user chose at that
  moment. A later need is added to the list.
- A computed line that the user removed returns only when its need grows. It
  then shows only the difference.
- A bought substitute that is no longer allowed stays on the list with a mark.
  The list then asks for the planned ingredient again.
- A list whose period is over cannot be recomputed. The API returns 409 with
  the code `Shopping.List.WindowOver`.

### How the list estimates what is left

The list asks for the planned meals from today on, minus the food that should
be left:

1. It starts from the current pantry entries, each from its last change, and
   from the bought lines that are not in the pantry yet.
2. An amount added to the pantry on or after the day of a purchase counts as
   that purchase, so the same food never counts twice.
3. Planned meals of past days use this food in day order, pantry first. A meal
   of today still has to come. Meals between today and the first day of the
   list also use food, but the list does not ask for them.

A purchase counts from the moment the user checked the line on the phone
(`recordedAtUtc`), also when the phone sends it later. When the information is
unclear, the list asks for too much rather than too little.

The list can still ask for too little in these cases:

- The user deletes the pantry entry of bought food instead of setting it to
  zero. The purchase then counts again.
- The user changes a pantry amount after using food without recording it.
- Bought food is eaten or thrown away without a planned meal, before it is in
  the pantry.
- The user adds bought food to the pantry a day or more before checking the
  line. Both then count.

Schedule trips around the user's shopping day, work and activity, store
hours, stock and perishables. Offer an evening summary, at
most one follow-up when incomplete, and an in-store checklist. When a trip is
skipped, propose meals supported by pantry data and show the difference.
Preserve a list revision when inputs change.

## Shops

The API ships with the shops of 13 Belgian supermarket chains from
OpenStreetMap ([ADR-0023][shops]). Every shop can be found and chosen. Prices
come from Open Prices reports, which are mostly about Colruyt and Carrefour.

- The app suggests shops from the third character. It waits until the user
  stops typing and shows only the answer to the latest text.
- A search ignores accents, capitals and the order of the words. Every word
  must match the name or the address.
- A search by position sends a position rounded to about one kilometre, once.
  The app uses the last known position of the last two hours when the phone
  finds no new one within 20 seconds.
- When there is no position, the app says whether the permission, the location
  setting or the reception is the cause.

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

### Import runs

- A staff retry is stored as a pending run and answers 202. The jobs worker
  picks up pending runs every five minutes.
- A run ends as succeeded or failed, also when it is interrupted. A run that
  still claims to be running after two hours counts as failed.
- An observation with an unknown barcode stays in quarantine until staff add
  the product. It is then judged again with its original dates.
- A zone price names its retail chain and never prices another chain's store.

### Comparison rules

Use the source's observed or explicitly confirmed time, not job time.
Respect a promotion's end and verify minimum quantity, loyalty or other
conditions before applying it. Compare a basket only if both stores have
fresh or recent prices for all equivalent quantities and the same channel.
For incomplete baskets show the priced subtotal, missing item count and
estimated lines separately. The same coverage rule applies to split-basket
savings. Scope public coverage to verified sources and store areas.

[colruyt]: https://www.colruytgroup.com/en/our-brands/consumer-brands/colruyt-lowest-prices
[carrefour]: https://www.carrefour.be/fr/help-page-terms.html
[shops]: ../adr/0023-ship-belgian-shops-from-openstreetmap.md
[open-prices]: https://github.com/openfoodfacts/open-prices/blob/main/docs/guides/data.md
