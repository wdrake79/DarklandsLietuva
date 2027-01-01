#!/usr/bin/env bash
# Packs the testers' download for Windows: the program, Make-test-saves and START-HERE.txt, and no file of the original game.
#   tools/testers/pack.sh <number of the beta> <new output folder> [game folder]
# With a game folder named, every packed file is compared with every file of the original; one that is the same stops it.
# The release's notes are releases/lietuva-beta-<number>/release-notes.md.
set -euo pipefail
beta=$1 out=$2 game=${3:-}
root=$(cd "$(dirname "$0")/../.." && pwd)
notes=$root/releases/lietuva-beta-$beta/release-notes.md
name=DarklandsLietuva-beta-$beta
[ -f "$notes" ] || { echo "no $notes" >&2; exit 1; }
mkdir "$out" || { echo "name a folder that is not there yet" >&2; exit 1; }
out=$(cd "$out" && pwd)

# the version players see: Walpurgis's own, with ours behind the + (the version ranges of mods read only what is before it)
version=$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' "$root/Directory.Build.props")
dotnet publish "$root/src/Darklands.Host.Sdl" -nologo -v q -p:PublishProfile=win-x64 -p:PublishDir="$out/$name/" \
    -p:InformationalVersion="$version+Lietuva-$beta" -p:ReleaseNotesFile="$notes"
dotnet publish "$root/tools/test-saves" -nologo -v q -c Release -r win-x64 --self-contained -p:PublishSingleFile=true \
    -p:EnableCompressionInSingleFile=true -p:InformationalVersion="$version+Lietuva-$beta" -o "$out/test-saves"

cp "$out/test-saves/Make-test-saves.exe" "$root/tools/testers/walpurgis.settings.json" "$out/$name/"
# Notepad's line ends
sed 's/$/\r/' "$root/tools/testers/START-HERE.txt" > "$out/$name/START-HERE.txt"

# nothing of the original may be in it: neither by name nor by content, and no saved game (it holds the original's places)
bad=$(cd "$out/$name" && find . -type f | grep -iE '\.(cat|pan|dgt|pic|img|enm|loc|cty|dsc|snt|alc|lst|map|msg|dlb|dlc|sav|bsv|iso|rom|sf2)$|darkland\.|dksave|/msgfiles|/pics/|\.worlds\.json$' || true)
[ -z "$bad" ] || { echo "files of the original, or saved games:" >&2; echo "$bad" >&2; exit 1; }
if [ -n "$game" ]; then
    same=$( { (cd "$game" && find . -type f -size +0 -exec sha256sum {} +); echo ==; (cd "$out/$name" && find . -type f -exec sha256sum {} +); } \
        | awk '$1=="==" {packed=1; next} !packed {o[$1]=$2; next} $1 in o {print $2 " is " o[$1]}')
    [ -z "$same" ] || { echo "the same as a file of the original:" >&2; echo "$same" >&2; exit 1; }
    echo "compared with the original's files: none is in the download"
fi
(cd "$out" && zip -qr "$name-Windows.zip" "$name")
ls -l "$out/$name-Windows.zip"
sha256sum "$out/$name-Windows.zip"
