-- Roles, database and the Hangfire schema of Veyra (ADR-0019).
--
-- veyra-deploy-root runs this file before every migration, inside the postgres container as the superuser:
--   psql -U postgres -d postgres -f - < roles.sql
-- It is idempotent: it creates what is missing and sets the passwords again from the secret files, so a password changed
-- in /opt/apps/veyra/secrets takes effect on the next deployment. The per-table rights are in grants.sql, which runs
-- after the migrator, when every table of the release exists.
--
-- veyra_owner owns the database and every schema but hangfire, and runs the migrations. veyra_api serves the API.
-- veyra_jobs serves the worker and owns hangfire. The web host has no database role: it has no route to the database.

\set ON_ERROR_STOP on
\set owner_password `cat /run/secrets/veyra_owner_password`
\set api_password `cat /run/secrets/veyra_api_password`
\set jobs_password `cat /run/secrets/veyra_jobs_password`

SELECT 'CREATE ROLE veyra_owner' WHERE NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'veyra_owner') \gexec
SELECT 'CREATE ROLE veyra_api' WHERE NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'veyra_api') \gexec
SELECT 'CREATE ROLE veyra_jobs' WHERE NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'veyra_jobs') \gexec
SELECT format('ALTER ROLE veyra_owner LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE PASSWORD %L', :'owner_password') \gexec
SELECT format('ALTER ROLE veyra_api LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE PASSWORD %L', :'api_password') \gexec
-- Two pools (EF and Hangfire, 5 each) and room for two more; a leak cannot take every connection of the database.
SELECT format('ALTER ROLE veyra_jobs LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE CONNECTION LIMIT 12 PASSWORD %L', :'jobs_password') \gexec

SELECT 'CREATE DATABASE veyra OWNER veyra_owner'
WHERE NOT EXISTS (SELECT 1 FROM pg_database WHERE datname = 'veyra') \gexec

REVOKE ALL ON DATABASE veyra FROM PUBLIC;
GRANT CONNECT ON DATABASE veyra TO veyra_owner, veyra_api, veyra_jobs;

\connect veyra

-- public holds only the migration history, which the owner alone reads and writes.
REVOKE CREATE ON SCHEMA public FROM PUBLIC;
GRANT USAGE, CREATE ON SCHEMA public TO veyra_owner;

-- An empty schema owned by veyra_jobs: the worker creates and upgrades the Hangfire tables at start-up, so it needs no
-- CREATE right on the database and no other role can write there.
CREATE SCHEMA IF NOT EXISTS hangfire AUTHORIZATION veyra_jobs;
ALTER SCHEMA hangfire OWNER TO veyra_jobs;
REVOKE ALL ON SCHEMA hangfire FROM PUBLIC;
