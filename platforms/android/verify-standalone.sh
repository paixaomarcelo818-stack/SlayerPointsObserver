#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
MANIFEST="$ROOT/platforms/android/app/src/main/AndroidManifest.xml"
UI="$ROOT/platforms/android/app/src/main/assets/index.html"
ACTIVITY="$ROOT/platforms/android/app/src/main/java/com/nexus/slayercontrolcenter/MainActivity.java"

test -f "$MANIFEST"
test -f "$UI"
test -f "$ACTIVITY"

if grep -q '<uses-permission' "$MANIFEST"; then
  echo "Unexpected Android permission declared in standalone demo." >&2
  exit 1
fi

grep -q 'android:allowBackup="false"' "$MANIFEST"
grep -q 'android:usesCleartextTraffic="false"' "$MANIFEST"
grep -q 'settings.setAllowContentAccess(false)' "$ACTIVITY"
grep -q 'settings.setAllowFileAccessFromFileURLs(false)' "$ACTIVITY"
grep -q 'settings.setAllowUniversalAccessFromFileURLs(false)' "$ACTIVITY"
grep -q 'Integração indisponível' "$UI"
grep -q 'Controles do jogo' "$UI"
grep -q 'não possui um método Android compatível e validado' "$UI"

echo "Android standalone safety checks passed."
