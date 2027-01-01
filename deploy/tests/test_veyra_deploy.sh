#!/usr/bin/env bash
# Tests of the deployment, backup, recovery and provisioning scripts of deploy/server, with stand-ins for Docker and the
# server. Needs Linux (real symbolic links) and openssl; backend.yml runs it on the GitHub runner.
#
# Usage: bash deploy/tests/test_veyra_deploy.sh
# Exit codes: 0 all tests passed, 1 a test failed.
set -uo pipefail

SERVER_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")/../server" && pwd)
WORK=$(mktemp -d)
trap 'rm -rf "$WORK"' EXIT
failures=0

# The programs of a fresh strict-mode shell. The first sources a script, the second a script and its stand-ins; both then
# run the rest of their arguments. Their parameters belong to that shell, so they stay unexpanded here.
# shellcheck disable=SC2016
readonly WITH_SCRIPT='set -euo pipefail; source "$1"; shift; "$@"'
# shellcheck disable=SC2016
readonly WITH_STUBS='set -euo pipefail; source "$1"; source "$2"; shift 2; "$@"'
# The command that removes hosts, as it appears in the record of calls.
readonly REMOVE_HOSTS="rm --stop"

check() {
	local name=$1 expected=$2 actual=$3
	if [[ $actual == "$expected" ]]; then
		echo "ok   $name"
	else
		echo "FAIL $name: expected '$expected', got '$actual'"
		failures=$((failures + 1))
	fi
}

# The exit code of a function, run in a fresh strict-mode shell that sourced a script.
status_of() {
	local script=$1
	shift
	# `_` as $0: a script that sees its own name there would run its main function when sourced.
	bash -c "$WITH_SCRIPT" _ "$script" "$@" >"$WORK/out" 2>&1
	echo $?
}

says() {
	local text=$1
	grep -qF -- "$text" "$WORK/out" && echo yes || echo no
}

# A copy of a server script that works below a folder of this run instead of /opt/apps/veyra.
copy_of() {
	local script=$1 app=$2
	sed -e "s|^readonly APP_DIR=.*|readonly APP_DIR=$app|" \
		-e "s|^readonly GATE_TIMEOUT_SECONDS=.*|readonly GATE_TIMEOUT_SECONDS=1|" \
		-e "s|^readonly MEMINFO=.*|readonly MEMINFO=$app/meminfo|" \
		-e "s|^readonly BACKUP=.*|readonly BACKUP=$app/backup|" "$SERVER_DIR/$script" >"$app/$script"
	cp "$SERVER_DIR/veyra-scratch" "$app/"
	echo "$app/$script"
}

# --- forced command and arguments -----------------------------------------------------------------------------------

for command in "status" "public-ready" "rollback" "deploy sha-0123456789ab" "deploy sha-0123456789ab force drill" "rollback force"; do
	check "accepted: $command" 0 "$(status_of "$SERVER_DIR/veyra-deploy" parse_command "$command")"
done
# The command substitution is sent as text, to prove that it is refused rather than run.
# shellcheck disable=SC2016
for command in "" "deploy" "deploy sha-0123456789AB" "deploy main" "status; id" "rollback now" "start" "start force" \
	"deploy sha-0123456789ab force force" 'deploy sha-0123456789ab $(id)' "shell"; do
	check "refused: $command" 1 "$(status_of "$SERVER_DIR/veyra-deploy" parse_command "$command")"
done
SSH_ORIGINAL_COMMAND="bash -i" bash "$SERVER_DIR/veyra-deploy" >"$WORK/out" 2>&1
check "the forced command refuses another program with exit 2" 2 $?

check "root helper refuses a shell" 1 "$(status_of "$SERVER_DIR/veyra-deploy-root" valid_arguments bash)"
check "root helper accepts start" 0 "$(status_of "$SERVER_DIR/veyra-deploy-root" valid_arguments start)"
check "root helper refuses a path as release" 1 "$(status_of "$SERVER_DIR/veyra-deploy-root" valid_arguments deploy ../../etc)"
check "root helper accepts a drill" 0 "$(status_of "$SERVER_DIR/veyra-deploy-root" valid_arguments deploy sha-0123456789ab drill)"

for case in "0159 1" "0200 0" "0529 0" "0530 1" "1400 1"; do
	check "job window at ${case% *}" "${case#* }" "$(status_of "$SERVER_DIR/veyra-deploy-root" in_job_window "${case% *}")"
done

check "heartbeat query takes a release only" 1 \
	"$(status_of "$SERVER_DIR/veyra-deploy-root" jobs_heartbeat_query "sha-0123456789ab'; DROP TABLE x;--")"
check "heartbeat query names the release" 0 "$(status_of "$SERVER_DIR/veyra-deploy-root" jobs_heartbeat_query sha-0123456789ab)"
check "heartbeat query filters on it" yes "$(says "LIKE 'jobs-sha-0123456789ab:%'")"

# --- preflight --------------------------------------------------------------------------------------------------------

app=$WORK/preflight
mkdir -p "$app/secrets/app"
root=$(copy_of veyra-deploy-root "$app")
printf 'x' >"$app/secrets/app/google_client_id"
printf 'x' >"$app/secrets/app/google_web_client_id"
: >"$app/secrets/app/google_web_client_secret"
check "an empty owner secret refuses" 2 "$(status_of "$root" require_owner_secrets)"
check "the refusal names it" yes "$(says google_web_client_secret)"
printf 'x' >"$app/secrets/app/google_web_client_secret"
check "filled owner secrets pass" 0 "$(status_of "$root" require_owner_secrets)"

cat >"$WORK/room-stubs.sh" <<'STUBS'
free_disk_kb() { echo "$FAKE_DISK"; }
STUBS
room() {
	local memory=$1 disk=$2
	printf 'MemAvailable: %s kB\n' "$memory" >"$app/meminfo"
	FAKE_DISK=$disk bash -c "$WITH_STUBS" _ "$root" "$WORK/room-stubs.sh" require_room >"$WORK/out" 2>&1
	echo $?
}
check "enough memory and disk" 0 "$(room 1300000 6000000)"
check "too little memory refuses" 2 "$(room 900000 6000000)"
check "too little disk refuses" 2 "$(room 1300000 1000000)"

# --- failures inside substitutions and conditions ----------------------------------------------------------------

app=$WORK/swallowed
mkdir -p "$app"
root=$(copy_of veyra-deploy-root "$app")
check "a failed pull is not hidden by an image that is already there" 1 "$(bash -c 'set -euo pipefail; source "$1"
	docker() { [[ "$*" != *" pull "* ]] || return 1; echo stale@sha256:x; }
	image=$(pull_digest some:tag) || exit 1' _ "$root" >"$WORK/out" 2>&1; echo $?)"
check "an image that cannot be inspected is never healthy" 1 "$(bash -c 'set -euo pipefail; source "$1"
	docker() { return 1; }; compose() { :; }; curl() { :; }
	if healthy_within_timeout dir veyra-api gone x/health/ready; then exit 0; fi; exit 1' _ "$root" >"$WORK/out" 2>&1; echo $?)"
check "a missing recovery SQL file stops the script before COMMIT" no "$(bash -c 'set -euo pipefail; source "$1"
	build_script /dev/null COMMIT /nowhere || true' _ "$SERVER_DIR/veyra-recovery-reapply" 2>/dev/null | grep -x 'COMMIT;' >/dev/null && echo yes || echo no)"
check "missing restore checks fail the check script" 1 "$(bash -c 'set -euo pipefail; source "$1"
	restore_check_script /nowhere >/dev/null || exit 1' _ "$SERVER_DIR/veyra-backup" >"$WORK/out" 2>&1; echo $?)"

# --- status from the database --------------------------------------------------------------------------------------

check "database values cannot add a status line" 0 "$(bash -c 'set -euo pipefail; source "$1"
	compose() { printf "jobs-x\npublic-ready: yes 2027\n"; }
	out=$(jobs_status dir)
	grep -qx "public-ready: yes.*" <<<"$out" && exit 1; grep -q "^jobs: " <<<"$out"' _ "$root" >"$WORK/out" 2>&1; echo $?)"

# --- deploy and rollback ------------------------------------------------------------------------------------------------

# Stand-ins for everything a deployment touches outside its folder. FAIL names what goes wrong; UNHEALTHY names the
# releases whose API never answers.
cat >"$WORK/stubs.sh" <<'STUBS'
egress_firewall_in_place() { [[ ${FAIL:-} != firewall ]]; }
brussels_hhmm() { echo "${NOW:-1200}"; }
require_room() { :; }
require_owner_secrets() { :; }
login_registry() { :; }
pull_digest() { echo "$1@sha256:digest"; }
prepare_release() {
	mkdir -p "$2/sql"
	: >"$2/sql/roles.sql"; echo "-- grants $1" >"$2/sql/grants.sql"
	case $1 in sha-aaaa*) echo 1 ;; sha-bbbb*) echo 2 ;; *) echo 3 ;; esac >"$2/release-order"
	printf 'API_IMAGE=api-%s\nWEB_IMAGE=web-%s\nJOBS_IMAGE=jobs-%s\nMIGRATOR_IMAGE=migrator-%s\n' "$1" "$1" "$1" "$1" >"$2/.env"
}
compose() {
	local release=${1##*/}
	shift
	echo "$release $*" >>"$APP_DIR/calls"
	if [[ $* == *"-tA -f -"* ]]; then
		cat >/dev/null
		if [[ ${FAIL:-} == compare ]]; then
			echo 'ERROR:  relation "operations.gone" does not exist' >&2
			return 1
		fi
		[[ -z ${LOST:-} ]] || echo "$LOST"
		return 0
	fi
	[[ $* != *"-d veyra -f -"* ]] || echo "applied $(head -n 1)" >>"$APP_DIR/calls"
	case "$*" in
		"config --services") [[ ${FAIL:-} != services ]] || return 1 ;;&
		"config --services") printf 'postgres\nveyra-api\nveyra-jobs\nveyra-web\n' ;;
		"up -d --no-deps"*) [[ ${FAIL:-} != up ]] ;;
		*"run --rm migrator"*) [[ ${FAIL:-} != migration ]] ;;
	esac
}
docker() { :; }
healthy_within_timeout() { [[ " ${UNHEALTHY:-} " != *" ${1##*/} "* && $4 != "$DRILL_URL" ]]; }
jobs_alive_within_timeout() { [[ ${FAIL:-} != jobs || $3 != sha-bbbbbbbbbbbb ]]; }
STUBS

A=sha-aaaaaaaaaaaa
B=sha-bbbbbbbbbbbb
app=$WORK/deploy
mkdir -p "$app/releases"
printf '#!/usr/bin/env bash\necho "$*" >>"%s/backup-calls"\n' "$app" >"$app/backup"
chmod +x "$app/backup"
root=$(copy_of veyra-deploy-root "$app")

run() {
	bash -c "$WITH_STUBS" _ "$root" "$WORK/stubs.sh" "$@" >"$WORK/out" 2>&1
	echo $?
}
linked() {
	local name=$1
	basename "$(readlink -f "$app/$name" 2>/dev/null)" 2>/dev/null
}

check "a first release that is unhealthy fails with 1" 1 "$(UNHEALTHY=$A run deploy $A)"
check "and is not current" no "$([[ -e $app/current ]] && echo yes || echo no)"
check "a first release succeeds" 0 "$(run deploy $A)"
check "it is current" $A "$(linked current)"
check "the dump comes before the migration" "pre-deploy $A" "$(tail -n 1 "$app/backup-calls")"
check "the running release is not deployed again" 2 "$(run deploy $A)"
check "a drill without an earlier release refuses" 2 "$(run deploy $A drill)"
check "the job window refuses" 2 "$(NOW=0300 run deploy $B)"
check "force passes the job window and a second release deploys" 0 "$(NOW=0300 run deploy $B force)"
check "previous is the first" $A "$(linked previous)"
check "a missing firewall refuses" 2 "$(FAIL="firewall" run deploy $A)"
check "rollback goes back" 0 "$(run rollback)"
check "current after the rollback" $A "$(linked current)"
check "an unhealthy release rolls back with 3" 3 "$(UNHEALTHY=$B run deploy $B)"
check "the fallback is current" $A "$(linked current)"
check "a release without a heartbeat rolls back" 3 "$(FAIL="jobs" run deploy $B)"
check "a failed migration exits 1" 1 "$(FAIL="migration" run deploy $B)"
check "and leaves the current release" $A "$(linked current)"
check "a drill rolls back with 3" 3 "$(run deploy $B drill)"
check "after a drill, rollback may return to the drilled release" $B "$(linked previous)"
check "an unhealthy fallback exits 1, never 3" 1 "$(UNHEALTHY="$A $B" run deploy $B)"
check "rollback to an unhealthy release fails" 1 "$(UNHEALTHY="$A $B" run rollback)"
rm "$app/previous"
check "rollback without a previous release refuses" 2 "$(run rollback)"

# --- grants of the newest migrated release, and services that cannot be listed -------------------------------------

granted() { grep '^applied ' "$app/calls" | tail -n 1; }
ln -sfn "$app/releases/$A" "$app/current"
run deploy $B >/dev/null
check "a newer release applies its own grants" "applied -- grants $B" "$(granted)"
: >"$app/calls"
check "rollback to the older release" 0 "$(run rollback)"
check "applies the grants of the newest migrated release" "applied -- grants $B" "$(granted)"
: >"$app/calls"
check "a drill that installs the older release rolls back" 3 "$(run deploy $A drill)"
check "keeps the grants of the newest migrated release" "applied -- grants $B" "$(granted)"
check "no older grants were applied" 0 "$(grep -c "applied -- grants $A" "$app/calls")"
: >"$app/calls"
C=sha-cccccccccccc
check "a fall-back from an unhealthy release" 3 "$(UNHEALTHY=$C run deploy $C)"
check "keeps the grants of the newest migrated release, the refused one" "applied -- grants $C" "$(granted)"
run deploy $B >/dev/null
: >"$app/calls"
ln -sfn "$app/releases/$A" "$app/previous"
: >"$app/calls"
check "a rollback that loses rights is refused" 2 "$(LOST="veyra_jobs SELECT retail.chains" run rollback)"
check "and names them" yes "$(says "veyra_jobs SELECT retail.chains")"
check "and starts nothing" 0 "$(grep -c ' up ' "$app/calls")"
check "with force it goes back" 0 "$(LOST="veyra_jobs SELECT retail.chains" run rollback force)"
run rollback force >/dev/null
: >"$app/calls"
run deploy $B >/dev/null
ln -sfn "$app/releases/$A" "$app/previous"
: >"$app/calls"
check "a rollback whose rights cannot be compared is refused" 2 "$(FAIL="compare" run rollback)"
check "with the reason" yes "$(says 'relation "operations.gone" does not exist')"
check "and starts nothing" 0 "$(grep -c ' up ' "$app/calls")"
check "with force it goes back" 0 "$(FAIL="compare" run rollback force)"
check "the fall-back of a failed deployment needs no comparison" 3 "$(FAIL="compare" UNHEALTHY=$B run deploy $B)"

# 3 and 4: the marker of a restore whose hosts did not pass, and `start`
unhealthy=$app/restored-unhealthy
marked_unhealthy() { echo "safety=none" >"$unhealthy"; }
still_marked() { [[ -e $unhealthy ]] && echo yes || echo no; }
marked_unhealthy
check "a deployment that fails without a healthy fall-back keeps the marker" 1 "$(UNHEALTHY="$A $B" run deploy $B)"
check "so it is there" yes "$(still_marked)"
check "a healthy deployment" 0 "$(run deploy $B)"
check "clears it" no "$(still_marked)"
marked_unhealthy
check "a healthy rollback" 0 "$(run rollback)"
check "clears it" no "$(still_marked)"
marked_unhealthy
check "a fall-back to a healthy release" 3 "$(UNHEALTHY=$B run deploy $B)"
check "clears it" no "$(still_marked)"
marked_unhealthy
: >"$app/calls"
check "start of an unhealthy release fails" 1 "$(UNHEALTHY=$A run start)"
check "and keeps the marker" yes "$(still_marked)"
: >"$app/calls"
check "start" 0 "$(run start)"
check "starts the hosts of the current release" 1 "$(grep -c "^$A up -d --no-deps.* veyra-api veyra-jobs veyra-web" "$app/calls")"
check "applies the grants in force first" 1 "$(grep -c '^applied ' "$app/calls")"
check "clears the marker" no "$(still_marked)"
check "a failing start of the hosts exits 1" 1 "$(FAIL="up" run start)"
check "start needs a firewall" 2 "$(FAIL="firewall" run start)"
: >"$app/calls"
echo x >"$app/restore-in-progress"
check "start is refused while a restore is unfinished" 2 "$(run start)"
rm "$app/restore-in-progress"; echo x >"$app/waiting-for-restore"
check "and while one is awaited" 2 "$(run start)"
rm "$app/waiting-for-restore"
check "and starts nothing then" 0 "$(grep -c ' up ' "$app/calls")"
check "without a release there is nothing to start" 2 "$(mv "$app/current" "$app/current.off"; run start; mv "$app/current.off" "$app/current")"

# 6: the sweep holds the lock for a moment
sed -i "s|^readonly LOCK_FILE=.*|readonly LOCK_FILE=$app/lock|" "$root"
held_for() {
	local seconds=$1
	rm -f "$app/held"
	(exec 9>"$app/lock"; flock 9; : >"$app/held"; sleep "$seconds") &
	while [[ ! -e $app/held ]]; do sleep 0.1; done
}
held_for 2
check "a deployment or restore waits for a lock that is soon free" 0 "$(run take_lock)"
wait
check "it waits 30 seconds" 30 "$(bash -c 'source "$1"; echo "$LOCK_WAIT_SECONDS"' _ "$root")"
sed -i "s|^readonly LOCK_WAIT_SECONDS=.*|readonly LOCK_WAIT_SECONDS=1|" "$root"
held_for 3
check "and gives up on a lock that stays held" 1 "$(run take_lock)"
wait
check "a rollback without a service list refuses" 1 "$(FAIL="services" run rollback)"
check "and starts nothing" 0 "$(grep -c ' up ' "$app/calls")"

# --- backup state -----------------------------------------------------------------------------------------------------

app=$WORK/backup
mkdir -p "$app/secrets/backup" "$app/backups/state"
backup_status() { APP_DIR=$app bash "$SERVER_DIR/veyra-backup" status >"$WORK/out" 2>&1; }
backup_status
check "without settings the server is not public-ready" yes "$(says "public-ready: no")"
check "the reason is named" yes "$(says "secrets/backup/age_recipient is empty")"
for name in age_recipient s3_url s3_region s3_access_key_id s3_secret_access_key; do
	printf 'x\n' >"$app/secrets/backup/$name"
done
now=$(date +%s)
mark() {
	local name=$1 value=$2
	printf '%s\n' "$value" >"$app/backups/state/$name"
}
mark dump_uploaded_at "$now"
mark record_uploaded_at "$now"
mark drill_passed_at "$now"
backup_status
check "recent copies and drill are public-ready" yes "$(grep -qx "public-ready: yes" "$WORK/out" && echo yes || echo no)"
for stale in "dump_uploaded_at 50400" "record_uploaded_at 4200" "drill_passed_at 8640000"; do
	mark "${stale% *}" $((now - ${stale#* }))
	backup_status
	check "an old ${stale% *} is not public-ready" yes "$(says "public-ready: no")"
	mark "${stale% *}" "$now"
done
printf 'not-a-key\n' >"$app/secrets/backup/age_recipient"
check "a mistyped recipient never gives a clear dump" 1 "$(APP_DIR=$app status_of "$SERVER_DIR/veyra-backup" recipient)"
check "a drill object of another name is refused" 1 "$(APP_DIR=$app status_of "$SERVER_DIR/veyra-backup" drill_passed ../x)"
check "usage exits 2" 2 "$(APP_DIR=$app status_of "$SERVER_DIR/veyra-backup" main dump extra)"

# --- recovery record ----------------------------------------------------------------------------------------------------

id=00000000-0000-4000-8000-000000000001
for line in "E,$id,,2027-01-02T03:04:05.123456Z" "W,$id,0,2027-01-02T03:04:05Z" "F,$id,3,2027-01-02T03:04:05Z"; do
	check "record line accepted: ${line%%,*}" 0 "$(status_of "$SERVER_DIR/veyra-recovery-reapply" valid_record_line "$line")"
done
for line in "" "E,$id,1,2027-01-02T03:04:05Z" "W,$id,,2027-01-02T03:04:05Z" "E,$id,,2027-13-02T03:04:05Z" \
	"E,x,,2027-01-02T03:04:05Z" '\.' "E,$id,,2027-01-02T03:04:05Z; DROP TABLE accounts.accounts"; do
	check "record line refused: $line" 1 "$(status_of "$SERVER_DIR/veyra-recovery-reapply" valid_record_line "$line")"
done
printf 'E,%s,,2027-01-02T03:04:05Z\nanything\n' "$id" >"$WORK/record.csv"
APP_DIR=$app bash "$SERVER_DIR/veyra-recovery-reapply" "$WORK/record.csv" >"$WORK/out" 2>&1
check "one bad line refuses the file with exit 3" 3 $?

# --- dumps, upload and record push ----------------------------------------------------------------------------------

app=$WORK/dumps
mkdir -p "$app/secrets/backup" "$app/backups/pre-deploy" "$app/backups/state" "$app/current"
# Stand-ins for Docker, age and curl. CALLS holds one line per call, STDIN what curl read.
cat >"$WORK/backup-stubs.sh" <<'STUBS'
docker() {
	echo "docker $*" >>"$APP_DIR/calls"
	case "$*" in
		ps*) echo database ;;
		*pg_database*) echo "${DATABASE_EXISTS-1}" ;;
		*pg_dump*) [[ ${FAIL:-} != dump ]] && echo "dump-content" ;;
		*"-c COPY"*) echo "${RECORD-E,x,,y}" ;;
		"inspect --format"*) echo image ;;
		*restore-checks*) : ;;
		*"psql -v ON_ERROR_STOP=1"*) cat >/dev/null; [[ ${FAIL:-} != restore ]] ;;
		*"pg_restore"*) cat >/dev/null ;;
	esac
}
age() { echo "age-encryption.org/v1"; cat >/dev/null 2>&1 || true; }
curl() {
	echo "curl $*" >>"$APP_DIR/calls"
	cat >>"$APP_DIR/stdin"
	[[ ${FAIL:-} != upload || $* != *--upload-file* ]]
}
STUBS

# Runs a function of a backup script with the stand-ins, in a fresh strict-mode shell.
backup_run() {
	local script=$1
	shift
	APP_DIR=$app bash -c "$WITH_STUBS" _ "$SERVER_DIR/$script" \
		"$WORK/backup-stubs.sh" "$@" >"$WORK/out" 2>&1
	echo $?
}
called() {
	local text=$1
	grep -qF -- "$text" "$app/calls" && echo yes || echo no
}
count_files() {
	local folder=$1 pattern=$2
	find "$folder" -maxdepth 1 -type f -name "$pattern" | wc -l | tr -d ' '
}

touch -d '31 days ago' "$app/backups/pre-deploy/old.dump"
touch -d '29 days ago' "$app/backups/pre-deploy/young.dump"
touch -d '8 days ago' "$app/backups/dump-old.dump"
check "a dump without settings stays local" 0 "$(backup_run veyra-backup dump)"
check "it is written" 1 "$(count_files "$app/backups" 'dump-2*.dump')"
check "a dump older than 7 days is deleted" no "$([[ -e $app/backups/dump-old.dump ]] && echo yes || echo no)"
check "a pre-deploy dump older than 30 days is deleted by the daily dump" no "$([[ -e $app/backups/pre-deploy/old.dump ]] && echo yes || echo no)"
check "a younger pre-deploy dump stays" yes "$([[ -e $app/backups/pre-deploy/young.dump ]] && echo yes || echo no)"
check "without bucket settings the dead-man URL is not called" no "$(called alive.invalid/never)"
printf 'https://alive.invalid/dump\n' >"$app/secrets/deadman_dump_url"
: >"$app/calls"
backup_run veyra-backup dump >/dev/null
check "a dump that stays on the server pings nothing" no "$(called "--max-time 10")"
check "and says so" yes "$(says "no dead-man ping")"
rm "$app/secrets/deadman_dump_url"
printf 'not-a-key\n' >"$app/secrets/backup/age_recipient"
rm -f "$app/backups/"dump-* "$app/backups/pre-deploy/"*
: >"$app/calls"
check "an invalid recipient fails the dump" 1 "$(backup_run veyra-backup dump)"
check "and writes no plaintext" 0 "$(count_files "$app/backups" 'dump-*')"
check "and uploads nothing" no "$(called --upload-file)"
check "an invalid recipient fails the pre-deploy dump" 1 "$(backup_run veyra-backup pre_deploy sha-0123456789ab)"
check "which writes no plaintext either" 0 "$(count_files "$app/backups/pre-deploy" '*')"
rm "$app/secrets/backup/age_recipient"
check "a failed dump exits 1" 1 "$(FAIL="dump" backup_run veyra-backup dump)"
check "and leaves no partial file" 0 "$(count_files "$app/backups" '*.partial')"

# Expired dumps go before the new one is written, so that a full disk frees itself.
expired() {
	mkdir -p "$app/backups/safety"
	rm -f "$app/backups/"dump-* "$app/backups/pre-deploy/"* "$app/backups/safety/"*
	for name in "$@"; do
		echo content >"$app/backups/${name%:*}"
		touch -d "${name#*:} days ago" "$app/backups/${name%:*}"
	done
}
kept() { (cd "$app/backups" && find . -type f -name '*.dump*' | sed 's|^\./||' | sort | paste -sd' '); }
expired dump-older.dump:20 dump-newest.dump:9 pre-deploy/old.dump:31 safety/old.dump:31 safety/young.dump:29
: >"$app/backups/dump-empty.dump"
check "a dump that cannot be written" 1 "$(FAIL="dump" backup_run veyra-backup dump)"
check "has removed what expired, but not the newest usable dump" "dump-empty.dump dump-newest.dump safety/young.dump" "$(kept)"
rm "$app/backups/dump-empty.dump"
expired dump-older.dump:20 dump-newest.dump:9 pre-deploy/old.dump:31
check "so does one without PostgreSQL" 1 "$(bash -c 'exit 0'; APP_DIR=$app bash -c 'set -euo pipefail; source "$1"; postgres_container() { :; }; dump' _ \
	"$SERVER_DIR/veyra-backup" >"$WORK/out" 2>&1; echo $?)"
check "which removes them too" "dump-newest.dump" "$(kept)"
check "a successful dump then" 0 "$(backup_run veyra-backup dump)"
check "removes the expired one it had kept" 1 "$(count_files "$app/backups" 'dump-*')"
rm -rf "$app/backups/safety"

rm -f "$app/backups/pre-deploy/"*
for day in 1 2 3 4 5 6; do touch -d "$day days ago" "$app/backups/pre-deploy/older-$day.dump"; done
check "a pre-deploy dump is written" 0 "$(backup_run veyra-backup pre_deploy sha-0123456789ab)"
check "only the last 5 are kept" 5 "$(count_files "$app/backups/pre-deploy" '*.dump')"
check "the new one is among them" 1 "$(count_files "$app/backups/pre-deploy" '*-sha-0123456789ab.dump')"
rm -f "$app/backups/pre-deploy/"*
check "without a database there is nothing to dump" 0 "$(DATABASE_EXISTS="" backup_run veyra-backup pre_deploy sha-0123456789ab)"
check "and no file" 0 "$(count_files "$app/backups/pre-deploy" '*')"

printf 'age1%s\n' qqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqqq >"$app/secrets/backup/age_recipient"
printf 'https://bucket.invalid/veyra\n' >"$app/secrets/backup/s3_url"
printf 'eu-test-1\n' >"$app/secrets/backup/s3_region"
printf 'THE-KEY-ID\n' >"$app/secrets/backup/s3_access_key_id"
printf 'THE-SECRET-KEY\n' >"$app/secrets/backup/s3_secret_access_key"
printf 'PGDMP plaintext' >"$WORK/plain"
: >"$app/calls"
check "a file that is not an age file is never uploaded" 1 "$(backup_run veyra-backup upload "$WORK/plain" dumps/x)"
check "curl is not even called" no "$(called curl)"
printf 'age-encryption.org/v1\nbody' >"$WORK/object"
: >"$app/calls"; : >"$app/stdin"
check "an upload succeeds" 0 "$(backup_run veyra-backup upload "$WORK/object" dumps/x)"
check "no key is in the arguments" no "$(grep -qE 'THE-KEY-ID|THE-SECRET-KEY' "$app/calls" && echo yes || echo no)"
check "the keys reach curl on standard input" yes "$(grep -qF 'user = "THE-KEY-ID:THE-SECRET-KEY"' "$app/stdin" && echo yes || echo no)"

backup_run veyra-backup status >/dev/null
for name in deadman_dump_url deadman_restore_url deadman_record_url; do
	check "status names the empty $name" 1 "$(grep -c "secrets/$name is empty" "$WORK/out")"
done
printf 'https://alive.invalid/record\n' >"$app/secrets/deadman_record_url"
backup_run veyra-backup status >/dev/null
check "a filled dead-man URL is not listed" no "$(says "secrets/deadman_record_url is empty")"

printf 'https://alive.invalid/dump\n' >"$app/secrets/deadman_dump_url"
: >"$app/calls"
check "a dump that leaves the server" 0 "$(backup_run veyra-backup dump)"
check "pings" yes "$(called "--max-time 10")"
rm "$app/secrets/deadman_dump_url"

rm -f "$app/backups/pre-deploy/"*
check "a safety dump is written to its own folder" 0 "$(backup_run veyra-backup safety_dump sha-0123456789ab)"
check "where it is" 1 "$(count_files "$app/backups/safety" '*-sha-0123456789ab.dump*')"
for day in 1 2 3 4 5 6 7; do touch -d "$day days ago" "$app/backups/safety/newer-$day.dump"; done
backup_run veyra-backup safety_dump sha-0123456789ab >/dev/null
backup_run veyra-backup pre_deploy sha-0123456789ab >/dev/null
check "no number of later dumps removes one" 7 "$(count_files "$app/backups/safety" 'newer-*.dump')"
touch -d '31 days ago' "$app/backups/safety/old.dump"
touch -d '29 days ago' "$app/backups/safety/young.dump"
backup_run veyra-backup dump >/dev/null
check "the daily dump deletes it after 30 days" "no yes" \
	"$([[ -e $app/backups/safety/old.dump ]] && echo yes || echo no) $([[ -e $app/backups/safety/young.dump ]] && echo yes || echo no)"
backup_run veyra-backup status >/dev/null
check "status shows the safety dumps" yes "$(says "young.dump")"
rm -rf "$app/backups/safety"

# Leftovers of a killed run: folders and containers of Veyra's own names, nothing else.
mkdir -p "$app/backups/.restore.old" "$app/backups/.restore-kept"
: >"$app/calls"
cat >"$WORK/sweep-stubs.sh" <<'STUBS'
docker() {
	echo "docker $*" >>"$APP_DIR/calls"
	[[ $1 != ps ]] || printf '%s\n' veyra-restore-rehearsal-11 veyra-restore-migrator-11 veyra-restore-test-22 veyra-restore-test-33 \
		veyra-postgres-1 parking-veyra-restore-rehearsal-1 veyra-restore-rehearsal-x
}
owner_alive() { [[ $1 == 33 ]]; }
STUBS
sweep_run() {
	APP_DIR=$app LOCK_FILE=$app/lock bash -c "$WITH_STUBS" _ \
		"$SERVER_DIR/veyra-backup" "$WORK/sweep-stubs.sh" sweep >"$WORK/out" 2>&1
	echo $?
}
(exec 9>"$app/lock"; flock 9; sweep_run >"$WORK/held")
check "a sweep while a restore or deployment holds the lock does nothing" "0 yes" "$(cat "$WORK/held") $([[ -d $app/backups/.restore.old && ! -s $app/calls ]] && echo yes || echo no)"
check "a sweep passes" 0 "$(sweep_run)"
check "it removes the private copies" no "$([[ -e $app/backups/.restore.old ]] && echo yes || echo no)"
check "and no other folder" yes "$([[ -e $app/backups/.restore-kept ]] && echo yes || echo no)"
check "it removes the stale containers with their volumes" \
	"veyra-restore-rehearsal-11 veyra-restore-migrator-11 veyra-restore-test-22" \
	"$(sed -n 's/^docker rm -fv //p' "$app/calls" | paste -sd' ')"
check "the firewall timer sweeps at boot and every 5 minutes" 1 \
	"$(grep -cx 'ExecStartPost=-/usr/local/sbin/veyra-backup sweep' "$SERVER_DIR/systemd/veyra-egress-firewall.service")"

rm "$app/current" -r
ln -s "$app/backups" "$app/current"
pings() { grep -c 'curl .*--max-time 10' "$app/calls"; }
: >"$app/calls"; : >"$app/stdin"
check "a record push succeeds" 0 "$(backup_run veyra-recovery-record push)"
check "it uploads a new object" yes "$(called "/veyra/recovery/record-")"
check "it pings after the upload" 1 "$(pings)"
check "the ping URL is not in the arguments" no "$(called alive.invalid)"
: >"$app/calls"
check "an unchanged record is not uploaded again" 0 "$(backup_run veyra-recovery-record push)"
check "so nothing is uploaded" no "$(called --upload-file)"
check "and the run still pings" 1 "$(pings)"
: >"$app/calls"
check "a failed upload fails the push" 1 "$(RECORD="E,z,,y" FAIL="upload" backup_run veyra-recovery-record push)"
check "and does not ping" 0 "$(pings)"

mkdir -p "$app/current/sql"
: >"$app/current/sql/restore-checks.sql"; : >"$app/current/sql/recovery-reapply.sql"
: >"$app/calls"
check "a restore test passes" 0 "$(backup_run veyra-backup restore_test)"
check "its container goes with its volume" yes "$(called "docker rm -fv veyra-restore-test-")"
: >"$app/calls"
check "a failed restore test exits 1" 1 "$(FAIL=restore backup_run veyra-backup restore_test)"
check "and removes its container with its volume" yes "$(called "docker rm -fv veyra-restore-test-")"

# --- clean-up of releases and images --------------------------------------------------------------------------------

app=$WORK/cleanup
mkdir -p "$app/releases"
root=$(copy_of veyra-deploy-root "$app")
for n in 1 2 3 4 5 6 7 8 9; do
	mkdir "$app/releases/sha-00000000000$n"
	printf 'API_IMAGE=ghcr.io/annabigihed/veyra-api@sha256:%s\n' "$n" >"$app/releases/sha-00000000000$n/.env"
	touch -d "$((10 - n)) days ago" "$app/releases/sha-00000000000$n"
done
ln -s "$app/releases/sha-000000000001" "$app/current"
ln -s "$app/releases/sha-000000000002" "$app/previous"
cat >"$WORK/cleanup-stubs.sh" <<'STUBS'
docker() {
	case "$*" in
		"image ls"*) printf 'ghcr.io/annabigihed/veyra-api@sha256:%s\n' 1 2 9 ;;
		"image rm"*) echo "$3" >>"$APP_DIR/removed" ;;
	esac
}
STUBS
bash -c 'set -euo pipefail; source "$1"; source "$2"; clean_up' _ "$root" "$WORK/cleanup-stubs.sh" >"$WORK/out" 2>&1
check "clean-up succeeds" 0 $?
check "only the unused image is removed" "ghcr.io/annabigihed/veyra-api@sha256:9" "$(cat "$app/removed")"
check "current, previous and the 5 newest others stay" "1 2 5 6 7 8 9" \
	"$(find "$app/releases" -mindepth 1 -maxdepth 1 -printf '%f\n' | sed 's/sha-00000000000//' | sort | paste -sd' ')"

# --- restore of the database ------------------------------------------------------------------------------------------

app=$WORK/restore
A=sha-aaaaaaaaaaaa
mkdir -p "$app/releases/$A/sql" "$app/backups/pre-deploy"
echo "MIGRATOR_IMAGE=migrator" >"$app/releases/$A/.env"; : >"$app/releases/$A/compose.yaml"; echo 1 >"$app/releases/$A/release-order"
for name in roles grants restore-checks recovery-reapply; do echo "-- $name" >"$app/releases/$A/sql/$name.sql"; done
ln -s "$app/releases/$A" "$app/current"
cat >"$app/backup" <<BACKUP
#!/usr/bin/env bash
echo "backup \$*" >>"$app/calls"
[[ \${FAIL:-} != backup ]] || exit 1
echo "$app/backups/safety/safety-\$(grep -c '^backup' "$app/calls").dump"
BACKUP
cat >"$app/reapply" <<REAPPLY
#!/usr/bin/env bash
if [[ \${BASH_SOURCE[0]} != "\$0" ]]; then source "$SERVER_DIR/veyra-recovery-reapply"; return; fi
echo "reapply \${2:-dry}" >>"$app/calls"
cp "\$1" "$app/applied"
[[ \${FAIL:-} != reapply ]]
REAPPLY
# The export of the live database: what LIVE holds, one line each.
cat >"$app/record" <<RECORD
#!/usr/bin/env bash
echo "record \$1" >>"$app/calls"
[[ \${FAIL:-} != export ]] || exit 1
printf '%b' "\${LIVE:-}" >"\$2"
RECORD
chmod +x "$app/backup" "$app/reapply" "$app/record"
copy_of veyra-deploy-root "$app" >/dev/null
restore=$(copy_of veyra-restore "$app")
sed -i -e "s|^readonly REAPPLY=.*|readonly REAPPLY=$app/reapply|" -e "s|^readonly RECORD=.*|readonly RECORD=$app/record|" "$restore"
sed -i -e "s|^readonly LOCK_FILE=.*|readonly LOCK_FILE=$app/lock|" "$app/veyra-deploy-root"
# Calls on the live server are logged as "compose ...", calls on the throw-away database as "scratch ...". KNOWN and
# DUMPED are the migrations of the release and of the dump.
cat >"$WORK/restore-stubs.sh" <<'STUBS'
require_root() { :; }
egress_firewall_in_place() { :; }
free_disk_kb() { echo "${DISK-9000000}"; }
systemctl() { echo "systemctl $*" >>"$APP_DIR/calls"; [[ ${FAIL:-} != timers || $1 != start ]]; }
failed_checks() { echo "health" >>"$APP_DIR/calls"; [[ ${FAIL:-} != health ]] || { echo "was not healthy"; return 1; }; }
mv() { [[ ${FAIL:-} != mark || $* != *restore-in-progress* ]] || return 1; command mv "$@"; }
# What a database answers. $1 is where the call went, the rest the command.
database() {
	local where=$1 input="" marked="" count
	shift
	# All of the input is read, as psql does: a reader that stops early would break the writer's pipe.
	if [[ $* != *" -c "* && $* != *"-tAc"* ]]; then
		input=$(cat)
		input=${input%%$'\n'*}
	fi
	[[ ! -e $APP_DIR/restore-in-progress ]] || marked="marked"
	echo "$where $* $input $marked" >>"$APP_DIR/calls"
	case "$*" in
		*"FROM pg_database"*) echo 1 ;;
		*__EFMigrationsHistory*)
			count=$(grep -c "^$where .*__EFMigrationsHistory" "$APP_DIR/calls")
			if [[ $where == scratch ]] && ((count == 1)); then printf '%s\n' ${KNOWN-m1 m2}; else
				[[ ${DUMPED-m1} != none ]] || return 1
				printf '%s\n' ${DUMPED-m1}
			fi ;;
		*"pg_restore --list"*) [[ ${FAIL:-} != list ]] ;;
		*"pg_restore -U"*) [[ ${FAIL:-} != "$where-restore" && (${FAIL:-} != restore || $where == scratch) ]] ;;
	esac
}
# Notes a removal of the kept record while the restore is still marked: a kill there would lose the later choices.
rm() {
	if [[ " $* " == *"/restore-record.csv "* && -e $APP_DIR/restore-in-progress ]]; then
		echo "kept-copy removed under the mark" >>"$APP_DIR/calls"
	fi
	command rm "$@"
}
compose() {
	shift
	case "$*" in
		"up -d"*) echo "compose $*" >>"$APP_DIR/calls"; [[ ${FAIL:-} != up ]] ;;
		"config --services") printf 'postgres\nveyra-api\nveyra-jobs\nveyra-web\n' ;;
		"ps -q postgres") echo database ;;
		"exec -T postgres "*) shift 3; database compose "$@" ;;
		*"run --rm"*migrator) echo "compose $*" >>"$APP_DIR/calls"; [[ ${FAIL:-} != migrate ]] ;;
		*) echo "compose $* $([[ ! -e $APP_DIR/restore-in-progress ]] || echo marked)" >>"$APP_DIR/calls" ;;
	esac
}
docker() {
	case "$*" in
		"inspect --format {{.Config.Image}}"*) echo postgres-image ;;
		"exec -i veyra-restore-rehearsal-"*) shift 3; database scratch "$@" ;;
		"exec veyra-restore-rehearsal-"*) : ;;
		*"--network container:"*) echo "scratch migrator" >>"$APP_DIR/calls"; [[ ${FAIL:-} != rehearsal-migrate ]] ;;
		*) echo "docker $*" >>"$APP_DIR/calls" ;;
	esac
}
STUBS
printf 'dump\n' >"$WORK/veyra.dump"
: >"$WORK/empty-record.csv"
restore_run() {
	: >"$app/calls"
	bash -c "$WITH_STUBS" _ "$restore" "$WORK/restore-stubs.sh" \
		restore_main "$@" >"$WORK/out" 2>&1
	echo $?
}
commit() { restore_run "$WORK/veyra.dump" "$WORK/empty-record.csv" --commit "$@"; }
marker=$app/restore-in-progress
waiting=$app/waiting-for-restore
changed_something() { grep -qE '^record|^systemctl|^backup|^reapply|^compose .*(stop|rm |up |DROP|pg_restore -U|run --rm)' "$app/calls" && echo yes || echo no; }
at() {
	local text=$1
	grep -nF -m1 -- "$text" "$app/calls" | cut -d: -f1
}
ordered() {
	local last=0 word position
	for word in "$@"; do
		position=$(grep -nF -- "$word" "$app/calls" | cut -d: -f1 | awk -v last="$last" '$1 > last { print; exit }')
		if [[ -z $position ]]; then
			echo "no: $word"
			return
		fi
		last=$position
	done
	echo yes
}
exists() {
	local path=$1
	[[ -e $path ]] && echo yes || echo no
}
removed_scratch() { grep -q '^docker rm -fv veyra-restore-rehearsal-' "$app/calls" && echo yes || echo no; }

check "a restore without --commit is a dry run" 0 "$(restore_run "$WORK/veyra.dump" "$WORK/empty-record.csv")"
check "it says what it would do" yes "$(says "would")"
check "and changes nothing" no "$(changed_something)"
check "the dry run rehearses in a throw-away database" yes "$(ordered "scratch migrator" "scratch psql" "scratch pg_restore -U" \
	"scratch migrator" "-- grants" "-- restore-checks")"
check "which it removes with its volume" yes "$(removed_scratch)"
check "a wrong option exits 2" 2 "$(restore_run "$WORK/veyra.dump" "$WORK/empty-record.csv" --force)"
check "--without-safety-dump needs --commit" 2 "$(restore_run "$WORK/veyra.dump" "$WORK/empty-record.csv" --without-safety-dump)"
check "a missing dump refuses" 2 "$(restore_run "$WORK/none" "$WORK/empty-record.csv" --commit)"
check "a bad record refuses" 2 "$(restore_run "$WORK/veyra.dump" "$WORK/record.csv" --commit)"
check "before anything changes" no "$(changed_something)"
check "an unreadable dump refuses" 2 "$(FAIL="list" commit)"
check "before anything changes" no "$(changed_something)"
check "too little disk refuses" 2 "$(DISK=1000 commit)"
for case in "DUMPED=m1_m3" "DUMPED=none" "DUMPED=" "FAIL=scratch-restore" "FAIL=rehearsal-migrate"; do
	value=${case#*=}
	check "refused by the rehearsal: $case" 2 "$(declare -x "${case%%=*}=${value//_/ }"; commit)"
	check "with nothing changed on the server: $case" no "$(changed_something)"
	check "and no mark: $case" no "$(exists "$marker")"
	check "and no throw-away database left: $case" yes "$(removed_scratch)"
done
check "a mark that cannot be written stops the run" 1 "$(FAIL="mark" commit)"
check "without a mark" 0 "$(find "$app" -maxdepth 1 -name '*restore-in-progress*' | wc -l | tr -d ' ')"
check "and with the hosts untouched" no "$(changed_something)"

check "a restore with --commit succeeds" 0 "$(commit)"
check "in the order of the runbook" yes "$(ordered "scratch migrator" "systemctl stop" \
	"compose rm --stop --force veyra-api veyra-jobs veyra-web" "record export" "backup safety $A" \
	"DROP DATABASE IF EXISTS veyra WITH (FORCE)" "-- roles" "compose pg_restore -U" "run --rm --no-deps -T migrator" "-- grants" \
	"reapply --commit" "-- restore-checks" "systemctl start" "up -d --no-deps veyra-api" "health")"
marked_at() {
	local text=$1
	grep -F -m1 -- "$text" "$app/calls" | grep ' marked$' >/dev/null && echo yes || echo no
}
check "the restore is marked before the hosts are removed" yes "$(marked_at "$REMOVE_HOSTS")"
check "the mark is gone before the hosts start" no "$(marked_at "up -d")"
check "and after the run" no "$(exists "$marker")"
check "the grants in force are those of this release" $A "$(basename "$(readlink -f "$app/migrated")")"
check "the kept record goes after the mark" 0 "$(grep -c 'kept-copy removed under the mark' "$app/calls")"
check "and leaves no copy of the dump behind" 0 "$(find "$app/backups" -mindepth 1 -name '.restore.*' | wc -l | tr -d ' ')"

# Two failed tries: one safety dump, of the original data, named in the mark and printed every time.
rm -f "$marker"
check "the first try fails" 1 "$(FAIL=restore commit)"
check "it takes a safety dump" 1 "$(grep -c '^backup' "$app/calls")"
check "the mark names it" yes "$(grep -qx "safety=$app/backups/safety/safety-1.dump" "$marker" && echo yes || echo no)"
check "the failure names it" yes "$(says "safety-1.dump")"
check "the mark is readable by root only" 600 "$(stat -c %a "$marker")"
check "the second try fails" 1 "$(FAIL=restore commit)"
check "without another safety dump" 0 "$(grep -c '^backup' "$app/calls")"
check "the mark still names the first" yes "$(grep -qx "safety=$app/backups/safety/safety-1.dump" "$marker" && echo yes || echo no)"
check "and it is printed again" yes "$(says "safety-1.dump")"
check "a refused third try prints it too" yes "$(FAIL="list" commit >/dev/null; says "safety-1.dump")"
rm -f "$marker"

check "a failed safety dump stops the restore" 1 "$(FAIL="backup" commit)"
check "before the database is dropped" no "$(grep -q 'DROP DATABASE IF' "$app/calls" && echo yes || echo no)"
check "and names the way around it" yes "$(says "--without-safety-dump")"
check "with --without-safety-dump it goes on" 0 "$(FAIL="backup" commit --without-safety-dump)"
check "no safety dump is tried" 0 "$(grep -c '^backup' "$app/calls")"
check "it says what is lost" yes "$(says "lost")"
rm -f "$marker"

for failure in export backup restore migrate reapply; do
	check "a failed $failure exits 1" 1 "$(FAIL=$failure commit)"
	check "after a failed $failure the hosts are removed" yes "$(tail -n 1 "$app/calls" | grep ' rm --stop --force veyra-api' >/dev/null && echo yes || echo no)"
	check "and the timers stay stopped" no "$(grep -q 'systemctl start' "$app/calls" && echo yes || echo no)"
	check "and it says so" yes "$(says "hosts and the timers are stopped")"
	check "after a failed $failure the restore stays marked" yes "$(exists "$marker")"
	rm -f "$marker"
done
check "timers that do not start again fail the run" 1 "$(FAIL="timers" commit)"
check "and it names them" yes "$(says "systemctl start veyra-recovery-record.timer")"

# The record of the live database is exported once the hosts are gone, and both records apply.
id=00000000-0000-4000-8000-00000000000
printf 'W,%s1,0,2027-01-01T10:00:00Z\nE,%s2,,2027-01-01T10:00:00Z\n' "$id" "$id" >"$WORK/given.csv"
export LIVE="W,${id}1,0,2027-01-01T10:00:00.500000Z\nE,${id}3,,2027-01-02T10:00:00Z\nW,${id}4,1,2027-01-02T10:00:00Z\n"
merged="E,${id}2,,2027-01-01T10:00:00Z E,${id}3,,2027-01-02T10:00:00Z W,${id}1,0,2027-01-01T10:00:00.500000Z W,${id}4,1,2027-01-02T10:00:00Z"
check "a restore with choices made after the record was exported" 0 "$(restore_run "$WORK/veyra.dump" "$WORK/given.csv" --commit)"
check "applies both, the later time winning and every erasure staying" "$merged" "$(paste -sd' ' "$app/applied")"
check "exports after the hosts are removed and before the drop" yes "$(ordered "$REMOVE_HOSTS" "record export" "DROP DATABASE IF")"
check "and keeps no record behind" no "$(exists "$app/restore-record.csv")"
check "a try that fails after the drop" 1 "$(FAIL=restore restore_run "$WORK/veyra.dump" "$WORK/given.csv" --commit)"
check "keeps the merged record beside the mark, for root only" 600 "$(stat -c %a "$app/restore-record.csv")"
unset LIVE
check "the retry" 0 "$(restore_run "$WORK/veyra.dump" "$WORK/given.csv" --commit)"
check "does not export the half-restored database" 0 "$(grep -c '^record' "$app/calls")"
check "and applies the merged record of the first try" "$merged" "$(paste -sd' ' "$app/applied")"
check "which goes with the mark" "no no" "$(exists "$app/restore-record.csv") $(exists "$marker")"
check "without the live record nothing is dropped" 1 "$(FAIL="export" commit)"
check "so the database stays" no "$(grep -q 'DROP DATABASE IF' "$app/calls" && echo yes || echo no)"
check "unless the safety dump is given up" 0 "$(FAIL="export" commit --without-safety-dump)"
check "and what can be lost is said" yes "$(says "can come back")"
rm -f "$marker" "$app/restore-record.csv"

# Data right, hosts not healthy: nothing stays blocked, and a second run needs its own word.
unhealthy=$app/restored-unhealthy
echo waiting >"$waiting"
check "a restore whose hosts do not pass exits 1" 1 "$(FAIL="health" commit)"
check "the marks are gone" "no no" "$(exists "$marker") $(exists "$waiting")"
check "the timers run" yes "$(grep -q '^systemctl start' "$app/calls" && echo yes || echo no)"
check "the hosts are left for a correction" 1 "$(grep -c -- "$REMOVE_HOSTS" "$app/calls")"
check "it says not to run it again" yes "$(says "Do NOT run this command again")"
check "but to deploy a correction" yes "$(says "deploy a correction")"
check "and names the safety dump" yes "$(says "backups/safety/safety-1.dump")"
check "a second --commit is refused" 2 "$(commit)"
check "with the reason" yes "$(says "--again")"
check "and changes nothing" no "$(changed_something)"
check "--again needs --commit" 2 "$(restore_run "$WORK/veyra.dump" "$WORK/empty-record.csv" --again)"
check "with --again it runs" 0 "$(commit --again)"
check "and then needs it no more" no "$(exists "$unhealthy")"

check "hosts that do not start" 1 "$(FAIL="up" commit --again)"
check "are reported with the way to start them" yes "$(says "veyra-deploy-root start")"
check "and nothing stays blocked" "no yes" "$(exists "$marker") $(exists "$unhealthy")"
rm "$unhealthy"

# A rollback before the restore can leave a newer release as `previous`; it has no migration in the restored schema.
for release in sha-bbbbbbbbbbbb:2 sha-000000000000:0; do
	mkdir -p "$app/releases/${release%:*}"; echo "${release#*:}" >"$app/releases/${release%:*}/release-order"
done
ln -sfn "$app/releases/sha-000000000000" "$app/previous"
check "a restore with an older previous release" 0 "$(commit)"
check "keeps it" yes "$([[ -L $app/previous ]] && echo yes || echo no)"
ln -sfn "$app/releases/sha-bbbbbbbbbbbb" "$app/previous"
check "a restore with a newer previous release" 0 "$(commit)"
check "removes it, so that no rollback starts it" no "$([[ -L $app/previous ]] && echo yes || echo no)"

# The sweep of the timer can hold the lock for a moment.
rm -f "$app/held"
(exec 9>"$app/lock"; flock 9; : >"$app/held"; sleep 2) &
while [[ ! -e $app/held ]]; do sleep 0.1; done
check "a restore waits for it" 0 "$(commit)"
wait

# What a killed run left is swept at the start, under the lock.
mkdir -p "$app/backups/.restore.killed"
check "a run after a killed one" 0 "$(commit)"
check "removes its private copies" no "$(exists "$app/backups/.restore.killed")"

# A dead terminal must not stop the clean-up.
closed_run() {
	: >"$app/calls"
	FAIL=restore bash -c "$WITH_STUBS" _ "$restore" \
		"$WORK/restore-stubs.sh" restore_main "$WORK/veyra.dump" "$WORK/empty-record.csv" --commit >/dev/null 2>&-
	echo $?
}
check "with a closed output a failed restore still ends" 1 "$(closed_run)"
check "with the hosts removed" 2 "$(grep -c -- "$REMOVE_HOSTS" "$app/calls")"
check "and no private copy left" 0 "$(find "$app/backups" -maxdepth 1 -name '.restore.*' | wc -l | tr -d ' ')"
: >"$app/calls"
FAIL=restore bash -c "$WITH_STUBS" _ "$restore" \
	"$WORK/restore-stubs.sh" restore_main "$WORK/veyra.dump" "$WORK/empty-record.csv" --commit 2>&1 | head -c 1 >/dev/null
sleep 2
check "with a broken pipe the hosts are still removed" 2 "$(grep -c -- "$REMOVE_HOSTS" "$app/calls")"
check "and no private copy is left either" 0 "$(find "$app/backups" -maxdepth 1 -name '.restore.*' | wc -l | tr -d ' ')"
rm -f "$marker" "$app/restore-record.csv"

# The health checks of a restore look at the containers on this server, never at the public names.
cat >"$WORK/probe-stubs.sh" <<'STUBS'
docker() { echo 172.30.0.7; }
curl() { echo "curl $*"; }
STUBS
bash -c 'set -euo pipefail; source "$1"; source "$2"; probe_ready container https://api.veyra.pivotsoftwares.com/health/ready' _ \
	"$restore" "$WORK/probe-stubs.sh" >"$WORK/out" 2>&1
check "the restore probes the container itself" yes "$(says "172.30.0.7:8080/health/ready")"
check "over plain HTTP, the only protocol of its port" no "$(says "https:")"
check "and not the public name" no "$(says "pivotsoftwares.com")"

# --- unfinished restore ---------------------------------------------------------------------------------------------

app=$WORK/unfinished
mkdir -p "$app/releases/$A" "$app/releases/$B" "$app/secrets/backup" "$app/backups/state" "$app/current-target"
ln -s "$app/releases/$A" "$app/current"
ln -s "$app/releases/$B" "$app/previous"
printf '#!/usr/bin/env bash\necho "public-ready: stub"\n' >"$app/backup"
chmod +x "$app/backup"
root=$(copy_of veyra-deploy-root "$app")
echo 2027-01-01T00:00:00Z >"$app/restore-in-progress"
check "a deployment is refused while a restore is unfinished" 2 "$(run deploy $B)"
check "with the reason" yes "$(says "veyra-restore")"
check "so is a drill" 2 "$(run deploy $B drill)"
check "and a rollback" 2 "$(run rollback)"
check "nothing was started" no "$([[ -e $app/calls ]] && grep -q ' up ' "$app/calls" && echo yes || echo no)"
check "status still answers" 0 "$(run status)"
check "and names the unfinished restore" yes "$(says "UNFINISHED")"

: >"$app/calls"
check "the dump refuses while a restore is unfinished" 1 "$(backup_run veyra-backup dump)"
check "so does the record push" 1 "$(backup_run veyra-recovery-record push)"
check "nothing is read or uploaded" no "$([[ -s $app/calls ]] && echo yes || echo no)"
now=$(date +%s)
for name in age_recipient s3_url s3_region s3_access_key_id s3_secret_access_key; do
	printf 'x\n' >"$app/secrets/backup/$name"
done
for name in dump_uploaded_at record_uploaded_at drill_passed_at; do echo "$now" >"$app/backups/state/$name"; done
backup_run veyra-backup status >/dev/null
check "the server is not public-ready" yes "$(says "public-ready: no")"
check "because of the restore" yes "$(says "a restore is unfinished")"

provision=$(copy_of provision.sh "$app")
: >"$app/calls"
check "public-ready exits 5 meanwhile" 5 "$(backup_run veyra-backup public_ready)"
rm "$app/restore-in-progress"
check "public-ready exits 0 when everything is recent" 0 "$(backup_run veyra-backup public_ready)"
echo 2027-01-01T00:00:00Z >"$app/waiting-for-restore"
: >"$app/calls"
check "the dump refuses while a restore is awaited" 1 "$(backup_run veyra-backup dump)"
check "so does the record push" 1 "$(backup_run veyra-recovery-record push)"
check "nothing is read or uploaded" no "$([[ -s $app/calls ]] && echo yes || echo no)"
check "public-ready exits 5" 5 "$(backup_run veyra-backup public_ready)"
check "a rollback is refused" 2 "$(run rollback)"
check "so is a drill" 2 "$(run deploy $B drill)"
: >"$app/calls"; rm -f "$app/backup-calls"
check "a deployment on a waiting server ends with exit 4" 4 "$(run deploy $B)"
check "it says why" yes "$(says "waiting for a restore")"
check "it starts PostgreSQL only" 0 "$(grep ' up ' "$app/calls" | grep -vc 'up -d --wait postgres')"
check "it migrates" yes "$(grep -q 'run --rm migrator' "$app/calls" && echo yes || echo no)"
check "it sets current" $B "$(basename "$(readlink -f "$app/current")")"
check "installing the same release again is allowed" 4 "$(run deploy $B)"
: >"$app/calls"
check "a key rotation does not start the API" 0 \
	"$(bash -c 'set -euo pipefail; source "$1"; docker() { echo "docker $*" >>"$APP_DIR/calls"; }; recreate_api' _ "$provision" >"$WORK/out" 2>&1; echo $?)"
check "no container is touched" no "$([[ -s $app/calls ]] && echo yes || echo no)"
rm "$app/waiting-for-restore"
check "after the restore, the job's deployment of the installed release passes" 0 "$(run deploy $B)"
check "and only once" 2 "$(run deploy $B)"

# --- provisioning -------------------------------------------------------------------------------------------------------

app=$WORK/provision
mkdir -p "$app/secrets/postgres" "$app/secrets/app" "$app/secrets/backup"
provision=$(copy_of provision.sh "$app")
# chown needs root; the modes and contents are what is checked.
cat >"$WORK/provision-stubs.sh" <<'STUBS'
chown() { :; }
STUBS
provision_run() {
	bash -c "$WITH_STUBS" _ "$provision" "$WORK/provision-stubs.sh" "$@" >"$WORK/out" 2>&1
	echo $?
}
check "secrets are created" 0 "$(provision_run create_secrets)"
check "a password is 64 hexadecimal digits" 64 "$(wc -c <"$app/secrets/postgres/veyra_api_password" | tr -d ' ')"
check "secrets are mode 400" 400 "$(stat -c %a "$app/secrets/app/proxy_key")"
check "the connection goes to the database alias" yes "$(grep -q '^Host=veyra-db;' "$app/secrets/app/api_connection" && echo yes || echo no)"
before=$(cat "$app/secrets/postgres/veyra_api_password" "$app/secrets/app/token_signing_key_current.pem" | sha256sum)
check "a second run succeeds" 0 "$(provision_run create_secrets)"
check "and replaces nothing" "$before" "$(cat "$app/secrets/postgres/veyra_api_password" "$app/secrets/app/token_signing_key_current.pem" | sha256sum)"
chmod 600 "$app/secrets/app/proxy_key"
: >"$app/secrets/app/proxy_key"
check "an empty generated secret stops the script" 1 "$(provision_run create_secrets)"
check "and stays empty" 0 "$(wc -c <"$app/secrets/app/proxy_key" | tr -d ' ')"
check "a wrong command line exits 2" 2 "$(provision_run main --bogus)"
check "--for-restore marks a new server as waiting" 0 "$(provision_run mark_waiting_for_restore)"
check "the mark exists, for root only" 600 "$(stat -c %a "$app/waiting-for-restore")"
rm "$app/waiting-for-restore"
ln -s "$app/secrets" "$app/current"
check "a server with a release is not marked" 1 "$(provision_run mark_waiting_for_restore)"
rm "$app/current"
for name in deadman_dump_url deadman_restore_url deadman_record_url; do
	check "$name is created empty" 0 "$(wc -c <"$app/secrets/$name" | tr -d ' ')"
done

# The shared Caddyfile, with a stand-in for the proxy container. FAIL names the Caddy command that rejects.
mkdir -p "$WORK/proxy"
: >"$WORK/veyra.Caddyfile"
sed -i -e "s|^readonly PROXY_CADDYFILE=.*|readonly PROXY_CADDYFILE=$WORK/proxy/Caddyfile|" "$provision"
cat >"$WORK/caddy-stubs.sh" <<'STUBS'
caddyfile_with_block() { echo "new block"; }
docker() {
	case "$*" in
		*"caddy validate"*) [[ ${FAIL:-} != validate ]] ;;
		*"caddy reload"*) [[ ${FAIL:-} != reload ]] ;;
	esac
}
STUBS
caddy_run() {
	echo "old content" >"$WORK/proxy/Caddyfile"
	rm -f "$WORK/proxy/"*.bak
	bash -c "$WITH_STUBS" _ "$provision" "$WORK/caddy-stubs.sh" install_caddy_sites \
		>"$WORK/out" 2>&1
	echo $?
}
check "a rejected block fails" 1 "$(FAIL="validate" caddy_run)"
check "and leaves the shared Caddyfile" "old content" "$(cat "$WORK/proxy/Caddyfile")"
check "a failed reload fails" 1 "$(FAIL="reload" caddy_run)"
check "and restores the previous Caddyfile" "old content" "$(cat "$WORK/proxy/Caddyfile")"
check "an accepted block is written" 0 "$(caddy_run)"
check "with the new content" "new block" "$(cat "$WORK/proxy/Caddyfile")"

echo
if ((failures > 0)); then
	echo "$failures test(s) failed"
	exit 1
fi
echo "All tests passed"
