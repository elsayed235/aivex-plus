#!/usr/bin/env bash
# First install and every later update:  sudo bash /opt/aivex/src/deploy/update.sh
# Builds the new version beside the running one, backs up, then swaps. Goes back if it does not start.
set -euo pipefail

BASE=${AIVEX_BASE:-/opt/aivex}
URL=${AIVEX_URL:-http://127.0.0.1:5000/en}
SRC=$BASE/src APP=$BASE/app NEW=$BASE/app.new OLD=$BASE/app.old

healthy() {
  for _ in $(seq 30); do
    curl -fs -o /dev/null "$URL" && return 0
    sleep 1
  done
  return 1
}

git -C "$SRC" pull --ff-only
rm -rf "$NEW"
dotnet publish "$SRC/AivexPlus.Web" -c Release -o "$NEW"

if [ -d "$APP" ]; then bash "$SRC/deploy/backup.sh"; fi

systemctl stop aivex || true
rm -rf "$OLD"
if [ -d "$APP" ]; then mv "$APP" "$OLD"; fi
mv "$NEW" "$APP"
systemctl start aivex

if healthy; then
  echo "Done. The site is running."
  exit 0
fi

echo "The new version did not start. See: journalctl -u aivex -n 50" >&2
if [ -d "$OLD" ]; then
  systemctl stop aivex || true
  rm -rf "$APP"
  mv "$OLD" "$APP"
  systemctl start aivex
  echo "The previous version is back." >&2
fi
exit 1
