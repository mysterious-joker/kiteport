#!/bin/sh
# The separate Winterglass preview never loads the player's story save.
set -eu
cd "$(dirname "$0")"
exec /usr/bin/open -n "$PWD/Neral.app" --args -neralAtelier -screen-fullscreen 0 -screen-width 1440 -screen-height 900 -logFile "$HOME/Library/Logs/Neral-Winterglass.log"
