# Android ARM64 — trilha independente

Status: **planejamento técnico; não é um mod funcional**.

O Hub atual depende de MelonLoader e Unity IMGUI para desktop. Ele não pode ser instalado no Android como se fosse um APK, e a DLL desktop não é compatível por simples recompilação.

## Diagnóstico opcional pelo Termux

O script `termux-diagnostics.sh` coleta somente informações gerais do ambiente: versão/API do Android, ABI, arquitetura e presença de ferramentas. Ele não instala pacotes, não acessa os arquivos do jogo e não altera configurações.

Para executá-lo sem clonar o repositório, no Termux:

```sh
pkg install curl
curl -fsSLo termux-diagnostics.sh https://raw.githubusercontent.com/paixaomarcelo818-stack/SlayerPointsObserver/feat/platform-neutral-architecture/platforms/android/termux-diagnostics.sh
bash termux-diagnostics.sh
```

A instalação do `curl` é opcional: se já estiver disponível, pule o primeiro comando. Leia a saída antes de compartilhar e remova qualquer informação que não queira divulgar. Não envie saves, arquivos privados, tokens ou identificadores do aparelho.

## Antes de implementar integração Android

1. confirmar a versão e arquitetura do Idle Slayer instalada;
2. identificar um mecanismo Android de extensão/modificação compatível e permitido;
3. confirmar se esse mecanismo consegue integrar-se ao jogo sem alterar ou corromper o save;
4. escolher UI Android nativa e armazenamento isolado;
5. criar testes e build ARM64 específicos.

Enquanto isso, o núcleo independente continua reutilizável. Não há APK nesta etapa e nenhum multiplicador altera os ganhos reais no Android.
