#!/usr/bin/env bash
# Fails when the new APK is not signed with the certificate named by ANDROID_CERT_SHA256, or with another certificate than
# the APK of the highest published GitHub release. Android refuses to update an app whose signing certificate changed, and
# the first release has no earlier one to compare with, so a wrong key must stop the workflow before it publishes.
#
# Usage: certificate-guard.sh <new-signed-apk>
#   needs ANDROID_CERT_SHA256 (64 hexadecimal digits, colons allowed), ANDROID_HOME, and GH_TOKEN and GH_REPO for the GitHub CLI (the release APK is Veyra.apk)
# Every failure is reported as a ::error:: line on stderr.
set -euo pipefail

GUARD_NAME="certificate-guard.sh"
here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=tools/ci/common.sh
. "$here/common.sh"

[[ "$#" -eq 1 ]] || fail "Usage: $0 <new-signed-apk>" 2
[[ -f "$1" ]] || fail "APK '$1' does not exist."

expected="$(printf '%s' "${ANDROID_CERT_SHA256:-}" | tr -d ':[:space:]' | tr 'A-F' 'a-f')"
[[ "$expected" =~ ^[0-9a-f]{64}$ ]] \
  || fail "The variable ANDROID_CERT_SHA256 is missing or is not a SHA-256 digest (docs/how-to/deploy-and-recover.md)."

tools="$(build_tools_dir)"
[[ -x "$tools/apksigner" ]] || fail "apksigner not found or not executable in '$tools'."

# Prints the SHA-256 digest of the first signer certificate of an APK. The output is captured first: with pipefail a grep
# that does not match would end the script silently.
certificate_digest() {
  local apk="$1" output line
  output="$("$tools/apksigner" verify --print-certs "$apk" 2>&1)" || {
    echo "$output" >&2
    fail "apksigner verify rejected '$apk'."
  }
  line="$(printf '%s\n' "$output" | grep -i "certificate SHA-256 digest" | head -n 1 || true)"
  [[ -n "$line" ]] || fail "apksigner printed no certificate SHA-256 digest for '$apk'."
  printf '%s\n' "${line##*: }" | tr -d '[:space:]' | tr 'A-F' 'a-f'
}

new="$(certificate_digest "$1")"
echo "New APK certificate SHA-256:     $new"
[[ "$new" == "$expected" ]] || fail "The new APK is not signed with the certificate of ANDROID_CERT_SHA256."

tag="$(highest_release_tag)"
if [[ -z "$tag" ]]; then
  echo "No published release exists yet; the certificate matches the expected one."
  exit 0
fi

download="$(mktemp -d)"
trap 'rm -rf "$download"' EXIT
gh release download "$tag" --pattern "Veyra.apk" --dir "$download" || fail "Could not download Veyra.apk of release $tag."
[[ -f "$download/Veyra.apk" ]] || fail "Release $tag has no Veyra.apk."

old="$(certificate_digest "$download/Veyra.apk")"
echo "Release $tag certificate SHA-256: $old"
if [[ "$old" != "$new" ]]; then
  fail "The new APK is signed with another certificate than release $tag; the update would be refused on the phones."
fi
echo "The signing certificate is the same."
