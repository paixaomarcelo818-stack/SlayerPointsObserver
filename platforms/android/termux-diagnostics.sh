#!/data/data/com.termux/files/usr/bin/bash
# Read-only environment report for the Android adapter investigation.
# This script does not install packages, access game data, or modify settings.

set -u

print_value() {
  local label="$1"
  local value="$2"
  printf '%-24s %s\n' "${label}:" "${value:-indisponível}"
}

has_command() {
  if command -v "$1" >/dev/null 2>&1; then
    printf 'disponível (%s)\n' "$(command -v "$1")"
  else
    printf 'não encontrado\n'
  fi
}

printf '%s\n' '=== Diagnóstico Termux / Android (somente leitura) ==='
print_value 'Data do relatório' "$(date -Iseconds 2>/dev/null || date)"
print_value 'Kernel / arquitetura' "$(uname -srm 2>/dev/null || uname -a)"

if command -v getprop >/dev/null 2>&1; then
  print_value 'Android API' "$(getprop ro.build.version.sdk)"
  print_value 'Android versão' "$(getprop ro.build.version.release)"
  print_value 'ABI principal' "$(getprop ro.product.cpu.abi)"
  print_value 'ABIs suportadas' "$(getprop ro.product.cpu.abilist)"
else
  print_value 'Propriedades Android' 'getprop não disponível'
fi

printf '\n%s\n' '=== Ferramentas disponíveis ==='
for tool in termux-info pkg git curl wget dotnet mono java clang cmake make python python3; do
  printf '%-12s %s\n' "$tool" "$(has_command "$tool")"
done

printf '\n%s\n' '=== Limites deste diagnóstico ==='
printf '%s\n' \
  '- Nenhum pacote foi instalado ou atualizado.' \
  '- Nenhum arquivo do Idle Slayer foi aberto ou alterado.' \
  '- Nenhuma DLL, APK, preferência ou save foi modificado.' \
  '- Este relatório não comprova compatibilidade do mod com Android.' \
  '- Compartilhe a saída somente se estiver confortável; revise antes qualquer dado pessoal.'

printf '\n%s\n' 'Diagnóstico concluído.'
