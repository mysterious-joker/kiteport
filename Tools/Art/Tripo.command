#!/bin/sh
# A separate Blender session. Do not install into the user's regular profile.
set -eu
umask 077
cd "$(dirname "$0")/../.."
blender="${BLENDER_EXE:-/Applications/Blender.app/Contents/MacOS/Blender}"
export BLENDER_USER_RESOURCES="$PWD/BuildArtifacts/Tripo/profile"
mkdir -p "$BLENDER_USER_RESOURCES"
case "${1:-}" in
    --check) set -- --background ;;
    '') set -- ;;
    *) echo "Usage: Tripo.command [--check]" >&2; exit 2 ;;
esac
exec "$blender" "$@" --offline-mode --factory-startup --disable-autoexec --python-exit-code 1 \
    --python "$PWD/Tools/Art/tripo_trial.py"
