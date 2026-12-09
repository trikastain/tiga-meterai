#!/usr/bin/env bash
# Rebuild web/data/canon.json from Canon.cs and the shipped archive. Offline and deterministic.
# Usage: tools/export_web_canon.sh [Assets/StreamingAssets/arsip.json] [web/data/canon.json]
set -euo pipefail
cd "$(dirname "$0")/.."

ARCHIVE="${1:-Assets/StreamingAssets/arsip.json}"
OUT="${2:-web/data/canon.json}"
BIN="${TMPDIR:-/tmp}/tm-web-canon.exe"

mcs -langversion:latest -out:"$BIN" \
    Assets/Scripts/Core/Json.cs \
    Assets/Scripts/Core/Canon.cs \
    Assets/Scripts/Core/Archive.cs \
    Tools/ExportWebCanon.cs
mono "$BIN" "$ARCHIVE" "$OUT"
