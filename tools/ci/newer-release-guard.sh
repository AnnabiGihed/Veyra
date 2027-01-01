#!/usr/bin/env bash
# Refuses to deploy a commit that is older than the release the server runs, as a re-run of an old workflow would
# (ADR-0019). Going back is done on purpose, with `veyra-deploy-root rollback` on the server.
#
# Usage: newer-release-guard.sh <commit sha>
#   needs what server-command.sh needs, GH_TOKEN, GH_REPO and the GitHub CLI; the token needs contents: read
# It reads the current release from the server's `status` and compares it with the commit through the GitHub compare API.
# It passes when the commit is ahead of or equal to that release, and when nothing is deployed yet; a drill is compared
# like any deployment. An unreadable status or an API error fails. Exit codes: 0 passes, 1 refused or failed, 2 usage.
set -euo pipefail

GUARD_NAME="newer-release-guard.sh"
here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=tools/ci/common.sh
. "$here/common.sh"

if (($# != 1)) || [[ ! $1 =~ ^[0-9a-f]{12,40}$ ]]; then
	fail "use: newer-release-guard.sh <commit sha>" 2
fi
commit=$1
[[ -n "${GH_TOKEN:-}" ]] || fail "GH_TOKEN must be set." 2
[[ -n "${GH_REPO:-}" ]] || fail "GH_REPO must be set." 2

status=$(bash "$here/server-command.sh" status) || fail "the server did not answer 'status'."
current=$(sed -n -E 's/^current:[[:space:]]+(none|sha-[0-9a-f]{12})[[:space:]]*$/\1/p' <<<"$status")
case "$current" in
	none)
		echo "Nothing is deployed yet."
		exit 0
		;;
	sha-????????????) ;;
	*) fail "the status of the server names no current release." ;;
esac

# The answer describes the commit as seen from the release that runs.
relation=$(gh api "repos/${GH_REPO}/compare/${current#sha-}...${commit}" --jq .status) ||
	fail "comparing ${current} with ${commit} through the GitHub API failed."
case "$relation" in
	ahead | identical) echo "${commit} is ${relation} of ${current}; the deployment may proceed." ;;
	behind | diverged)
		fail "${commit} is ${relation} of ${current}, which the server runs, so it is not deployed. To go back, run 'sudo veyra-deploy-root rollback' on the server."
		;;
	*) fail "the GitHub API gave the unexpected comparison '${relation}'." ;;
esac
