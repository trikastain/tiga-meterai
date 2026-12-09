#!/usr/bin/env bash
# Compile every scripts folder against the real Unity 6000.3.30f1 assemblies, using the
# editor's own Roslyn (Data/DotNetSdkRoslyn/csc.dll) and netstandard 2.1 reference.
# This does not need a Unity licence and catches C#/API errors before a player build.
#
#   ./tools/verify_unity_compile.sh            # all four configurations
#   ./tools/verify_unity_compile.sh webgl      # player scripts with UNITY_WEBGL
#
# Configurations:
#   core    Assets/Scripts/Core             netstandard only (no UnityEngine)
#   player  Core+Game, desktop defines      UnityEngine modules, no UNITY_WEBGL
#   webgl   Core+Game, UNITY_WEBGL          UnityEngine modules, no UNITY_EDITOR
#   editor  Core+Game+Editor, UNITY_EDITOR  UnityEngine + UnityEditor.dll
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
root="$(cd "$here/.." && pwd)"

unity="${UNITY_EDITOR:-/root/Unity/Hub/Editor/6000.3.30f1/Editor}"
dotnet="$unity/Data/NetCoreRuntime/dotnet"
csc="$unity/Data/DotNetSdkRoslyn/csc.dll"
netstd="$unity/Data/NetStandard/ref/2.1.0/netstandard.dll"
modules=("$unity"/Data/Managed/UnityEngine/UnityEngine*.dll)
editor_dll="$unity/Data/Managed/UnityEditor.dll"

missing=0
for f in "$dotnet" "$csc" "$netstd" "$editor_dll" "${modules[0]}"; do
    [ -e "$f" ] || { echo "verify: missing $f" >&2; missing=1; }
done
[ "$missing" = 0 ] || { echo "verify: Unity 6000.3.30f1 install incomplete" >&2; exit 1; }

out="${TMPDIR:-/tmp}/tm-roslyn"
rm -rf "$out"; mkdir -p "$out"

refs=()
for m in "${modules[@]}"; do refs+=("-r:$m"); done

core=("$root"/Assets/Scripts/Core/*.cs)
game=("$root"/Assets/Scripts/Game/*.cs)
editor=("$root"/Assets/Editor/*.cs)
common=(-nologo -nostdlib -target:library -langversion:9 -warn:4)

compile() {
    local name="$1" outfile="$2"; shift 2
    echo "== $name"
    if ! "$dotnet" "$csc" "${common[@]}" "-out:$outfile" "$@" 2>&1; then
        echo "verify: $name FAILED" >&2
        exit 1
    fi
    echo "   ok  $(basename "$outfile")"
}

want="${1:-all}"
if [ "$want" = all ] || [ "$want" = core ]; then
    compile core "$out/core.dll" -r:"$netstd" "${core[@]}"
fi
if [ "$want" = all ] || [ "$want" = player ]; then
    compile player "$out/player-desktop.dll" "${refs[@]}" -r:"$netstd" "${core[@]}" "${game[@]}"
fi
if [ "$want" = all ] || [ "$want" = webgl ]; then
    compile webgl "$out/player-webgl.dll" -define:UNITY_WEBGL "${refs[@]}" -r:"$netstd" "${core[@]}" "${game[@]}"
fi
if [ "$want" = all ] || [ "$want" = editor ]; then
    compile editor-runtime "$out/editor-runtime.dll" -define:UNITY_EDITOR "${refs[@]}" -r:"$netstd" "${core[@]}" "${game[@]}"
    # Editor with WebGL selected compiles runtime code with both symbols; the !UNITY_EDITOR guards must hold.
    compile editor-webgl-runtime "$out/editor-webgl-runtime.dll" -define:UNITY_EDITOR,UNITY_WEBGL "${refs[@]}" -r:"$netstd" "${core[@]}" "${game[@]}"
    compile editor-tools "$out/editor-tools.dll" -define:UNITY_EDITOR "${refs[@]}" \
        -r:"$editor_dll" -r:"$out/editor-runtime.dll" -r:"$netstd" "${editor[@]}"
fi

echo "verify: all selected configurations compiled with Unity $(tr -d '\r' < "$root/ProjectSettings/ProjectVersion.txt" | sed -n 's/^m_EditorVersion: //p')"
