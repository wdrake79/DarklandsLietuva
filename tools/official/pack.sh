#!/usr/bin/env bash
# Packs the testers' download from beta 2 on: the eleven mods of convert.py for the official Walpurgis, and START-HERE.txt.
#   tools/official/pack.sh <number of the beta> <new output folder> [game folder]
# With a game folder named, every file of the mods is compared with every file of the original; one that is the same stops it.
# The release's notes are releases/lietuva-beta-<number>/release-notes.md.
set -euo pipefail
beta=$1 out=$2 game=${3:-}
root=$(cd "$(dirname "$0")/../.." && pwd)
notes=$root/releases/lietuva-beta-$beta/release-notes.md
name=DarklandsLietuva-beta-$beta
[ -f "$notes" ] || { echo "no $notes" >&2; exit 1; }
grep -q "beta $beta," "$root/tools/official/START-HERE.txt" || { echo "START-HERE.txt speaks of another beta" >&2; exit 1; }
mkdir "$out" || { echo "name a folder that is not there yet" >&2; exit 1; }
out=$(cd "$out" && pwd)
python3 -I "$root/tools/official/convert.py" "$out/made"

mkdir "$out/$name"
mv "$out/made/zips" "$out/$name/mods"
cp "$root/LICENSE" "$out/$name/"
for file in "$root/tools/official/START-HERE.txt" "$notes"; do sed 's/$/\r/' "$file" > "$out/$name/$(basename "$file")"; done
mv "$out/$name/release-notes.md" "$out/$name/RELEASE_NOTES.txt"

# nothing of the original may be in it
bad=$(cd "$out/made" && find . -type f | grep -vE '/mod\.json$|\.(json|txt|md|png|ogg)$' || true)
[ -z "$bad" ] || { echo "files of a kind not expected here:" >&2; echo "$bad" >&2; exit 1; }
if [ -n "$game" ]; then
    same=$( { (cd "$game" && find . -type f -size +0 -exec sha256sum {} +); echo ==; (cd "$out/made" && find . -type f -exec sha256sum {} +); } \
        | awk '$1=="==" {packed=1; next} !packed {o[$1]=$2; next} $1 in o {print $2 " is " o[$1]}')
    [ -z "$same" ] || { echo "the same as a file of the original:" >&2; echo "$same" >&2; exit 1; }
    echo "compared with the original's files: none is in the download"
fi
(cd "$out" && zip -qr "$name-mods.zip" "$name")
ls -l "$out/$name-mods.zip"
sha256sum "$out/$name-mods.zip"
