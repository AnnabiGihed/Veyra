-- Per-table rights of the application roles (ADR-0019).
--
-- veyra-deploy-root runs this file after every migration, inside the postgres container as the superuser, connected to
-- the application database:
--   psql -v ON_ERROR_STOP=1 -U postgres -d veyra -f - < grants.sql
-- It is one transaction and idempotent: it takes every right away and grants the list below again, so a right removed
-- here is removed on the server. A table that a migration adds has no right until it is named here; the smoke test fails
-- for a table that veyra_api cannot read. Plain SQL only (no psql meta-commands).

BEGIN;

REVOKE ALL ON ALL TABLES IN SCHEMA public, accounts, tracking, planning, operations, retail, health, catalog, meals,
	pantry, shopping, notifications FROM veyra_api, veyra_jobs;
REVOKE ALL ON ALL SEQUENCES IN SCHEMA public, accounts, tracking, planning, operations, retail, health, catalog, meals,
	pantry, shopping, notifications FROM veyra_api, veyra_jobs;
-- A table-level REVOKE leaves column rights in place, so the clean-up's column rights are taken away by name.
REVOKE SELECT ("AppliedAtUtc") ON operations.operation_receipts FROM veyra_jobs;
REVOKE SELECT ("ExpiresAtUtc") ON accounts.sign_in_challenges FROM veyra_jobs;
REVOKE SELECT ("ExpiresAtUtc") ON planning.schedule_proposals FROM veyra_jobs;

GRANT USAGE ON SCHEMA accounts, tracking, planning, operations, retail, health, catalog, meals, pantry, shopping,
	notifications TO veyra_api;

-- API: the data of the people who use it, the catalog and the retail data it serves and corrects.
GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE
	accounts.accounts, accounts.device_sessions, accounts.sign_in_challenges, accounts.privacy_settings,
	accounts.feature_choices, accounts.purpose_consents,
	tracking.activity_pauses, tracking.activity_plans, tracking.activity_sessions, tracking.daily_steps,
	tracking.food_entries, tracking.gym_routines, tracking.hydration_settings, tracking.supplement_doses,
	tracking.supplements, tracking.water_entries,
	planning.alarm_instances, planning.day_overrides, planning.routine_lists, planning.routine_tasks,
	planning.schedule_plans, planning.schedule_proposals, planning.sleep_logs, planning.sleep_profiles,
	planning.sleep_work_days, planning.task_occurrences,
	health.check_in_answers, health.check_ins, health.deleted_imports, health.guidance, health.guidance_revisions,
	health.health_profiles, health.nutrition_targets, health.weight_goals, health.weights,
	catalog.foods, catalog.ingredients, catalog.recipes, catalog.recipe_versions,
	meals.meal_plans, meals.meal_preferences, meals.meal_slots,
	pantry.pantry_items, pantry.pantry_adjustments,
	shopping.shopping_lists, shopping.shopping_lines, shopping.shopping_preferences,
	notifications.notification_settings, notifications.push_devices, notifications.push_attempts,
	retail.chains, retail.import_runs, retail.price_observations, retail.products, retail.source_grants, retail.stores,
	operations.operation_receipts
	TO veyra_api;

-- API: the audit trail only grows, and the record of erasures is written and never read by the application.
GRANT SELECT, INSERT ON TABLE operations.audit_entries TO veyra_api;
GRANT INSERT ON TABLE operations.erasure_records TO veyra_api;

-- API: raises the events that the worker drains; it never changes or removes a message.
GRANT INSERT ON TABLE operations."OutboxMessages" TO veyra_api;
GRANT SELECT, INSERT ON TABLE operations."OutboxMessageConsumers" TO veyra_api;

-- Worker: price imports (runs, new stores, new observations) from granted sources.
GRANT USAGE ON SCHEMA accounts, planning, operations, retail, notifications TO veyra_jobs;
GRANT SELECT, INSERT, UPDATE ON TABLE retail.import_runs TO veyra_jobs;
GRANT SELECT, INSERT ON TABLE retail.stores, retail.price_observations TO veyra_jobs;
GRANT SELECT ON TABLE retail.chains, retail.products, retail.source_grants TO veyra_jobs;

-- Worker: claims and marks outbox messages and records the inbox.
GRANT SELECT, INSERT, UPDATE ON TABLE operations."OutboxMessages" TO veyra_jobs;
GRANT SELECT, INSERT ON TABLE operations."OutboxMessageConsumers" TO veyra_jobs;

-- Worker: sends a sync hint to the signed-in phones of an account after a change. It loads the account with its
-- sessions (whole rows, as the object mapper reads them), reads the push tokens and records each attempt.
GRANT SELECT ON TABLE accounts.accounts, accounts.device_sessions, notifications.push_devices TO veyra_jobs;
GRANT SELECT, INSERT ON TABLE notifications.push_attempts TO veyra_jobs;

-- Worker: the retention clean-up also deletes the push devices whose session is no longer live (it reads them with the
-- rights above; their attempts go by cascade).
GRANT DELETE ON TABLE notifications.push_devices TO veyra_jobs;

-- Worker: the retention clean-up deletes expired rows. SELECT is limited to the columns that the DELETE filters on, so
-- the worker cannot read whose receipt, challenge or proposal a row is.
GRANT DELETE ON TABLE operations.operation_receipts, accounts.sign_in_challenges, accounts.device_sessions,
	planning.schedule_proposals, notifications.push_attempts TO veyra_jobs;
GRANT SELECT ("AppliedAtUtc") ON operations.operation_receipts TO veyra_jobs;
GRANT SELECT ("ExpiresAtUtc") ON accounts.sign_in_challenges TO veyra_jobs;
GRANT SELECT ("ExpiresAtUtc") ON planning.schedule_proposals TO veyra_jobs;

COMMIT;
