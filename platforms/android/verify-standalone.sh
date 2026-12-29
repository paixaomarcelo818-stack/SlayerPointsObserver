#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
MANIFEST="$ROOT/platforms/android/app/src/main/AndroidManifest.xml"
UI="$ROOT/platforms/android/app/src/main/assets/index.html"
ACTIVITY="$ROOT/platforms/android/app/src/main/java/com/nexus/slayercontrolcenter/MainActivity.java"

test -f "$MANIFEST"
test -f "$UI"
test -f "$ACTIVITY"

if grep -q '<uses-permission' "$MANIFEST" && grep '<uses-permission' "$MANIFEST" | grep -v 'android.permission.INTERNET' >/dev/null; then
  echo "Only the INTERNET permission is allowed for the fixed GitHub release check." >&2
  exit 1
fi
grep -q 'android.permission.INTERNET' "$MANIFEST"
grep -q 'https://api.github.com/repos/paixaomarcelo818-stack/SlayerPointsObserver/releases/latest' "$ACTIVITY"
grep -q 'NEXUS_VERSION = "2.6.0"' "$ACTIVITY"

grep -q 'android:allowBackup="false"' "$MANIFEST"
grep -q 'android:usesCleartextTraffic="false"' "$MANIFEST"
grep -q 'settings.setAllowContentAccess(false)' "$ACTIVITY"
grep -q 'settings.setAllowFileAccessFromFileURLs(false)' "$ACTIVITY"
grep -q 'settings.setAllowUniversalAccessFromFileURLs(false)' "$ACTIVITY"
grep -q 'Integração indisponível' "$UI"
grep -q 'Controles do jogo' "$UI"
grep -q 'BLOQUEADOS — integração não validada' "$UI"
grep -q 'Histórico e painel' "$UI"
grep -q 'Consultar versão mais recente no GitHub' "$UI"
grep -q 'nexus.multiplierHistory' "$UI"

echo "Android standalone safety checks passed."
