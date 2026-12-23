# Android ARM64 — trilha independente

Status: **planejamento técnico; não é um mod funcional**.

O Hub atual depende de MelonLoader e Unity IMGUI para desktop. Ele não pode ser instalado no Android como se fosse um APK, e a DLL desktop não é compatível por simples recompilação.

A avaliação de evidências, limitações e critérios para avançar está em [COMPATIBILITY.md](COMPATIBILITY.md). O resumo atual é que Android ARM64 ainda não está validado como plataforma para este projeto.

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
3. desenhar uma interface Android independente, sem integração com o jogo;
4. manter integração de gameplay desativada até existir um caminho compatível e testado.

Enquanto isso, o núcleo independente continua reutilizável. Não há APK nesta etapa e nenhum multiplicador altera os ganhos reais no Android.
