# IdleSlayerModMenuHub — integração experimental

Este diretório mantém o protótipo do menu separado do projeto SlayerPointsObserver.

## Estado real

- Estrutura e configuração: protótipo.
- Interface OnGUI: protótipo; a ligação do botão do ModHelper precisa ser confirmada na versão instalada do Core.
- Multiplicador de moedas: **desativado por padrão**. Só deve ser habilitado depois de confirmar a assinatura e o significado dos parâmetros do método de ganho no dump da versão instalada.
- Slayer Points: **não implementado**. Não há evidência suficiente para escrever em campos presumidos.
- SaveManager: backup ainda não integrado; não modifica saves do jogo.

## Requisitos a confirmar

- Versão exata do Idle Slayer e arquitetura IL2CPP.
- Versão instalada do MelonLoader.
- Assemblies reais do jogo e do Idle Slayer Mods Core.
- Assinaturas reais dos métodos de moedas e Slayer Points.

## Segurança

Faça testes somente em uma cópia/backup do save. Este protótipo não deve ser tratado como funcional no jogo até passar por compilação e teste de integração.

## Compilação

O projeto depende dos assemblies locais do jogo. Configure `IdleSlayerPath` para a instalação que contém `MelonLoader/Il2CppAssemblies`. As referências e versões do pacote devem ser ajustadas à instalação real; não há garantia de compatibilidade apenas pelo número de versão declarado.
