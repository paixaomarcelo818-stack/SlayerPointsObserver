#!/usr/bin/env bash
set -euo pipefail

GAME_PATH="${1:-${IDLESLAYER_PATH:-}}"
if [[ -z "$GAME_PATH" ]]; then
  echo "Uso: IDLESLAYER_PATH=/caminho/IdleSlayer bash scripts/build-idle-slayer-modmenu.sh" >&2
  echo "Ou: bash scripts/build-idle-slayer-modmenu.sh /caminho/IdleSlayer" >&2
  exit 2
fi
if [[ ! -d "$GAME_PATH" ]]; then
  echo "Pasta de instalação não encontrada: $GAME_PATH" >&2
  exit 2
fi
GAME_PATH="$(cd "$GAME_PATH" && pwd)"

required=(
  "MelonLoader/net6/MelonLoader.dll"
  "MelonLoader/net6/0Harmony.dll"
  "MelonLoader/Il2CppAssemblies/UnityEngine.CoreModule.dll"
  "MelonLoader/Il2CppAssemblies/UnityEngine.IMGUIModule.dll"
)
missing=0
for relative_path in "${required[@]}"; do
  if [[ ! -f "$GAME_PATH/$relative_path" ]]; then
    echo "Assembly ausente: $relative_path" >&2
    missing=1
  fi
done

if [[ "$missing" -ne 0 ]]; then
  echo "Build interrompido: confira se MelonLoader foi iniciado ao menos uma vez e se os assemblies acima existem." >&2
  exit 2
fi

export IDLESLAYER_PATH="$GAME_PATH"
dotnet build projects/IdleSlayerModMenuHub/IdleSlayerModMenu.csproj --configuration Release "-p:IdleSlayerPath=$GAME_PATH"

echo "Build concluído. Isso confirma compilação, não teste dentro do jogo."
