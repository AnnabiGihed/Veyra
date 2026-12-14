# Operate the catalog and price imports

These steps define the intended administrator workflow and the behavior to
verify when the Radzen back office exists. It has no runnable screens yet.

## Curate content

1. Sign in with an authorized operator account and open the relevant
   catalog section. Work with synthetic fixtures in staging.
1. Record the food or recipe source, language variants, and usage rights.
   Normalize quantities and distinguish raw and cooked amounts. Retain
   serving size, approved allergen tags and storage guidance.
1. Review the content against the approved rules before making it available
   to planning. Save a version. Existing food-log nutrition snapshots and
   confirmed plans keep their recorded values.
1. Correct a bad entry without changing historical facts. Withdraw unsafe
   content from new proposals and review active affected plans through the
   authorized correction process.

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
