#!/usr/bin/env bash
# Official Unity WebGL build from the command line, with an explicit exit status.
#
#   ./tools/build_webgl.sh [output-dir] [timeout-seconds]
#
# Equivalent raw command:
#   Unity -batchmode -nographics -quit \
#     -projectPath . -buildTarget webgl \
#     -executeMethod TigaMeterai.EditorTools.WebGLBuild.BuildFromCommandLine \
#     -buildOutput Builds/WebGL -logFile Logs/webgl-build.log
#
# Exit codes: the editor's own (0 = build succeeded). This wrapper adds:
#   2 module missing, 3 timeout, 4 no editor found, otherwise Unity's code.
set -uo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
root="$(cd "$here/.." && pwd)"

unity="${UNITY_EDITOR:-/root/Unity/Hub/Editor/6000.3.30f1/Editor/Unity}"
output="${1:-Builds/WebGL}"
limit="${2:-900}"
log="$root/Logs/webgl-build.log"

[ -x "$unity" ] || { echo "build_webgl: editor not executable: $unity" >&2; exit 4; }
if [ ! -d "$(dirname "$unity")/Data/PlaybackEngines/WebGLSupport" ]; then
    echo "build_webgl: WebGL build module is not installed (Data/PlaybackEngines/WebGLSupport missing)." >&2
    echo "build_webgl: install it via Unity Hub -> Installs -> this editor -> Add modules -> Web Build Support." >&2
    exit 2
fi

mkdir -p "$root/Logs"
cd "$root"
timeout "$limit" "$unity" -batchmode -nographics -quit \
    -projectPath "$root" -buildTarget webgl \
    -executeMethod TigaMeterai.EditorTools.WebGLBuild.BuildFromCommandLine \
    -buildOutput "$output" \
    -logFile "$log"
code=$?

case "$code" in
    0)  echo "build_webgl: succeeded -> $root/$output" ;;
    124) echo "build_webgl: timed out after ${limit}s (log: $log)" >&2 ;;
    *)  echo "build_webgl: failed with exit $code (log: $log)" >&2
        [ -f "$log" ] && tail -n 25 "$log" >&2 ;;
esac
exit "$code"
