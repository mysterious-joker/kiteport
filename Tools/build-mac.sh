#!/bin/sh
set -eu
cd "$(dirname "$0")/.."
editor="/Applications/Unity/Hub/Editor/6000.7.1f1/Unity.app/Contents/MacOS/Unity"
method=KiteportBuild.Mac
app="Builds/Neral.app"
if [ "${1:-}" = "--side-by-side" ]; then
    version=$(awk '/^  bundleVersion: / {print $2; exit}' ProjectSettings/ProjectSettings.asset)
    case "$version" in ''|*[!0-9.]*) echo "Invalid project version" >&2; exit 1;; esac
    method=KiteportBuild.SideBySide
    app="Builds/$version/Neral.app"
fi
mkdir -p Logs "$(dirname "$app")"
export DOTNET_PROCESSOR_COUNT=2
export BEE_MAX_JOBS=2
# Run with low-priority scheduling and a small worker pool on the development Mac.
/usr/bin/nice -n 14 /usr/sbin/taskpolicy -c utility "$editor" -batchmode -quit -nographics -job-worker-count 1 \
    -desiredWorkerCount 1 -standbyWorkerCount 0 -projectPath "$PWD" \
    -executeMethod "$method" -logFile "$PWD/Logs/BuildMac.log"
if grep -Eq 'Shader error|error CS[0-9]+' Logs/BuildMac.log; then
    grep -E 'Shader error|error CS[0-9]+' Logs/BuildMac.log >&2
    exit 1
fi
# Locally sign the finished Apple silicon player, including its native libraries.
# Some Unity Mono libraries retain signatures from before architecture thinning.
mkdir -p "$app/Contents/PlugIns"
/usr/bin/xcrun clang -arch arm64 -fobjc-arc -O2 -bundle -framework AppKit Tools/Kitepad.m \
    -o "$app/Contents/PlugIns/Kitepad.bundle"
for library in "$app"/Contents/Frameworks/*.dylib "$app"/Contents/PlugIns/*.bundle; do
    [ -e "$library" ] || continue
    /usr/bin/codesign --force --sign - --timestamp=none "$library"
done
/usr/bin/codesign --force --sign - --timestamp=none "$app"
/usr/bin/codesign --verify --deep --strict "$app"

# Publish a single Finder entry after signing. Leave real directories and
# unrelated links alone, and never advance it on a failed Unity build.
if [ "$method" = KiteportBuild.SideBySide ]; then
    /usr/bin/install -m 755 Tools/Art/Meet-Vey.command "Builds/$version/Meet Vey.command"
    latest=Builds/Latest
    if [ ! -e "$latest" ] && [ ! -L "$latest" ]; then
        ln -s "$version" "$latest"
    elif [ -L "$latest" ]; then
        case "$(readlink "$latest")" in
            ''|*[!0-9.]*) echo "Leaving existing $latest link unchanged" >&2 ;;
            *) ln -sfn "$version" "$latest" ;;
        esac
    fi
fi
