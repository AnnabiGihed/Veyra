#!/usr/bin/env bash
# Tells which images of a release are already in the registry, so that backend.yml never moves a released tag.
#
# Usage: published-images.sh <registry> sha-<12 hex>
#   needs `docker buildx`, signed in to the registry
# Prints `<image>=true` or `<image>=false` for api, jobs, web and migrator on standard output, for GITHUB_OUTPUT. An
# image is missing when the registry answers "not found", or refuses the read with 401 or 403: GHCR may answer so for a
# package that does not exist yet, and when the access is really broken the push that follows fails too, so no tag can
# move. Every other failure (network, registry) ends with exit code 1. Exit code 2 is a wrong call.
set -euo pipefail

error() {
	echo "::error::published-images.sh: $*" >&2
	exit 1
}

if (($# != 2)) || [[ ! $2 =~ ^sha-[0-9a-f]{12}$ ]]; then
	echo "usage: published-images.sh <registry> sha-<12 hex>" >&2
	exit 2
fi
registry=$1
tag=$2

for image in api jobs web migrator; do
	reference="$registry/veyra-$image:$tag"
	if answer=$(docker buildx imagetools inspect "$reference" 2>&1); then
		echo "$reference is already published; it is not pushed again." >&2
		echo "$image=true"
	elif grep -qxF "ERROR: $reference: not found" <<<"${answer//$'\r'/}"; then
		echo "$image=false"
	elif grep -qE '^ERROR: .*: (401 Unauthorized|403 Forbidden)$' <<<"${answer//$'\r'/}"; then
		echo "::notice::published-images.sh: reading $reference was refused; it is treated as not published." >&2
		echo "$image=false"
	else
		printf '%s\n' "$answer" >&2
		error "cannot tell whether $reference is published"
	fi
done
