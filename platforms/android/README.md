# Android ARM64 — trilha independente

Status: **planejamento técnico; não é um mod funcional**.

O Hub atual depende de MelonLoader e Unity IMGUI para desktop. Ele não pode ser instalado no Android como se fosse um APK, e a DLL desktop não é compatível por simples recompilação.

A avaliação de evidências, limitações e critérios para avançar está em [COMPATIBILITY.md](COMPATIBILITY.md). O resumo atual é que Android ARM64 ainda não está validado como plataforma para este projeto.

## Protótipo visual NEXUS

Foi adicionado um protótipo responsivo independente em [prototype/index.html](prototype/index.html). Ele pode ser aberto no navegador do Android e demonstra o layout NEXUS v2.5.0, com controles locais simulados.

O protótipo não solicita permissões especiais, não detecta o jogo, não lê memória ou saves, não altera arquivos do Idle Slayer e não aplica multiplicadores. É uma interface demonstrativa, não um APK nem um mod funcional.

## Diagnóstico opcional pelo Termux

O script `termux-diagnostics.sh` coleta somente informações gerais do ambiente: versão/API do Android, ABI, arquitetura e presença de ferramentas. Ele não instala pacotes, não acessa os arquivos do jogo e não altera configurações.

Para executá-lo sem clonar o repositório, no Termux:

```sh
pkg install curl
curl -fsSLo termux-diagnostics.sh https://raw.githubusercontent.com/paixaomarcelo818-stack/SlayerPointsObserver/feat/platform-neutral-architecture/platforms/android/termux-diagnostics.sh
bash termux-diagnostics.sh
```

A instalação do `curl` é opcional: se já estiver disponível, pule o primeiro comando. Leia a saída antes de compartilhar e remova qualquer informação que não queira divulgar. Não envie saves, arquivos privados, tokens ou identificadores do aparelho.

## Próximas etapas

1. confirmar a versão e arquitetura do Idle Slayer instalada;
2. verificar documentação pública de suporte Android ARM64 do ecossistema de modding;
3. evoluir a interface Android independente, sem integração com o jogo;
4. manter integração de gameplay desativada até existir um caminho compatível e testado.

Enquanto isso, o núcleo independente continua reutilizável. Não há APK nesta etapa e nenhum multiplicador altera os ganhos reais no Android.

## Aplicativo Android de demonstração

O projeto Android nativo fica em [app/](app/). Ele empacota a interface local em um WebView e não solicita permissões de jogo, rede, armazenamento ou sobreposição. A tela é independente e seus controles são somente demonstrativos.

O workflow [Android NEXUS Prototype](../../.github/workflows/android-prototype.yml) compila um APK de depuração no GitHub Actions. Quando a execução terminar, o arquivo `nexus-slayer-control-center-debug` ficará disponível em **Actions → execução do workflow → Artifacts**. O artefato é temporário e não é uma versão assinada para distribuição.

Para compilar manualmente em um ambiente com Android SDK instalado, use Gradle 8.9 e Java 17:

```sh
gradle -p platforms/android/app assembleDebug
```

O APK de depuração será gerado em `platforms/android/app/build/outputs/apk/debug/app-debug.apk`. A compilação não valida integração com o Idle Slayer.
