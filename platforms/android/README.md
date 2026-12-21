# Android ARM64 — trilha independente

Status: **planejamento técnico; não é um mod funcional**.

O Hub atual depende de MelonLoader e Unity IMGUI para desktop. Ele não pode ser instalado no Android como se fosse um APK, e a DLL desktop não é compatível por simples recompilação.

Antes de implementar:

1. confirmar a versão e arquitetura do Idle Slayer instalada;
2. identificar um mecanismo Android de extensão/modificação compatível e permitido;
3. confirmar se esse mecanismo consegue integrar-se ao jogo sem alterar ou corromper o save;
4. escolher UI Android nativa e armazenamento isolado;
5. criar testes e build ARM64 específicos.

Enquanto isso, o núcleo independente continua reutilizável. Não há APK nesta etapa e nenhum multiplicador altera os ganhos reais no Android.
