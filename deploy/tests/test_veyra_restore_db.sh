#!/usr/bin/env bash
# Restores a migrated database with the real scripts of deploy/server and real rows (ADR-0019): `veyra-backup
# restore-test`, a full `veyra-restore` with its rehearsal, dumps that are older, newer or foreign, two failed tries, a
# rollback between two real grants files and the path of a new server.
#
# Usage, as root on Linux, after `backend-smoke.sh start` has the project `veyra` running:
#   bash deploy/tests/test_veyra_restore_db.sh
#   needs the variables of that start: VEYRA_SECRETS, API_IMAGE, JOBS_IMAGE, WEB_IMAGE, MIGRATOR_IMAGE and RELEASE; curl;
#   a route to the containers on the `web` network, as the server itself has
# It DROPS the database of that project, so it refuses to run where a release is deployed. Real are Docker, Compose,
# PostgreSQL, the SQL files, the migrator, the health and heartbeat checks of a restore; stand-ins replace systemd, the
# egress firewall, the registry and, for the rollback, the two checks through the shared Caddy.
# Exit codes: 0 all tests passed, 1 a test failed or the setup did not work, 2 refused.
set -euo pipefail

[[ ! -e /opt/apps/veyra/current ]] || { echo "refused: a release is deployed on this machine" >&2; exit 2; }
[[ $EUID -eq 0 ]] || { echo "refused: run as root" >&2; exit 2; }
: "${VEYRA_SECRETS:?}" "${API_IMAGE:?}" "${JOBS_IMAGE:?}" "${WEB_IMAGE:?}" "${MIGRATOR_IMAGE:?}" "${RELEASE:?}"

DEPLOY_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)
WORK=$(mktemp -d)
trap 'rm -rf "$WORK"' EXIT
export APP_DIR=$WORK/app
release_dir=$APP_DIR/releases/$RELEASE
failures=0

# The program of a fresh strict-mode shell that sources two files, a script and its stand-ins, and then runs the rest of
# its arguments. Its parameters belong to that shell, so they stay unexpanded here.
# shellcheck disable=SC2016
readonly WITH_STUBS='set -euo pipefail; source "$1"; source "$2"; shift 2; "$@"'

# The accounts of the test: erased, withdrawing consent, switching a feature off, and untouched.
readonly ERASED=10000000-0000-4000-8000-00000000000a
readonly WITHDRAWN=10000000-0000-4000-8000-00000000000b
readonly OPTED_OUT=10000000-0000-4000-8000-00000000000c
readonly UNTOUCHED=10000000-0000-4000-8000-00000000000d
readonly MESSAGE=20000000-0000-4000-8000-000000000001

check() {
	local name=$1 expected=$2 actual=$3
	if [[ $actual == "$expected" ]]; then
		echo "ok   $name"
	else
		echo "FAIL $name: expected '$expected', got '$actual'"
		failures=$((failures + 1))
	fi
}

# --- a deployed release, as veyra-deploy-root leaves it -------------------------------------------------------------

mkdir -p "$release_dir/sql" "$APP_DIR/secrets/backup" "$APP_DIR/backups/pre-deploy" "$WORK/sbin"
cp "$DEPLOY_DIR/compose.yaml" "$release_dir/"
cp "$DEPLOY_DIR"/sql/*.sql "$release_dir/sql/"
echo 1 >"$release_dir/release-order"
for name in VEYRA_SECRETS API_IMAGE JOBS_IMAGE WEB_IMAGE MIGRATOR_IMAGE RELEASE; do
	printf '%s=%s\n' "$name" "${!name}" >>"$release_dir/.env"
done
ln -s "$release_dir" "$APP_DIR/current"
cp "$DEPLOY_DIR/server/veyra-scratch" "$WORK/sbin/"
for script in veyra-backup veyra-recovery-record veyra-recovery-reapply veyra-deploy-root veyra-restore provision.sh; do
	sed -e "s|^readonly APP_DIR=.*|readonly APP_DIR=$APP_DIR|" \
		-e "s|^readonly BACKUP=.*|readonly BACKUP=$WORK/sbin/veyra-backup|" \
		-e "s|^readonly REAPPLY=.*|readonly REAPPLY=$WORK/sbin/veyra-recovery-reapply|" \
		-e "s|^readonly RECORD=.*|readonly RECORD=$WORK/sbin/veyra-recovery-record|" \
		-e "s|^readonly LOCK_FILE=.*|readonly LOCK_FILE=$WORK/lock|" \
		"$DEPLOY_DIR/server/$script" >"$WORK/sbin/$script"
	chmod 755 "$WORK/sbin/$script"
done

cat >"$WORK/hosts.sh" <<'STUBS'
egress_firewall_in_place() { :; }
systemctl() { echo "systemctl $*" >>"$APP_DIR/systemctl"; }
# FAIL_LIVE breaks the migrator of the live database only. PROBE_MIGRATION gives the release one migration more than the
# dumps have, as a newer release would have.
eval "real_$(declare -f migrate_target)"
migrate_target() {
	[[ -n $scratch || ${FAIL_LIVE:-} != 1 ]] || fail "forced failure of the live migrator"
	real_migrate_target
	[[ ${PROBE_MIGRATION:-} != 1 ]] || target_exec psql -v ON_ERROR_STOP=1 -U postgres -d veyra -q -c "
		CREATE TABLE IF NOT EXISTS operations.restore_probe (id integer);
		ALTER TABLE operations.restore_probe OWNER TO veyra_owner;
		INSERT INTO \"__EFMigrationsHistory\" VALUES ('99999999999999_RestoreProbe','11.0') ON CONFLICT DO NOTHING" </dev/null
}
STUBS

# A deployment and a rollback without a registry and without the shared Caddy.
cat >"$WORK/deploy.sh" <<'STUBS'
egress_firewall_in_place() { :; }
brussels_hhmm() { echo 1200; }
require_room() { :; }
require_owner_secrets() { :; }
login_registry() { :; }
pull_digest() { echo "$1"; }
prepare_release() { :; }
probe_ready() { [[ $(docker inspect --format '{{.State.Running}}' "$1") == true ]]; }
STUBS

# Notes the anonymous volume of a container before it is removed, to prove that it goes too.
cat >"$WORK/volumes.sh" <<'STUBS'
docker() {
	if [[ "$1 $2" == "rm -fv" ]]; then
		command docker inspect --format '{{range .Mounts}}{{if eq .Type "volume"}}{{.Name}}{{end}}{{end}}' "$3" >>"$APP_DIR/volumes"
	fi
	command docker "$@"
}
STUBS

compose() {
	docker compose -p veyra --project-directory "$release_dir" -f "$release_dir/compose.yaml" --env-file "$release_dir/.env" "$@"
}
sql() {
	local statement=$1
	compose exec -T postgres psql -v ON_ERROR_STOP=1 -U postgres -d veyra -q -tA -c "$statement"
}

# Runs SQL as an application role over TCP, so that its password and its rights are the ones checked.
as_role() {
	local role=$1 statement=$2
	# The command runs in the container's shell, so its variables must stay unexpanded here.
	# shellcheck disable=SC2016
	compose exec -T postgres sh -c \
		'PGPASSWORD=$(cat "/run/secrets/$1_password") psql -v ON_ERROR_STOP=1 -h 127.0.0.1 -U "$1" -d veyra -q -tA -c "$2"' \
		_ "$role" "$statement" >"$WORK/out" 2>&1 || { cat "$WORK/out" >&2; echo 1; return 0; }
	echo 0
}

# Runs veyra-restore with the stand-ins and prints its exit code.
restore_run() {
	bash -c "$WITH_STUBS" _ "$WORK/sbin/veyra-restore" \
		"$WORK/hosts.sh" restore_main "$@" >"$WORK/out" 2>&1 && echo 0 || echo $?
	cat "$WORK/out" >&2
}

restore_test_run() {
	bash -c "$WITH_STUBS" _ "$WORK/sbin/veyra-backup" "$WORK/volumes.sh" restore_test \
		>"$WORK/out" 2>&1 && echo 0 || echo $?
	cat "$WORK/out" >&2
}

left_volumes() {
	local name left=0
	while read -r name; do
		if [[ -n $name ]] && docker volume inspect "$name" >/dev/null 2>&1; then left=$((left + 1)); fi
	done <"$APP_DIR/volumes"
	echo "$left"
}
noted_volumes() { grep -c . "$APP_DIR/volumes" || true; }

running_hosts() { compose ps --services --status running | grep -c '^veyra-' || true; }

# The state of the four accounts in one line.
accounts_state() {
	sql "SELECT concat_ws(' ',
		(SELECT count(*) FROM accounts.accounts WHERE \"Id\" = '$ERASED'),
		(SELECT count(*) FROM operations.erasure_records WHERE \"AccountId\" = '$ERASED'),
		(SELECT count(*) FROM accounts.purpose_consents WHERE \"AccountId\" = '$WITHDRAWN' AND \"WithdrawnAtUtc\" IS NULL),
		(SELECT count(*) FROM accounts.feature_choices WHERE \"AccountId\" = '$OPTED_OUT' AND \"IsEnabled\"),
		(SELECT count(*) FROM accounts.purpose_consents WHERE \"AccountId\" = '$UNTOUCHED' AND \"WithdrawnAtUtc\" IS NULL),
		(SELECT count(*) FROM accounts.feature_choices WHERE \"AccountId\" = '$UNTOUCHED' AND \"IsEnabled\"),
		(SELECT \"Version\" FROM accounts.privacy_settings WHERE \"Id\" = '$UNTOUCHED'))"
}

# The rights that a change and its sync hint need: the API raises the message, the worker claims it, loads the account
# with its sessions, reads the push tokens, records the attempt and marks the message.
check_message_path() {
	local stage=$1
	sql "DELETE FROM operations.\"OutboxMessageConsumers\" WHERE \"Id\" = '$MESSAGE';
		DELETE FROM operations.\"OutboxMessages\" WHERE \"Id\" = '$MESSAGE';
		DELETE FROM notifications.push_attempts WHERE \"DeviceId\" = '$UNTOUCHED'" >/dev/null
	# Already processed, so that the running worker leaves this row to the statements below.
	check "$stage: veyra_api raises a message" 0 "$(as_role veyra_api "INSERT INTO operations.\"OutboxMessages\"
		(\"Id\",\"Payload\",\"EventType\",\"CreatedAtUtc\",\"RetryCount\",\"Processed\",\"Kind\")
		VALUES ('$MESSAGE','{}','restore-test',now(),0,true,0)")"
	check "$stage: veyra_jobs sends its sync hint" 0 "$(as_role veyra_jobs "
		UPDATE operations.\"OutboxMessages\" SET \"LockToken\" = '$MESSAGE', \"LockedUntilUtc\" = now() WHERE \"Id\" = '$MESSAGE';
		SELECT * FROM accounts.accounts WHERE \"Id\" = '$UNTOUCHED';
		SELECT * FROM accounts.device_sessions WHERE \"AccountId\" = '$UNTOUCHED';
		SELECT * FROM notifications.push_devices WHERE \"AccountId\" = '$UNTOUCHED';
		INSERT INTO notifications.push_attempts (\"Id\",\"DeviceId\",\"Outcome\",\"AtUtc\") VALUES ('$MESSAGE','$UNTOUCHED',0,now());
		INSERT INTO operations.\"OutboxMessageConsumers\" (\"Id\",\"Name\") VALUES ('$MESSAGE','restore-test');
		UPDATE operations.\"OutboxMessages\" SET \"ProcessedAtUtc\" = now(), \"LockToken\" = NULL WHERE \"Id\" = '$MESSAGE'")"
}

# --- rows ---------------------------------------------------------------------------------------------------------------

# Erased and withdrawn only after the record was exported, so only the export of veyra-restore knows of them.
LATE_ERASED=00000000-0000-4000-8000-0000000000e1
LATE_WITHDRAWN=00000000-0000-4000-8000-0000000000e2
late_state() {
	sql "SELECT concat_ws(' ',
		(SELECT count(*) FROM accounts.accounts WHERE \"Id\" = '$LATE_ERASED'),
		(SELECT count(*) FROM operations.erasure_records WHERE \"AccountId\" = '$LATE_ERASED'),
		(SELECT count(*) FROM accounts.purpose_consents WHERE \"AccountId\" = '$LATE_WITHDRAWN' AND \"WithdrawnAtUtc\" IS NULL))"
}

for account in "$ERASED" "$WITHDRAWN" "$OPTED_OUT" "$UNTOUCHED" "$LATE_ERASED" "$LATE_WITHDRAWN"; do
	sql "INSERT INTO accounts.accounts (\"Id\",\"Issuer\",\"Subject\",\"Language\",\"TimeZoneId\",\"CreatedAtUtc\",\"Version\")
			VALUES ('$account','restore','$account',0,'Europe/Brussels',now(),1);
		INSERT INTO accounts.privacy_settings (\"Id\",\"Version\") VALUES ('$account',1);
		INSERT INTO accounts.purpose_consents (\"Id\",\"Purpose\",\"TextVersion\",\"GivenAtUtc\",\"AccountId\")
			VALUES ('$account',0,'1',now() - interval '1 day','$account');
		INSERT INTO accounts.feature_choices (\"Feature\",\"AccountId\",\"IsEnabled\",\"ChangedAtUtc\")
			VALUES (0,'$account',true,now() - interval '1 day');
		INSERT INTO accounts.device_sessions (\"Id\",\"FamilyId\",\"TokenHash\",\"Kind\",\"IssuedAtUtc\",\"ExpiresAtUtc\",\"IsRevoked\",\"AccountId\")
			VALUES ('$account','$account','$account',0,now() - interval '1 hour',now() + interval '1 day',false,'$account');
		INSERT INTO notifications.push_devices (\"Id\",\"AccountId\",\"SessionFamilyId\",\"Token\",\"TokenHash\",\"RegisteredAtUtc\",\"Version\")
			VALUES ('$account','$account','$account','$account','$account',now(),1)" >/dev/null
done

check_message_path "before the restore"

# --- restore test of a fresh dump -----------------------------------------------------------------------------------

check "veyra-backup restore-test passes on the migrated database" 0 "$(restore_test_run)"
check "its database had a volume" 1 "$(noted_volumes)"
check "which is gone after a success" 0 "$(left_volumes)"
: >"$APP_DIR/volumes"
printf 'DO $$ BEGIN RAISE EXCEPTION %s; END $$;\n' "'forced failure'" >"$release_dir/sql/restore-checks.sql"
check "a failing restore check fails the restore test" 1 "$(restore_test_run)"
check "its database had a volume" 1 "$(noted_volumes)"
check "which is gone after a failure" 0 "$(left_volumes)"
cp "$DEPLOY_DIR/sql/restore-checks.sql" "$release_dir/sql/"

# --- dump, later choices, record -----------------------------------------------------------------------------------------

"$WORK/sbin/veyra-backup" dump
dump=$(find "$APP_DIR/backups" -maxdepth 1 -name 'dump-*.dump' | head -n 1)
cp "$dump" "$WORK/veyra.dump"
sql "DELETE FROM accounts.accounts WHERE \"Id\" = '$ERASED';
	INSERT INTO operations.erasure_records (\"AccountId\",\"ErasedAtUtc\") VALUES ('$ERASED',now());
	UPDATE accounts.purpose_consents SET \"WithdrawnAtUtc\" = now() WHERE \"AccountId\" = '$WITHDRAWN';
	UPDATE accounts.feature_choices SET \"IsEnabled\" = false, \"ChangedAtUtc\" = now() WHERE \"AccountId\" = '$OPTED_OUT'" >/dev/null
"$WORK/sbin/veyra-recovery-record" export "$WORK/record.csv"
# A change after the record, which only a restore of the dump takes back.
sql "UPDATE accounts.accounts SET \"Language\" = 1 WHERE \"Id\" = '$UNTOUCHED'" >/dev/null
sql "DELETE FROM accounts.accounts WHERE \"Id\" = '$LATE_ERASED';
	INSERT INTO operations.erasure_records (\"AccountId\",\"ErasedAtUtc\") VALUES ('$LATE_ERASED',now());
	UPDATE accounts.purpose_consents SET \"WithdrawnAtUtc\" = now() WHERE \"AccountId\" = '$LATE_WITHDRAWN'" >/dev/null
check "the exported record does not know the later erasure" 0 "$(grep -c -e "$LATE_ERASED" -e "$LATE_WITHDRAWN" "$WORK/record.csv" || true)"
language() { sql "SELECT \"Language\" FROM accounts.accounts WHERE \"Id\" = '$UNTOUCHED'"; }

# --- veyra-restore --------------------------------------------------------------------------------------------------------

# require_root and the health checks are real here: the test runs as root, next to the containers.
safety_dumps() { if [[ -d $APP_DIR/backups/safety ]]; then find "$APP_DIR/backups/safety" -maxdepth 1 -name '*.dump' | wc -l | tr -d ' '; else echo 0; fi; }
scratch_left() { docker ps -aq --filter name=veyra-restore-rehearsal- | wc -l | tr -d ' '; }
started() { grep -c '^systemctl start' "$APP_DIR/systemctl" || true; }
marked() {
	local name=$1
	[[ -e $APP_DIR/$name ]] && echo yes || echo no
}

dumps=$(safety_dumps)
: >"$APP_DIR/systemctl"
check "a dry run passes its rehearsal" 0 "$(restore_run "$WORK/veyra.dump" "$WORK/record.csv")"
check "and changes nothing" 1 "$(language)"
check "and leaves no throw-away database" 0 "$(scratch_left)"

head -c 2000 "$WORK/veyra.dump" >"$WORK/cut.dump"
check "a cut-off dump is refused" 2 "$(restore_run "$WORK/cut.dump" "$WORK/record.csv" --commit)"

sql "CREATE DATABASE foreign_app" >/dev/null
compose exec -T postgres psql -v ON_ERROR_STOP=1 -U postgres -d foreign_app -q -c 'CREATE TABLE things (id integer)'
compose exec -T postgres pg_dump -U postgres -Fc foreign_app >"$WORK/foreign.dump"
sql "DROP DATABASE foreign_app" >/dev/null
check "a dump of another database is refused" 2 "$(restore_run "$WORK/foreign.dump" "$WORK/record.csv" --commit)"
check "before anything changes" "1 3 no 0 $dumps" "$(language) $(running_hosts) $(marked restore-in-progress) $(started) $(safety_dumps)"
check "and leaves no throw-away database" 0 "$(scratch_left)"

# Two tries that fail on the live database.
export FAIL_LIVE=1
check "a failure after the database was replaced exits 1" 1 "$(restore_run "$WORK/veyra.dump" "$WORK/record.csv" --commit)"
check "and leaves no host container that a reboot could start" 0 "$(compose ps -a --services | grep -c '^veyra-' || true)"
check "and the timers stopped" 0 "$(started)"
check "the restore is marked unfinished" yes "$(marked restore-in-progress)"
safety=$(sed -n 's/^safety=//p' "$APP_DIR/restore-in-progress")
check "the mark names one new safety dump" "$((dumps + 1)) yes" "$(safety_dumps) $([[ -f $safety ]] && echo yes || echo no)"
check "the dump refuses meanwhile" 1 "$("$WORK/sbin/veyra-backup" dump >/dev/null 2>&1 && echo 0 || echo $?)"
check "a second try fails too" 1 "$(restore_run "$WORK/veyra.dump" "$WORK/record.csv" --commit)"
check "it names the same safety dump" "$safety" "$(sed -n 's/^safety=//p' "$APP_DIR/restore-in-progress")"
check "which is still there, with no second one" "$((dumps + 1)) yes" "$(safety_dumps) $([[ -f $safety ]] && echo yes || echo no)"
check "the joined record is kept beside the mark, for root only" 600 "$(stat -c %a "$APP_DIR/restore-record.csv")"
check "and the failure prints it" yes "$(grep -qF "$safety" "$WORK/out" && echo yes || echo no)"
unset FAIL_LIVE

check "the same command again restores" 0 "$(restore_run "$WORK/veyra.dump" "$WORK/record.csv" --commit)"
check "the database is the one of the dump" 0 "$(language)"
# erased: account, erasure record; standing consent; enabled feature; then the untouched consent, feature and version.
check "the choices of the record are applied, the untouched account is not touched" "0 1 0 0 1 1 1" "$(accounts_state)"
check "the erasure and the withdrawal made after the export are applied too" "0 1 0" "$(late_state)"
check "the kept record went with the mark" no "$(marked restore-record.csv)"
check "every device session ended" 0 "$(sql 'SELECT count(*) FROM accounts.device_sessions')"
check "the hosts run and passed the checks on their containers" 3 "$(running_hosts)"
check "the timers were started once" 1 "$(started)"
check "the mark is gone" no "$(marked restore-in-progress)"
check "no private copy of the dump is left" 0 "$(find "$APP_DIR/backups" -maxdepth 1 -name '.restore.*' | wc -l | tr -d ' ')"

# --- a dump older than a migration, and one newer than the release ------------------------------------------------

probe_state() {
	sql "SELECT concat_ws(' ', to_regclass('operations.restore_probe') IS NOT NULL,
		(SELECT count(*) FROM \"__EFMigrationsHistory\" WHERE \"MigrationId\" = '99999999999999_RestoreProbe'))"
}
export PROBE_MIGRATION=1
docker run -d --name veyra-restore-rehearsal-999999 --network none --volume /var/lib/postgresql/data --entrypoint sleep \
	"$(docker inspect --format '{{.Image}}' "$(compose ps -q postgres)")" 60 >/dev/null
check "a throw-away database of a killed run is there" 1 "$(scratch_left)"
check "the timer's command sweeps it" 0 "$("$WORK/sbin/veyra-backup" sweep >/dev/null 2>&1 && echo 0 || echo $?)"
check "and it is gone" 0 "$(scratch_left)"
check "a dump from before a migration restores" 0 "$(restore_run "$WORK/veyra.dump" "$WORK/record.csv" --commit)"
check "and is migrated" "t 1" "$(probe_state)"
unset PROBE_MIGRATION
compose exec -T postgres pg_dump -U postgres -Fc --exclude-schema=hangfire veyra >"$WORK/newer.dump"
check "a dump with a migration that the release does not know is refused" 2 \
	"$(restore_run "$WORK/newer.dump" "$WORK/record.csv" --commit)"
check "with the migration named" yes "$(grep -qF 99999999999999_RestoreProbe "$WORK/out" && echo yes || echo no)"
check "and nothing changed" "3 no" "$(running_hosts) $(marked restore-in-progress)"

# --- rollback between two real grants files ---------------------------------------------------------------------------

B=sha-111111111111
cp -r "$release_dir" "$APP_DIR/releases/$B"
echo 2 >"$APP_DIR/releases/$B/release-order"
echo 'GRANT SELECT ON TABLE operations.restore_probe TO veyra_api;' >>"$APP_DIR/releases/$B/sql/grants.sql"
ln -sfn "$APP_DIR/releases/$B" "$APP_DIR/current"
ln -sfn "$APP_DIR/releases/$B" "$APP_DIR/migrated"
ln -sfn "$release_dir" "$APP_DIR/previous"
reads_probe() { as_role veyra_api 'SELECT count(*) FROM operations.restore_probe' 2>/dev/null; }
compose exec -T postgres psql -v ON_ERROR_STOP=1 -U postgres -d veyra -q -f - <"$release_dir/sql/grants.sql" >/dev/null
check "the older grants take the right on the newer table away" 1 "$(reads_probe)"
deploy_run() {
	bash -c "$WITH_STUBS" _ "$WORK/sbin/veyra-deploy-root" "$WORK/deploy.sh" "$@" \
		>"$WORK/out" 2>&1 && echo 0 || echo $?
	cat "$WORK/out" >&2
}
check "a rollback to the older release passes" 0 "$(deploy_run rollback)"
check "and the running release still reads the newer table" 0 "$(reads_probe)"
ln -sfn "$APP_DIR/releases/$B" "$APP_DIR/current"
check "a deployment of the older release over the newer one passes" 0 "$(deploy_run deploy "$RELEASE" force)"
check "and keeps the right on the newer table" 0 "$(reads_probe)"

# A third release whose grants take a right away that the older one had.
ln -sfn "$APP_DIR/releases/$B" "$APP_DIR/current"
ln -sfn "$release_dir" "$APP_DIR/previous"
echo 'REVOKE SELECT ON TABLE notifications.push_devices FROM veyra_jobs;' >>"$APP_DIR/releases/$B/sql/grants.sql"
ln -sfn "$APP_DIR/releases/$B" "$APP_DIR/migrated"
check "a rollback that would lose a right is refused" 2 "$(deploy_run rollback)"
check "with that right named, once" 1 "$(grep -c 'notifications.push_devices' "$WORK/out")"
check "and the comparison changed no right" 0 "$(as_role veyra_api 'SELECT count(*) FROM operations.restore_probe')"
check "with force it passes" 0 "$(deploy_run rollback force)"

# Grants that name a table which is gone, as after a drop or a rename, cannot be compared.
C=sha-222222222222
cp -r "$release_dir" "$APP_DIR/releases/$C"
echo 'GRANT SELECT ON TABLE operations.gone TO veyra_api;' >>"$APP_DIR/releases/$C/sql/grants.sql"
ln -sfn "$APP_DIR/releases/$C" "$APP_DIR/previous"
check "a rollback whose rights cannot be compared is refused" 2 "$(deploy_run rollback)"
check "with the reason of PostgreSQL" yes "$(grep -qF 'operations.gone" does not exist' "$WORK/out" && echo yes || echo no)"

compose stop veyra-api veyra-jobs veyra-web >/dev/null
echo safety=none >"$APP_DIR/restored-unhealthy"
check "start brings the hosts of the current release back" 0 "$(deploy_run start)"
check "they run" 3 "$(running_hosts)"
check "and the marker of the unhealthy restore is gone" no "$(marked restored-unhealthy)"

# --- a new server ------------------------------------------------------------------------------------------------------

compose rm --stop --force veyra-api veyra-jobs veyra-web >/dev/null
sql_admin() {
	local statement=$1
	compose exec -T postgres psql -v ON_ERROR_STOP=1 -U postgres -d postgres -q -c "$statement"
}
sql_admin 'DROP DATABASE veyra WITH (FORCE)'
rm -rf "$APP_DIR/current" "$APP_DIR/previous" "$APP_DIR/migrated" "${APP_DIR:?}/releases/$B"
check "provision.sh marks the new server" 0 "$(bash -c 'set -euo pipefail; source "$1"; mark_waiting_for_restore' _ \
	"$WORK/sbin/provision.sh" >/dev/null 2>&1 && echo 0 || echo $?)"
check "a deployment installs the release and waits" 4 "$(deploy_run deploy "$RELEASE")"
check "with PostgreSQL only" 0 "$(running_hosts)"
check "with the release current" "$RELEASE" "$(basename "$(readlink -f "$APP_DIR/current")")"
check "and the empty database migrated" 0 "$(sql 'SELECT count(*) FROM accounts.accounts')"
check "nothing is dumped" 1 "$("$WORK/sbin/veyra-backup" dump >/dev/null 2>&1 && echo 0 || echo $?)"
check "nor recorded" 1 "$("$WORK/sbin/veyra-recovery-record" push >/dev/null 2>&1 && echo 0 || echo $?)"
check "a restore without backup settings passes" 0 "$(restore_run "$WORK/veyra.dump" "$WORK/record.csv" --commit)"
check "the server no longer waits" no "$(marked waiting-for-restore)"
check "the hosts run" 3 "$(running_hosts)"
check "with the rows of the dump" "0 1 0 0 1 1 1" "$(accounts_state)"
check "the deployment job can then run again for the installed release" 0 "$(deploy_run deploy "$RELEASE" force)"
check_message_path "after the restore"

echo
if ((failures > 0)); then
	echo "$failures test(s) failed"
	exit 1
fi
echo "All tests passed"
