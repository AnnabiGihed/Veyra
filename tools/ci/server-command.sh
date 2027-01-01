#!/usr/bin/env bash
# Sends one command to the server's forced command over SSH (ADR-0019) and ends with its exit code.
#
# Usage: server-command.sh deploy sha-<12 hex> [drill] | status | public-ready
#   needs DEPLOY_HOST, DEPLOY_KNOWN_HOSTS and DEPLOY_SSH_KEY (environment `production`)
# The exit code is the server's (0 done, 1 failed, 2 refused, 3 rolled back, 4 waiting for a restore, 5 not public-ready); 64 is a wrong call or a missing setting,
# so that it is never read as an answer of the server.
set -euo pipefail

readonly EXIT_WRONG_CALL=64

error() {
	echo "::error::server-command.sh: $*" >&2
	exit "$EXIT_WRONG_CALL"
}

command_line="$*"
[[ $command_line =~ ^(deploy\ sha-[0-9a-f]{12}(\ drill)?|status|public-ready)$ ]] || error "use: deploy sha-<12 hex> [drill] | status | public-ready"
for name in DEPLOY_HOST DEPLOY_KNOWN_HOSTS DEPLOY_SSH_KEY; do
	[[ -n ${!name:-} ]] || error "$name is missing in the production environment (docs/how-to/deploy-and-recover.md)."
done

folder=$(mktemp -d)
trap 'rm -rf "$folder"' EXIT
(
	umask 077
	printf '%s\n' "$DEPLOY_SSH_KEY" >"$folder/key"
	printf '%s\n' "$DEPLOY_KNOWN_HOSTS" >"$folder/known_hosts"
)
status=0
ssh -i "$folder/key" -o IdentitiesOnly=yes -o BatchMode=yes -o StrictHostKeyChecking=yes \
	-o UserKnownHostsFile="$folder/known_hosts" -o ConnectTimeout=20 \
	"veyra-deploy@$DEPLOY_HOST" "$command_line" || status=$?
exit "$status"
