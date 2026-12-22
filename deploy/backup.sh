#!/usr/bin/env bash
# Database + uploaded images + keys in one file. Safe while the site is running. Keeps the last 14.
set -euo pipefail
umask 077

DATA=${AIVEX_DATA:-/var/lib/aivex}
OUT=${AIVEX_BACKUPS:-/var/backups/aivex}
TMP=$(mktemp -d)
trap 'rm -rf "$TMP"' EXIT

mkdir -p "$OUT"
sqlite3 "$DATA/aivex.db" ".timeout 10000" ".backup '$TMP/aivex.db'"
cp -R "$DATA/media" "$DATA/keys" "$TMP/"
FILE=$OUT/aivex-$(date +%Y%m%d-%H%M%S).tar.gz
tar -czf "$FILE" -C "$TMP" aivex.db media keys
ls -1t "$OUT"/aivex-*.tar.gz | tail -n +15 | while read -r f; do rm -f "$f"; done
echo "Backup: $FILE"
