#!/usr/bin/env bash
# Prepares the shared server for Veyra (ADR-0019). The owner runs it once, and again after a change to this folder, from
# a copy of deploy/ on the server:
#
#   sudo bash deploy/server/provision.sh --deploy-key veyra-deploy.pub
#   sudo bash deploy/server/provision.sh --deploy-key veyra-deploy.pub --for-restore
#   sudo bash deploy/server/provision.sh --rotate-signing-key
#
# It only adds; it never reinstalls, resets the host firewall, changes sshd or touches another application. Its own
# firewall rules match only its own bridge `veyra-egress`:
#   1. checks the server: Docker, Python 3, flock, age, curl, the shared `caddy` container, its Caddyfile and the `web`
#      network;
#   2. creates the `veyra-deploy` account (not in the docker group) with the deploy key restricted to veyra-deploy, and
#      reports whether sshd's AllowUsers or AllowGroups admit it;
#   3. installs the veyra-* programs, the Compose checker and the single sudoers line;
#   4. creates /opt/apps/veyra and the secret files. Database passwords, connection strings, the proxy key and the token
#      signing key are made here and never leave the server. The Google values and the backup settings are created empty
#      for the owner to fill, as are the optional dead-man URLs. An existing file is never replaced, and an existing empty generated secret stops the
#      script, because it was lost or damaged. The registry read token is typed at a prompt;
#   5. writes the Veyra block into the shared Caddyfile between its marker lines, with the proxy key and the pages of
#      deploy/site, validates it, reloads Caddy and restores the previous file when Caddy rejects it;
#   6. installs and starts the dump, recovery-record and restore-test timers;
#   7. installs, applies and checks the egress firewall, and creates the network veyra-egress on the bridge
#      veyra-egress, without IPv6.
# --for-restore is for a new server that gets a restored database: it writes waiting-for-restore, so that a deployment
# starts no host and no copy of the empty database is stored until veyra-restore has succeeded.
# --rotate-signing-key does only one thing: the current token signing key becomes the previous one (still accepted), a
# new current key is made and the API container of the current release is recreated. The previous key of before is
# dropped, so rotate again only after the access tokens of the last rotation have expired.
# Exit codes: 0 when everything is in place, 1 on a failure, 2 on a wrong command line. Safe to run again.
set -euo pipefail
# A failure inside $(...) ends it. Errexit is still off in a condition, so a failure that matters is handled by hand.
shopt -s inherit_errexit

readonly APP_DIR=/opt/apps/veyra
readonly SECRETS_DIR=$APP_DIR/secrets
readonly DEPLOY_USER=veyra-deploy
readonly PROXY_CONTAINER=caddy
readonly PROXY_CADDYFILE=/opt/apps/proxy/Caddyfile
readonly PROXY_CONFIG_IN_CONTAINER=/etc/caddy/Caddyfile
readonly BEGIN_MARKER="# BEGIN Veyra (ADR-0019)"
readonly END_MARKER="# END Veyra (ADR-0019)"
readonly SUDOERS_FILE=/etc/sudoers.d/veyra
readonly POSTGRES_UID=999
readonly DOTNET_APP_UID=1654
readonly EGRESS_NETWORK=veyra-egress
readonly EGRESS_BRIDGE=veyra-egress
readonly EGRESS_FIREWALL=/usr/local/sbin/veyra-egress-firewall
SCRIPT_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)
readonly SCRIPT_DIR
readonly DEPLOY_DIR=$SCRIPT_DIR/..

# The Caddyfile candidate holds the proxy key, so every way out of the script removes it.
caddy_candidate=""
trap 'rm -f -- "$caddy_candidate"' EXIT

step() { printf '\n== %s\n' "$*"; }
fail() { echo "provision: $*" >&2; exit 1; }

usage() {
	echo "usage: sudo bash provision.sh --deploy-key <public key file> [--for-restore] | --rotate-signing-key" >&2
	exit 2
}

check_server() {
	step "Server checks"
	[[ $EUID -eq 0 ]] || fail "run with sudo"
	local program
	for program in docker python3 flock age curl openssl; do
		command -v "$program" >/dev/null || fail "$program is not installed"
	done
	docker inspect "$PROXY_CONTAINER" >/dev/null 2>&1 || fail "the shared proxy container '$PROXY_CONTAINER' is not running"
	[[ -f $PROXY_CADDYFILE ]] || fail "the shared Caddyfile is not at $PROXY_CADDYFILE"
	docker network inspect web >/dev/null 2>&1 || fail "the shared Docker network 'web' does not exist"
	echo "The programs, the shared Caddy and the web network are there"
}

create_deploy_account() {
	local key_file=$1
	step "Account $DEPLOY_USER"
	[[ -s $key_file ]] || fail "the public key file $key_file is empty or missing"
	local key
	key=$(head -n 1 "$key_file")
	[[ $key =~ ^(ssh-ed25519|ecdsa-sha2-nistp256|ssh-rsa)\ [A-Za-z0-9+/=]+(\ .*)?$ ]] || fail "$key_file is not an SSH public key"
	id "$DEPLOY_USER" >/dev/null 2>&1 || useradd --create-home --shell /bin/bash "$DEPLOY_USER"
	passwd -l "$DEPLOY_USER" >/dev/null
	local ssh_dir
	ssh_dir=$(getent passwd "$DEPLOY_USER" | cut -d: -f6)/.ssh
	install -d -m 700 -o "$DEPLOY_USER" -g "$DEPLOY_USER" "$ssh_dir"
	printf 'restrict,command="/usr/local/bin/veyra-deploy" %s\n' "$key" >"$ssh_dir/authorized_keys"
	chown "$DEPLOY_USER:$DEPLOY_USER" "$ssh_dir/authorized_keys"
	chmod 600 "$ssh_dir/authorized_keys"
	if [[ " $(id -nG "$DEPLOY_USER") " == *" docker "* ]]; then
		fail "$DEPLOY_USER is in the docker group; remove it (it must reach Docker only through veyra-deploy-root)"
	fi
	local allowed
	allowed=$(sshd -T -C "user=$DEPLOY_USER,host=localhost,addr=127.0.0.1" 2>/dev/null | grep -Ei '^(allowusers|allowgroups) ' || true)
	if [[ -n $allowed ]]; then
		echo "sshd limits sign-in ($allowed); make sure it admits $DEPLOY_USER (this script does not change sshd)"
	else
		echo "sshd has no AllowUsers or AllowGroups; $DEPLOY_USER can sign in with its key"
	fi
}

install_programs() {
	step "Programs and sudoers"
	install -m 755 -o root -g root "$SCRIPT_DIR/veyra-deploy" /usr/local/bin/veyra-deploy
	local program
	for program in veyra-deploy-root veyra-backup veyra-recovery-record veyra-recovery-reapply veyra-restore \
		veyra-egress-firewall; do
		install -m 700 -o root -g root "$SCRIPT_DIR/$program" "/usr/local/sbin/$program"
	done
	install -m 600 -o root -g root "$SCRIPT_DIR/veyra-scratch" /usr/local/sbin/veyra-scratch
	install -m 644 -o root -g root "$SCRIPT_DIR/veyra_compose_check.py" /usr/local/sbin/veyra_compose_check.py
	local candidate
	candidate=$(mktemp)
	printf '%s ALL=(root) NOPASSWD: /usr/local/sbin/veyra-deploy-root\n' "$DEPLOY_USER" >"$candidate"
	visudo -cf "$candidate" >/dev/null || { rm -f "$candidate"; fail "visudo rejected the sudoers line"; }
	install -m 440 -o root -g root "$candidate" "$SUDOERS_FILE"
	rm -f "$candidate"
	echo "Installed the veyra programs and $SUDOERS_FILE"
}

write_secret() {
	local path=$1 owner=$2 value=$3 temp
	umask 077
	# The new content is made complete beside the target, with its owner and mode 0400, and moved over it in one step, so
	# a reader never meets a missing or half-written secret.
	temp=$(mktemp "$path.XXXXXX") || fail "could not create a file beside $path"
	if ! { printf '%s' "$value" >"$temp" && chown "$owner:$owner" "$temp" && chmod 400 "$temp" && mv -f -- "$temp" "$path"; }; then
		rm -f -- "$temp"
		fail "could not write $path"
	fi
}

# Creates a generated secret when its file is missing. A file that exists but is empty is never replaced: the secret was
# lost or damaged, and a new value would silently sign everyone out or break the database.
# Usage: create_secret_once <path> <owner> <generator command and arguments>
create_secret_once() {
	local path=$1 owner=$2 value
	shift 2
	if [[ -e $path ]]; then
		[[ -s $path ]] || fail "$path exists but is empty; restore it (this script never replaces it)"
		return 0
	fi
	value=$("$@") || fail "could not generate $path"
	[[ -n $value ]] || fail "generating $path gave nothing"
	write_secret "$path" "$owner" "$value"
	echo "Generated ${path##*/}"
}

# Creates an empty file for a value that only the owner has; a rerun keeps what was written into it.
create_owner_file() {
	local path=$1 owner=$2
	if [[ ! -e $path ]]; then
		write_secret "$path" "$owner" ""
		echo "Created the empty ${path##*/}; write the value into it (docs/how-to/deploy-and-recover.md)"
	fi
}

new_password() { openssl rand -hex 32; }

# A P-256 private key in PEM, the key type of the access tokens.
new_signing_key() { openssl genpkey -algorithm EC -pkeyopt ec_paramgen_curve:P-256; }

# Writes secrets/app/<file>: the connection string of one role, with its pool size. It is derived from the password file,
# so it is written again only when that changed.
write_connection() {
	local file=$1 role=$2 password_file=$3 pool=$4 password value
	password=$(cat "$SECRETS_DIR/postgres/$password_file")
	value="Host=veyra-db;Port=5432;Database=veyra;Username=$role;Password=$password;Maximum Pool Size=$pool"
	if [[ -e $SECRETS_DIR/app/$file && $(cat "$SECRETS_DIR/app/$file") == "$value" ]]; then
		return 0
	fi
	write_secret "$SECRETS_DIR/app/$file" "$DOTNET_APP_UID" "$value"
}

create_secrets() {
	local app=$SECRETS_DIR/app name
	for name in postgres_password veyra_owner_password veyra_api_password veyra_jobs_password; do
		create_secret_once "$SECRETS_DIR/postgres/$name" "$POSTGRES_UID" new_password
	done
	write_connection migrator_connection veyra_owner veyra_owner_password 2
	write_connection api_connection veyra_api veyra_api_password 15
	write_connection jobs_connection veyra_jobs veyra_jobs_password 5
	create_secret_once "$app/proxy_key" "$DOTNET_APP_UID" new_password
	create_secret_once "$app/token_signing_key_current.pem" "$DOTNET_APP_UID" new_signing_key
	# Empty until the first rotation.
	create_owner_file "$app/token_signing_key_previous.pem" "$DOTNET_APP_UID"
	for name in google_client_id google_web_client_id google_web_client_secret google_staff_subject; do
		create_owner_file "$app/$name" "$DOTNET_APP_UID"
	done
	for name in age_recipient s3_url s3_region s3_access_key_id s3_secret_access_key; do
		create_owner_file "$SECRETS_DIR/backup/$name" root
	done
	# Optional: an https address that expects a call, so that a job that stops running is noticed (veyra-backup status).
	for name in deadman_dump_url deadman_restore_url deadman_record_url; do
		create_owner_file "$SECRETS_DIR/$name" root
	done
}

create_folders_and_secrets() {
	step "Folders and secrets"
	install -d -m 711 -o root -g root "$APP_DIR"
	install -d -m 700 -o root -g root "$APP_DIR/releases" "$APP_DIR/backups" "$APP_DIR/backups/pre-deploy" "$APP_DIR/backups/safety" \
		"$APP_DIR/backups/state" "$APP_DIR/.docker" "$SECRETS_DIR" "$SECRETS_DIR/postgres" "$SECRETS_DIR/app" \
		"$SECRETS_DIR/backup"
	create_secrets
	if [[ ! -s $SECRETS_DIR/ghcr_token ]]; then
		local token
		read -r -s -p "GitHub token with read:packages only (input hidden): " token
		echo
		[[ -n $token ]] || fail "no token given"
		write_secret "$SECRETS_DIR/ghcr_token" root "$token"
		echo "Stored the registry read token"
	fi
	echo "Secrets are in $SECRETS_DIR"
}

current_release_dir() {
	local link=$APP_DIR/current
	if [[ -L $link ]]; then
		readlink -f "$link"
	fi
}

recreate_api() {
	local release_dir
	release_dir=$(current_release_dir)
	if [[ -z $release_dir ]]; then
		echo "No release is deployed yet; the first deployment reads the new keys."
		return 0
	fi
	if [[ -e $APP_DIR/restore-in-progress || -e $APP_DIR/waiting-for-restore ]]; then
		echo "A restore is unfinished or awaited, so the API is not started; finishing veyra-restore starts it with the new keys."
		return 0
	fi
	docker compose -p veyra --project-directory "$release_dir" -f "$release_dir/compose.yaml" \
		--env-file "$release_dir/.env" up -d --force-recreate --no-deps veyra-api ||
		fail "the API container could not be recreated; the keys are rotated, so restart the API"
}

# Marks a new server as waiting for a restored database; a server that already serves a release is never marked.
mark_waiting_for_restore() {
	local marker=$APP_DIR/waiting-for-restore
	[[ ! -e $marker ]] || return 0
	[[ ! -L $APP_DIR/current ]] || fail "a release is deployed here; --for-restore is for a new server"
	(umask 077 && date -u +%Y-%m-%dT%H:%M:%SZ >"$marker") || fail "could not write $marker"
	echo "This server now waits for a restore: deployments start no host until veyra-restore succeeds."
}

rotate_signing_key() {
	step "Rotate the token signing key"
	[[ $EUID -eq 0 ]] || fail "run with sudo"
	local app=$SECRETS_DIR/app new_key old_key
	[[ -s $app/token_signing_key_current.pem ]] || fail "there is no current signing key to rotate; run the full provisioning first"
	# The new key exists before anything is replaced, so a failure leaves both files as they were.
	new_key=$(new_signing_key) || fail "openssl could not make a key"
	[[ -n $new_key ]] || fail "openssl made no key"
	old_key=$(cat "$app/token_signing_key_current.pem") || fail "could not read the current key"
	write_secret "$app/token_signing_key_previous.pem" "$DOTNET_APP_UID" "$old_key"
	write_secret "$app/token_signing_key_current.pem" "$DOTNET_APP_UID" "$new_key"
	echo "Rotated: the old current key is now the previous one, and a new current key is in place."
	recreate_api
}

# Prints the Caddyfile with the Veyra block replaced, or appended when the markers are absent. The proxy key reaches the
# script through the environment, so that no process listing shows it.
caddyfile_with_block() {
	local current=$1
	local key
	key=$(cat "$SECRETS_DIR/app/proxy_key") || return 1
	VEYRA_PROXY_KEY=$key python3 "$SCRIPT_DIR/veyra_caddy_block.py" \
		"$BEGIN_MARKER" "$END_MARKER" <"$current"
}

# Has the shared Caddy check the candidate before the live file is touched; the copy in the container is removed again.
validate_candidate() {
	local candidate=$1 in_container=/tmp/veyra-candidate.Caddyfile status=0
	docker cp "$candidate" "$PROXY_CONTAINER:$in_container" || fail "could not copy the candidate into $PROXY_CONTAINER"
	docker exec "$PROXY_CONTAINER" caddy validate --config "$in_container" --adapter caddyfile || status=$?
	docker exec "$PROXY_CONTAINER" rm -f "$in_container" || true
	((status == 0)) || fail "Caddy rejected the Veyra block; the shared Caddyfile is untouched"
}

reload_proxy() {
	docker exec "$PROXY_CONTAINER" caddy reload --config "$PROXY_CONFIG_IN_CONTAINER" --adapter caddyfile
}

install_caddy_sites() {
	step "Caddy sites"
	local backup candidate
	[[ -f $DEPLOY_DIR/veyra.Caddyfile ]] || fail "veyra.Caddyfile is missing next to this folder (copy the whole deploy/ folder)"
	candidate=$(mktemp)
	caddy_candidate=$candidate
	caddyfile_with_block "$PROXY_CADDYFILE" >"$candidate" || fail "could not build the Caddyfile"
	if cmp -s "$candidate" "$PROXY_CADDYFILE"; then
		rm -f "$candidate"
		echo "The shared Caddyfile already has the current block"
		return
	fi
	validate_candidate "$candidate"
	# The backup may hold proxy keys; the live file belongs to the proxy and keeps its mode.
	backup="$PROXY_CADDYFILE.veyra-$(date +%Y%m%d%H%M%S).bak"
	(umask 077 && cp "$PROXY_CADDYFILE" "$backup")
	# Written in place: the proxy bind-mounts the single file, and a new inode would stay invisible to it.
	cat "$candidate" >"$PROXY_CADDYFILE"
	rm -f "$candidate"
	if ! reload_proxy; then
		cat "$backup" >"$PROXY_CADDYFILE"
		reload_proxy || true
		fail "Caddy did not reload; the Caddyfile is restored from $backup"
	fi
	echo "Block written and Caddy reloaded; the previous Caddyfile is $backup"
}

# Creates the worker's outbound network on the bridge the egress firewall filters, or checks the one that exists. A
# network with other settings is never changed here: containers may be attached to it.
ensure_egress_network() {
	local expected="$EGRESS_BRIDGE false false bridge" actual
	if actual=$(docker network inspect -f '{{index .Options "com.docker.network.bridge.name"}} {{.EnableIPv6}} {{.Internal}} {{.Driver}}' "$EGRESS_NETWORK" 2>/dev/null); then
		[[ $actual == "$expected" ]] ||
			fail "the network $EGRESS_NETWORK exists with other settings ($actual, expected $expected); remove it once no container uses it and run this script again"
		echo "The network $EGRESS_NETWORK is on the bridge $EGRESS_BRIDGE, without IPv6"
		return 0
	fi
	docker network create --driver bridge --ipv6=false --opt "com.docker.network.bridge.name=$EGRESS_BRIDGE" \
		--label com.pivotsoftwares.veyra.purpose=egress "$EGRESS_NETWORK" >/dev/null || fail "could not create the network $EGRESS_NETWORK"
	echo "Created the network $EGRESS_NETWORK on the bridge $EGRESS_BRIDGE, without IPv6"
}

# The rules go in before the network exists, so the bridge is filtered from its first moment.
install_egress_firewall() {
	step "Egress firewall"
	systemctl enable veyra-egress-firewall.service veyra-egress-firewall.timer >/dev/null
	systemctl start veyra-egress-firewall.service ||
		fail "the egress firewall could not be applied; see journalctl -u veyra-egress-firewall.service"
	systemctl start veyra-egress-firewall.timer
	ensure_egress_network
	"$EGRESS_FIREWALL" check || fail "the egress firewall is not in place after it was applied"
}

install_timers() {
	step "Timers and units"
	local unit
	for unit in "$SCRIPT_DIR"/systemd/*.service "$SCRIPT_DIR"/systemd/*.timer; do
		install -m 644 -o root -g root "$unit" "/etc/systemd/system/$(basename "$unit")"
	done
	systemctl daemon-reload
	systemctl enable --now veyra-dump.timer veyra-recovery-record.timer veyra-restore-test.timer >/dev/null
	systemctl list-timers 'veyra-*' --no-pager
}

main() {
	local key_file="" rotate=false for_restore=false
	while (($#)); do
		case "$1" in
			--deploy-key) key_file=${2:-}; shift 2 || usage ;;
			--rotate-signing-key) rotate=true; shift ;;
			--for-restore) for_restore=true; shift ;;
			*) usage ;;
		esac
	done
	if [[ $rotate == true ]]; then
		[[ -z $key_file && $for_restore == false ]] || usage
		rotate_signing_key
		return
	fi
	[[ -n $key_file ]] || usage
	check_server
	create_deploy_account "$key_file"
	install_programs
	create_folders_and_secrets
	# Before the timers, so that they never copy the empty database of a server that waits.
	if $for_restore; then mark_waiting_for_restore; fi
	install_caddy_sites
	install_timers
	install_egress_firewall
	step "Done"
	echo "Next: fill the empty files, then run the Back end workflow from main (docs/how-to/deploy-and-recover.md)"
}

if [[ ${BASH_SOURCE[0]} == "$0" ]]; then
	main "$@"
fi
