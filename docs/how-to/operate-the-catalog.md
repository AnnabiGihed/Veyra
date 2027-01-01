# Operate the catalog and price imports

These steps describe the work of an administrator in the back office. You need
a Google account whose subject ID is in `Google:StaffSubjects` of the API. The
[configuration inventory](../reference/configuration.md) describes the
settings.

## Sign in

1. Open the admin web and sign in with your staff account.
1. Choose the section that you need: ingredients, foods, recipes, stores,
   products, sources, observations, imports or the audit log.
1. Sign out when you finish.

The site refuses an account without staff access and stores nothing about it.
A session lasts eight hours at most. It also ends:

- when the admin web restarts, because the server keeps sessions in memory;
- at the next action after someone removes your staff access.

When the site reports that it cannot renew your session now, wait a moment and
try again. You stay signed in.

Signing out ends the session in every open page. Those pages then show that you
signed out.

## Enter numbers and dates

- Use a comma or a dot as the decimal sign: `2,50` or `2.50`.
- Do not group thousands. The site refuses `1.000`, because it can mean two
  values.
- Write a date as `dd/mm/yyyy`. All times are in Coordinated Universal Time
  (UTC), such as `29/12/2026 18:15 UTC`.
- Fill in the price, the position of a store and the quantity of a recipe line
  yourself. They start empty, and the site refuses to save without them.

## Publish or withdraw a record

A list shows only the actions that are possible. You see **Publish** when a
record has something to publish, and **Withdraw** when it is published. On a
small screen, scroll the table sideways to reach the actions.

## Know the starter content

Each start of the API adds the shipped ingredients, recipes, foods, products
and shops that are missing. It also records the approval of Open Prices as a
price source when no decision exists. It never changes a record that is already
stored.

- To remove a shipped ingredient, recipe or food, withdraw it. The next start
  leaves it withdrawn.
- To correct a shipped shop, edit it. The next start keeps your change and does
  not add the shop again. The shipped list comes from OpenStreetMap and is not
  refreshed by itself. See [ADR-0023][shops].
- To stop using Open Prices, refuse the source. The next start keeps your
  decision.
- To add nothing at a start, set `Catalog:SeedsStarterContent` to `false`. See
  the [configuration reference](../reference/configuration.md).

## Curate content

1. Sign in with an authorized operator account and open the relevant
   catalog section. Work with synthetic fixtures in staging.
1. Record the food or recipe source, language variants, and usage rights.
   Normalize quantities and distinguish raw and cooked amounts. Retain
   serving size, approved allergen tags and storage guidance. Give each
   ingredient its food groups, because professional exclusions use them. When
   labels differ between products, record the cautious allergens.
1. Review the content against the approved rules before making it available
   to planning. Save a version. Existing food-log nutrition snapshots and
   confirmed plans keep their recorded values.
1. Correct a bad entry without changing historical facts. Withdraw unsafe
   content from new proposals and review active affected plans through the
   authorized correction process. You cannot change the unit of an ingredient
   while a recipe uses it.

## Verify prices and handle import failures

1. Check the source's rights, store or price zone, sales channel, pack
   quantity, VAT-inclusive EUR price, and observed time. Record promotion
   expiry and conditions if supplied. Keep only the proof needed to
   substantiate a verified observation.
1. Inspect source status for the last successful import, lag, rejected
   rows, missing stores and unexpected changes in coverage. Retain the
   original observation date when a job repeats.
1. Retry a failed source partition after identifying the problem. Keep the
   public fallback and stale labels in place during the retry. Correct
   invalid data through a traceable replacement observation.
1. Check basket coverage as a shopper. In an incomplete basket verify
   that the subtotal and missing items are visible and no cheapest-store
   claim is displayed.

Use the [price policy](../reference/shopping-and-prices.md) and
[security and safety controls](../reference/security-and-safety.md) for
source rights, user data handling and operational limits.

[shops]: ../adr/0023-ship-belgian-shops-from-openstreetmap.md
