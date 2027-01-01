#!/usr/bin/env bash
# Smoke test of the back-end images with deploy/compose.yaml, as the smoke job of backend.yml runs it (ADR-0019).
#
# Usage:
#   backend-smoke.sh prepare <secrets dir>   throw-away secrets, owned like on the server (999 for postgres, 1654 for the
#                                            .NET images), and the `web` and `veyra-egress` networks
#   backend-smoke.sh start                   PostgreSQL, sql/roles.sql, the migrator, sql/grants.sql (both SQL files
#                                            twice), then the API, the worker and the back office; needs VEYRA_SECRETS,
#                                            API_IMAGE, JOBS_IMAGE, WEB_IMAGE, MIGRATOR_IMAGE and RELEASE
#   backend-smoke.sh check <curl image>      the hosts from a container on `web`, as the shared Caddy reaches them; the
#                                            worker's heartbeat, its retention clean-up and its pending price imports,
#                                            run for real as veyra_jobs; and the rights of the database roles
# Exit codes: 0 success, 1 a check failed (with an ::error:: line), 2 usage. Uses sudo for chown, as GitHub's runners
# allow.
set -euo pipefail

readonly COMPOSE_FILE=deploy/compose.yaml
readonly POSTGRES_UID=999
readonly DOTNET_APP_UID=1654
readonly SEEDED_ACCOUNT=00000000-0000-4000-8000-000000000001
readonly SEEDED_ROW=00000000-0000-4000-8000-000000000002

error() { echo "::error::$*" >&2; exit 1; }
usage() { echo "usage: backend-smoke.sh prepare <dir> | start | check <curl image>" >&2; exit 2; }

compose() { docker compose -f "$COMPOSE_FILE" "$@"; }

write_secret() {
	local path=$1 owner=$2 value=$3
	printf '%s' "$value" >"$path"
	sudo chown "$owner:$owner" "$path"
	sudo chmod 400 "$path"
}

write_connection() {
	local dir=$1 file=$2 role=$3 password=$4 pool=$5
	write_secret "$dir/app/$file" "$DOTNET_APP_UID" \
		"Host=veyra-db;Port=5432;Database=veyra;Username=$role;Password=$password;Maximum Pool Size=$pool"
}

prepare() {
	local dir=$1 owner_password api_password jobs_password signing_key
	install -d -m 755 "$dir/postgres" "$dir/app"
	owner_password=$(openssl rand -hex 16)
	api_password=$(openssl rand -hex 16)
	jobs_password=$(openssl rand -hex 16)
	write_secret "$dir/postgres/postgres_password" "$POSTGRES_UID" "$(openssl rand -hex 16)"
	write_secret "$dir/postgres/veyra_owner_password" "$POSTGRES_UID" "$owner_password"
	write_secret "$dir/postgres/veyra_api_password" "$POSTGRES_UID" "$api_password"
	write_secret "$dir/postgres/veyra_jobs_password" "$POSTGRES_UID" "$jobs_password"
	write_connection "$dir" migrator_connection veyra_owner "$owner_password" 2
	write_connection "$dir" api_connection veyra_api "$api_password" 15
	write_connection "$dir" jobs_connection veyra_jobs "$jobs_password" 5
	signing_key=$(openssl genpkey -algorithm EC -pkeyopt ec_paramgen_curve:P-256) || error "openssl could not make a signing key"
	[[ -n $signing_key ]] || error "the signing key is empty"
	write_secret "$dir/app/token_signing_key_current.pem" "$DOTNET_APP_UID" "$signing_key"
	write_secret "$dir/app/token_signing_key_previous.pem" "$DOTNET_APP_UID" ""
	write_secret "$dir/app/proxy_key" "$DOTNET_APP_UID" "$(openssl rand -hex 32)"
	# Dummy Google values: the hosts refuse to start without them, and nothing is sent to Google.
	write_secret "$dir/app/google_client_id" "$DOTNET_APP_UID" "smoke-app.apps.googleusercontent.com"
	write_secret "$dir/app/google_web_client_id" "$DOTNET_APP_UID" "smoke-web.apps.googleusercontent.com"
	write_secret "$dir/app/google_web_client_secret" "$DOTNET_APP_UID" "$(openssl rand -hex 16)"
	write_secret "$dir/app/google_staff_subject" "$DOTNET_APP_UID" ""
	docker network inspect web >/dev/null 2>&1 || docker network create web >/dev/null
	docker network inspect veyra-egress >/dev/null 2>&1 || docker network create --driver bridge --ipv6=false \
		--opt com.docker.network.bridge.name=veyra-egress veyra-egress >/dev/null
}

run_sql() {
	local file=$1 database=$2
	compose exec -T postgres psql -v ON_ERROR_STOP=1 -U postgres -d "$database" -f - <"$file" >/dev/null || error "$file failed"
}

start() {
	: "${VEYRA_SECRETS:?}" "${API_IMAGE:?}" "${JOBS_IMAGE:?}" "${WEB_IMAGE:?}" "${MIGRATOR_IMAGE:?}" "${RELEASE:?}"
	compose up -d --wait postgres || error "PostgreSQL did not become healthy"
	run_sql deploy/sql/roles.sql postgres
	compose --profile migrate run --rm migrator || error "the migrator failed"
	run_sql deploy/sql/grants.sql veyra
	# Both run again, as on the second deployment, to prove that they stay idempotent.
	run_sql deploy/sql/roles.sql postgres
	run_sql deploy/sql/grants.sql veyra
	compose up -d --no-deps veyra-api veyra-jobs veyra-web || error "a host did not start"
}

query() {
	local statement=$1
	compose exec -T postgres psql -v ON_ERROR_STOP=1 -U postgres -d veyra -tAc "$statement" | tr -d '[:space:]'
}

# Waits until a query prints the expected value.
expect_query() {
	local description=$1 sql=$2 expected=$3 value="" tries=0
	while ((tries < 60)); do
		value=$(query "$sql" 2>/dev/null || true)
		[[ $value == "$expected" ]] && { echo "$description -> $value"; return 0; }
		tries=$((tries + 1))
		sleep 3
	done
	error "$description is '$value', expected '$expected'"
}

expect_status() {
	local curl_image=$1 target=$2 path=$3 expected=$4 status="" tries=0
	shift 4
	while ((tries < 30)); do
		status=$(docker run --rm --network web "$curl_image" -s -o /dev/null -w '%{response_code}' --max-time 5 \
			"$@" "$target$path" || true)
		[[ $status == "$expected" ]] && { echo "$target$path -> $status"; return 0; }
		tries=$((tries + 1))
		sleep 2
	done
	error "$target$path answered $status, expected $expected"
}

running_without_ports() {
	local service=$1 container ports
	container=$(compose ps -q "$service")
	[[ -n $container && $(docker inspect --format '{{.State.Running}}' "$container") == true ]] || error "$service is not running"
	ports=$(docker port "$container") || error "the ports of $service cannot be read"
	[[ -z $ports ]] || error "$service publishes a port"
}

check_hosts() {
	local curl_image=$1 service
	for service in veyra-api veyra-jobs veyra-web; do running_without_ports "$service"; done
	expect_status "$curl_image" veyra-api:8080 /health/live 200
	expect_status "$curl_image" veyra-api:8080 /health/ready 200
	expect_status "$curl_image" veyra-api:8080 /scalar 404
	# A caller on `web` that is not the proxy cannot set the client address: the header is ignored, not an error.
	expect_status "$curl_image" veyra-api:8080 /health/live 200 -H 'X-Forwarded-For: 203.0.113.9'
	expect_status "$curl_image" veyra-api:8080 /api/v1/account 401
	# Writes the challenge as veyra_api, so a missing right fails here.
	expect_status "$curl_image" veyra-api:8080 /api/v1/sessions/challenges 200 -X POST
	expect_status "$curl_image" veyra-web:8080 /health/live 200
	expect_status "$curl_image" veyra-web:8080 /health/ready 200
	# Without the Blazor script every page of the back office stays blank.
	expect_status "$curl_image" veyra-web:8080 /_framework/blazor.web.js 200
	local web_networks
	web_networks=$(docker inspect --format '{{range $name, $_ := .NetworkSettings.Networks}}{{$name}} {{end}}' "$(compose ps -q veyra-web)")
	[[ " $web_networks " != *" veyra_data "* ]] || error "the back office is on the database network"
}

# Rows that the worker's jobs must remove or close, seeded as the superuser.
seed_expired_rows() {
	local sql
	sql=$(
		cat <<SQL
INSERT INTO accounts.accounts ("Id","Issuer","Subject","Language","TimeZoneId","CreatedAtUtc","Version")
	VALUES ('$SEEDED_ACCOUNT','smoke','smoke',0,'Europe/Brussels',now(),1);
INSERT INTO accounts.device_sessions ("Id","FamilyId","TokenHash","Kind","IssuedAtUtc","ExpiresAtUtc","IsRevoked","AccountId")
	VALUES ('$SEEDED_ROW','$SEEDED_ROW','smoke',0,now()-interval '2 days',now()-interval '1 day',false,'$SEEDED_ACCOUNT');
INSERT INTO accounts.sign_in_challenges ("NonceHash","ExpiresAtUtc") VALUES ('smoke-expired',now()-interval '1 hour');
INSERT INTO operations.operation_receipts ("Id","AccountId","OperationId","CommandKind","Fingerprint","ResultId","AppliedAtUtc")
	VALUES ('$SEEDED_ROW','$SEEDED_ACCOUNT','$SEEDED_ROW','smoke','smoke','$SEEDED_ROW',now()-interval '400 days');
INSERT INTO planning.schedule_proposals ("Id","AccountId","StartDate","ZoneId","Days","ProfileVersion","Fingerprint","CreatedAtUtc","ExpiresAtUtc","Status","Version")
	VALUES ('$SEEDED_ROW','$SEEDED_ACCOUNT',current_date,'Europe/Brussels','[]',1,'smoke',now()-interval '60 days',now()-interval '40 days',0,1);
INSERT INTO notifications.push_devices ("Id","AccountId","SessionFamilyId","Token","TokenHash","RegisteredAtUtc","Version")
	VALUES ('$SEEDED_ROW','$SEEDED_ACCOUNT','$SEEDED_ROW','smoke','smoke',now(),1);
INSERT INTO notifications.push_attempts ("Id","DeviceId","Outcome","AtUtc") VALUES ('$SEEDED_ROW','$SEEDED_ROW',0,now()-interval '60 days');
-- A requested import of a source that does not exist (state 3, Pending): the worker must close it as failed (2).
INSERT INTO retail.import_runs ("Id","Source","Partition","StartedAtUtc","State","Read","Accepted","Known","Quarantined","Attempt","Version")
	VALUES ('$SEEDED_ROW','smoke-unknown','smoke',now(),3,0,0,0,0,1,1);
SQL
	)
	compose exec -T postgres psql -v ON_ERROR_STOP=1 -U postgres -d veyra -q -c "$sql" || error "the rows for the jobs could not be seeded"
}

# Makes a recurring job due now, so the running worker performs it with its own role.
run_job_now() {
	local job=$1
	query "UPDATE hangfire.hash SET value = '2020-01-01T00:00:00.0000000Z' WHERE key = 'recurring-job:$job' AND field IN ('CreatedAt','LastExecution','NextExecution')" >/dev/null
	query "UPDATE hangfire.set SET score = 0 WHERE key = 'recurring-jobs' AND value = '$job'" >/dev/null
}

check_jobs() {
	expect_query "Hangfire server of the release" \
		"SELECT count(*) FROM hangfire.server WHERE id LIKE 'jobs-${RELEASE}:%' AND lastheartbeat > now() - interval '2 minutes'" 1
	expect_query "recurring jobs" "SELECT count(DISTINCT key) FROM hangfire.hash WHERE key LIKE 'recurring-job:%'" 4
	seed_expired_rows
	run_job_now retention-cleanup
	run_job_now price-imports-requested
	expect_query "expired rows left after the clean-up as veyra_jobs" \
		"SELECT (SELECT count(*) FROM accounts.sign_in_challenges WHERE \"NonceHash\" = 'smoke-expired')
			+ (SELECT count(*) FROM accounts.device_sessions WHERE \"Id\" = '$SEEDED_ROW')
			+ (SELECT count(*) FROM operations.operation_receipts WHERE \"Id\" = '$SEEDED_ROW')
			+ (SELECT count(*) FROM planning.schedule_proposals WHERE \"Id\" = '$SEEDED_ROW')
			+ (SELECT count(*) FROM notifications.push_attempts WHERE \"Id\" = '$SEEDED_ROW')
			+ (SELECT count(*) FROM notifications.push_devices WHERE \"Id\" = '$SEEDED_ROW')" 0
	expect_query "state of the requested import" "SELECT \"State\" FROM retail.import_runs WHERE \"Id\" = '$SEEDED_ROW'" 2
}

# Runs psql as veyra_jobs over TCP, so that the password is checked, and prints output and errors together.
as_jobs() {
	local statement=$1
	# The command runs in the container's shell, so its variables must stay unexpanded here.
	# shellcheck disable=SC2016
	compose exec -T postgres sh -c \
		'PGPASSWORD=$(cat /run/secrets/veyra_jobs_password) psql -h 127.0.0.1 -U veyra_jobs -d veyra -tA -c "$1" 2>&1' _ "$statement"
}

check_rights() {
	local logs output
	logs=$(compose logs --no-color veyra-api veyra-jobs postgres 2>&1)
	if grep -qi 'permission denied' <<<"$logs"; then
		grep -i 'permission denied' <<<"$logs" >&2
		error "a host or the database reported a missing right"
	fi
	expect_query "tables that veyra_api can neither read nor write (a migration without a grant)" \
		"SELECT count(*) FROM pg_tables WHERE schemaname NOT IN ('pg_catalog','information_schema','hangfire','public')
			AND NOT has_table_privilege('veyra_api', format('%I.%I', schemaname, tablename), 'SELECT,INSERT')" 0
	expect_query "veyra_api cannot change the audit trail" "SELECT has_table_privilege('veyra_api', 'operations.audit_entries', 'UPDATE,DELETE')" f
	expect_query "veyra_api cannot read the erasure record" "SELECT has_table_privilege('veyra_api', 'operations.erasure_records', 'SELECT')" f
	expect_query "veyra_api has no hangfire" "SELECT has_schema_privilege('veyra_api', 'hangfire', 'USAGE')" f
	expect_query "veyra_jobs cannot create in public" "SELECT has_schema_privilege('veyra_jobs', 'public', 'CREATE')" f
	expect_query "veyra_jobs has no health schema" "SELECT has_schema_privilege('veyra_jobs', 'health', 'USAGE')" f
	if output=$(as_jobs 'SELECT count(*) FROM health.weights'); then
		error "veyra_jobs could read health.weights"
	fi
	grep -q 'permission denied' <<<"$output" || error "the read of health.weights failed for another reason: $output"
	echo "veyra_jobs cannot read health.weights -> permission denied"
	# The clean-up's delete of devices without a live session, as the role that runs it.
	output=$(as_jobs 'DELETE FROM notifications.push_devices device WHERE NOT EXISTS (
		SELECT 1 FROM accounts.device_sessions session WHERE session."FamilyId" = device."SessionFamilyId"
			AND NOT session."IsRevoked" AND session."RotatedAtUtc" IS NULL AND session."ExpiresAtUtc" > now()
			AND session."IssuedAtUtc" <= now())') || error "veyra_jobs could not delete push devices: $output"
	echo "veyra_jobs deletes push devices without a live session -> $output"
}

check() {
	local curl_image=$1
	: "${RELEASE:?}"
	check_hosts "$curl_image"
	check_jobs
	check_rights
}

case "${1:-}" in
	prepare) prepare "${2:?usage: backend-smoke.sh prepare <secrets dir>}" ;;
	start) start ;;
	check) check "${2:?usage: backend-smoke.sh check <curl image>}" ;;
	*) usage ;;
esac
