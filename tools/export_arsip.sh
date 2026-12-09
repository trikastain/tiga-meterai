#!/usr/bin/env bash
# Rebuild Assets/StreamingAssets/arsip.json from the canon markdown.
# Usage: tools/export_arsip.sh [path/to/canon.md]
set -euo pipefail
cd "$(dirname "$0")/.."

CANON="${1:-/root/Three-Meterai/Jianghu_Tiga_Meterai_Lengkap (1).md}"
OUT="Assets/StreamingAssets/arsip.json"
mkdir -p "$(dirname "$OUT")"

mcs -langversion:latest -out:/tmp/tm-export.exe \
    Assets/Scripts/Core/Json.cs \
    Assets/Scripts/Core/Archive.cs \
    Tools/ExportArsip.cs
mono /tmp/tm-export.exe "$CANON" "$OUT"
echo "arsip.json -> $OUT ($(stat -c%s "$OUT") bytes)"
