# Android ARM64 — NEXUS

**Status: aplicativo de demonstração independente; integração com o Idle Slayer não implementada.**

O dispositivo de desenvolvimento informado pelo usuário é Android 15 (API 35), ARM64 / `arm64-v8a`. Isso confirma a arquitetura do telefone, não a compatibilidade de um carregador de mods ou do Idle Slayer 7.4.4.

## APK de demonstração

O projeto nativo em [app/](app/) empacota a interface local NEXUS em um WebView. O workflow [Android NEXUS Prototype](../../.github/workflows/android-prototype.yml) compila um APK debug e publica o artefato do GitHub Actions.

Esse APK:
- abre uma interface local independente;
- não solicita permissões de armazenamento, rede, sobreposição ou acesso ao jogo;
- não se conecta ao Idle Slayer;
- não lê memória, saves ou arquivos privados;
- não aplica multiplicadores nem automatiza gameplay.

O APK debug é um artefato temporário de teste, não uma versão assinada para distribuição.

## Compatibilidade real

Consulte [COMPATIBILITY.md](COMPATIBILITY.md) para a matriz de evidências e os bloqueios. O suporte oficial do MelonLoader para Android ARM64 ainda não está estabelecido como compatível; o suporte para Idle Slayer 7.4.4 também não foi verificado.

## Diagnóstico Termux

O script [termux-diagnostics.sh](termux-diagnostics.sh) coleta informações gerais do ambiente, sem instalar pacotes nem acessar dados do jogo.

Para executar no Termux:

```sh
pkg install curl
curl -fsSLo termux-diagnostics.sh https://raw.githubusercontent.com/paixaomarcelo818-stack/SlayerPointsObserver/fix/hub-build-ci-and-tests/platforms/android/termux-diagnostics.sh
bash termux-diagnostics.sh
```

Se `curl` já estiver instalado, pule a primeira linha. Revise a saída antes de compartilhá-la; não envie saves, tokens ou dados privados.

## Build local

Em um ambiente com Android SDK, Java 17 e Gradle 8.9:

```sh
gradle -p platforms/android/app assembleDebug
```

O APK é gerado em `platforms/android/app/build/outputs/apk/debug/app-debug.apk`.

**Próximo bloqueio:** identificar e validar uma cadeia de carregamento Android ARM64 compatível com o Idle Slayer 7.4.4. Até isso acontecer, a integração de gameplay permanece desativada.
