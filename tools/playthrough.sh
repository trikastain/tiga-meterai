#!/usr/bin/env bash
# Plays the real rules headlessly and prints pacing. No Unity needed.
set -e
cd "$(dirname "$0")/.."
mkdir -p tools/bin
mcs -target:exe -langversion:latest -out:tools/bin/playthrough.exe \
    Assets/Scripts/Core/*.cs Tools/Playthrough.cs
mono tools/bin/playthrough.exe "$@"
