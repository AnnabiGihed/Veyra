# Third-party notices

Veyra uses the data sources and drawings on this page. The app names all of
them in its settings. It also names Open Prices and Open Food Facts where it
shows their data.

## Open Prices

Contains information from [Open Prices][open-prices], made available by Open
Food Facts contributors under the [Open Database License][odbl] (ODbL). Veyra
stores the product code, price, date, store and discount. It does not store
who contributed a price.

## Open Food Facts

Contains information from [Open Food Facts][open-food-facts], made available
under the [Open Database License][odbl]. Veyra offers the result of a barcode
lookup as a draft for a person's own food and does not add it to the shared
catalogue.

The starter products in `sample-products.json` also come from Open Food Facts.
That file holds their barcodes, names, brands and pack sizes. It is available
under the same license.

## OpenStreetMap

Contains information from [OpenStreetMap][openstreetmap], made available by
OpenStreetMap contributors under the [Open Database License][odbl].

The shops in `sample-stores.json` come from OpenStreetMap. That file holds the
names, addresses, positions and opening hours of Belgian supermarkets. It is
available under the same license.

## Exercise drawings

The app shows line drawings of exercises from two sources. Both are available
under the [Creative Commons Attribution-ShareAlike 4.0][cc-by-sa] license.

- [Workout Guide][workout-guide] by Bryl Lim, commit `aac5992`.
- [Everkinetic data][everkinetic] by Everkinetic, commit `446bb9a`. The names
  of these files start with `everkinetic-`.

Veyra changed them: it uses two drawings of each movement, and it optimized,
rescaled and recolored the files. The adapted drawings in
`src/Containers/UI/Core/Veyra.Shared/wwwroot/drawings` are available under the
same license. The app names the sources in the exercise guides and in its
settings.

[cc-by-sa]: https://creativecommons.org/licenses/by-sa/4.0/
[everkinetic]: https://github.com/everkinetic/data
[odbl]: https://opendatacommons.org/licenses/odbl/1-0/
[open-food-facts]: https://world.openfoodfacts.org/
[open-prices]: https://prices.openfoodfacts.org/
[openstreetmap]: https://www.openstreetmap.org/copyright
[workout-guide]: https://github.com/bryllim/workout-guide
