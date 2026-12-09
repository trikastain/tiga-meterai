#!/usr/bin/env bash
# Compile the engine-agnostic game rules together with the acceptance tests and run them.
# mcs (mono) is used so the suite also passes on machines without the Unity editor.
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
root="$here/.."
out="${TMPDIR:-/tmp}/tm-tests"
mkdir -p "$out"

canon="$root/Tests/fixtures/canon.md"
if [ ! -f "$canon" ]; then
  canon="/root/Three-Meterai/Jianghu_Tiga_Meterai_Lengkap (1).md"
fi

mcs -optimize+ -warn:4 -out:"$out/tests.exe" \
  "$root"/Assets/Scripts/Core/*.cs \
  "$root/Tests/Smoke.cs"

mono "$out/tests.exe" "$canon"
