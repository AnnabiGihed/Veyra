#!/usr/bin/env bash
# Prints the versionCode of an APK.
#
# Usage: version-code.sh <apk>
#   needs ANDROID_HOME with the build-tools of an installed Android SDK
# Every failure is reported as a ::error:: line on stderr.
set -euo pipefail

GUARD_NAME="version-code.sh"
here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=tools/ci/common.sh
. "$here/common.sh"

[[ "$#" -eq 1 ]] || fail "Usage: $0 <apk>" 2
[[ -f "$1" ]] || fail "APK '$1' does not exist."

tools="$(build_tools_dir)"
[[ -x "$tools/aapt2" ]] || fail "aapt2 not found or not executable in '$tools'."

badging="$("$tools/aapt2" dump badging "$1")" || fail "aapt2 dump badging failed for '$1'."
code="$(printf '%s\n' "$badging" | sed -n "s/^package: .*versionCode='\([0-9]*\)'.*/\1/p" | head -n 1)"
[[ -n "$code" ]] || fail "No versionCode found in the badging of '$1'."
echo "$code"
