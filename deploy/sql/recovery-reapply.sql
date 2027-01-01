-- Applies the record of erasures, withdrawals and opt-outs to a restored database (ADR-0019).
--
-- veyra-recovery-reapply runs this file inside one transaction, after it created and filled the temporary table
--   recovery_import (kind text, account_id uuid, key integer, at_utc timestamptz)
-- from the decrypted record, and ends the transaction with ROLLBACK (dry run) or COMMIT. kind is E (account erased),
-- W (consent for a purpose withdrawn) or F (feature switched off). The file holds plain SQL only. Each statement prints
-- one row, so the dry run shows what a commit would change.

-- 1. Erased accounts. Everything an account owns goes with it (ON DELETE CASCADE).
WITH erased AS (
	DELETE FROM accounts.accounts account
	USING recovery_import imported
	WHERE imported.kind = 'E' AND account."Id" = imported.account_id
	RETURNING 1
)
SELECT count(*) AS accounts_erased FROM erased;

-- 2. The erasures themselves, so that the restored database carries them into the next record.
WITH merged AS (
	INSERT INTO operations.erasure_records ("AccountId", "ErasedAtUtc")
	SELECT account_id, max(at_utc) FROM recovery_import WHERE kind = 'E' GROUP BY account_id
	ON CONFLICT ("AccountId") DO UPDATE SET "ErasedAtUtc" = GREATEST(erasure_records."ErasedAtUtc", EXCLUDED."ErasedAtUtc")
	RETURNING 1
)
SELECT count(*) AS erasures_merged FROM merged;

-- 3. Withdrawn consents. A consent given after the withdrawal stays.
WITH withdrawn AS (
	UPDATE accounts.purpose_consents consent
	SET "WithdrawnAtUtc" = imported.at_utc
	FROM recovery_import imported
	WHERE imported.kind = 'W' AND consent."AccountId" = imported.account_id AND consent."Purpose" = imported.key
		AND consent."WithdrawnAtUtc" IS NULL AND consent."GivenAtUtc" <= imported.at_utc
	RETURNING 1
)
SELECT count(*) AS consents_withdrawn FROM withdrawn;

-- 4. Features switched off.
WITH switched AS (
	UPDATE accounts.feature_choices choice
	SET "IsEnabled" = FALSE, "ChangedAtUtc" = imported.at_utc
	FROM recovery_import imported
	WHERE imported.kind = 'F' AND choice."AccountId" = imported.account_id AND choice."Feature" = imported.key
		AND choice."IsEnabled" AND choice."ChangedAtUtc" <= imported.at_utc
	RETURNING 1
)
SELECT count(*) AS features_switched_off FROM switched;

-- 5. A newer version, so that a phone holding the pre-restore settings cannot save them over these.
WITH raised AS (
	UPDATE accounts.privacy_settings settings
	SET "Version" = settings."Version" + 1
	WHERE settings."Id" IN (SELECT account_id FROM recovery_import WHERE kind IN ('W', 'F'))
	RETURNING 1
)
SELECT count(*) AS privacy_settings_raised FROM raised;

-- 6. Everyone signs in again: a restore brings back sessions that may have been revoked since the dump.
WITH ended AS (
	DELETE FROM accounts.device_sessions RETURNING 1
)
SELECT count(*) AS sessions_ended FROM ended;

WITH spent AS (
	DELETE FROM accounts.sign_in_challenges RETURNING 1
)
SELECT count(*) AS challenges_removed FROM spent;
