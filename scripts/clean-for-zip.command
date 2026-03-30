#!/usr/bin/env bash
# Removes build artifacts so the repo is safe to zip: Client node_modules/dist, .NET bin/obj.
# Double-click in Finder (runs in Terminal) or run: ./clean-for-zip.command

pause_if_interactive() {
  if [ -z "${NO_PAUSE:-}" ] && [ -t 1 ]; then
    echo
    read -r -p "Press Enter to close this window..." _
  fi
}

on_exit() {
  rc=$?
  if [ "$rc" -ne 0 ]; then
    echo
    echo "Script failed with exit code $rc."
    pause_if_interactive
  fi
}

trap on_exit EXIT
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
CLIENT="$ROOT/NorthwindTraders.Client"

rm -rf "$CLIENT/node_modules" "$CLIENT/dist"

while IFS= read -r -d '' csproj; do
  dir="$(dirname "$csproj")"
  rm -rf "$dir/bin" "$dir/obj"
done < <(find "$ROOT" \( -type d -name node_modules \) -prune -o -type f -name "*.csproj" -print0)

echo "Clean complete. Ready to zip."
pause_if_interactive
