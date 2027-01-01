#!/usr/bin/env bash
# Fails unless the server says that the off-server copies and the restore drill are recent (ADR-0019). The APK of the
# public channel is released only after this passed for the same commit.
#
# Usage: public-ready.sh
#   needs what server-command.sh needs
# Exit code 0 when the server's `public-ready` command ends with 0; 1 otherwise. The text it prints decides nothing.
set -euo pipefail

here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

status=0
bash "$here/server-command.sh" public-ready || status=$?
case $status in
	0) ;;
	5)
		echo "::error::public-ready.sh: the server is not ready for a public release; see the reasons above." >&2
		exit 1
		;;
	*)
		echo "::error::public-ready.sh: the server did not answer 'public-ready' (exit $status)." >&2
		exit 1
		;;
esac
