#!/bin/sh
set -eu
cd "$(dirname "$0")/.."
editor="/Applications/Unity/Hub/Editor/6000.7.1f1/Unity.app/Contents/MacOS/Unity"
mkdir -p Logs Builds
export DOTNET_PROCESSOR_COUNT=2
export BEE_MAX_JOBS=2
# Run with low-priority scheduling and a small worker pool on the development Mac.
exec /usr/bin/nice -n 14 /usr/sbin/taskpolicy -c utility "$editor" -batchmode -quit -nographics -job-worker-count 1 \
    -desiredWorkerCount 1 -standbyWorkerCount 0 -projectPath "$PWD" \
    -executeMethod KiteportBuild.Mac -logFile "$PWD/Logs/BuildMac.log"
