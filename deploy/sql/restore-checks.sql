-- Checks of a restored dump (ADR-0019), run by `veyra-backup restore-test` inside the throw-away container as its
-- superuser, with ON_ERROR_STOP. A failed check raises an exception, which fails the restore test.
DO $$
DECLARE
	found bigint;
BEGIN
	SELECT count(*) INTO found FROM "__EFMigrationsHistory";
	IF found = 0 THEN
		RAISE EXCEPTION 'restore check: the migration history is empty';
	END IF;

	-- An erased account must not come back with a dump that was taken after its erasure.
	SELECT count(*) INTO found
	FROM accounts.accounts account
	JOIN operations.erasure_records erased ON erased."AccountId" = account."Id";
	IF found > 0 THEN
		RAISE EXCEPTION 'restore check: % erased accounts are present', found;
	END IF;
END
$$;

-- What came back, for the journal. Counts only: no row content leaves the throw-away database.
SELECT
	(SELECT count(*) FROM "__EFMigrationsHistory") AS migrations,
	(SELECT count(*) FROM accounts.accounts) AS accounts,
	(SELECT count(*) FROM operations.erasure_records) AS erasures;
