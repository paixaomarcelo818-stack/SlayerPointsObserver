# IdleSlayerModMenuHub — integração experimental

Este diretório mantém o protótipo do menu separado do projeto SlayerPointsObserver.

## Estado real

- Configuração persistente: implementada via MelonPreferences; ainda precisa de teste no ambiente-alvo.
- Interface: protótipo Unity OnGUI ligado ao ciclo de vida do MelonMod, com controles de 2x a 200x, salvar e minimizar. A compilação e exibição no jogo ainda não foram verificadas.
- Multiplicador de moedas: **não implementado**. O controle registra a preferência, mas não altera os ganhos.
- Slayer Points: **não implementado**. O controle registra a preferência, mas não altera os ganhos.
- Descoberta de métodos: somente reflexão de leitura para diagnóstico; nenhum patch de gameplay é aplicado.
- SaveManager: backup não integrado; o protótipo não modifica saves do jogo.

## Requisitos a confirmar

- Versão exata do Idle Slayer e arquitetura IL2CPP.
- Versão instalada do MelonLoader.
- Assemblies reais do jogo e APIs disponíveis para UnityEngine GUI.
- Assinaturas reais dos métodos de moedas e Slayer Points.

## Segurança e limitações

Faça testes somente em uma cópia/backup do save. Este protótipo não deve ser tratado como funcional no jogo até passar por compilação e teste de integração. Os rótulos dos controles indicam explicitamente que a aplicação dos multiplicadores está pendente.

## Compilação

O projeto depende dos assemblies locais do jogo. Configure `IdleSlayerPath` para a instalação que contém `MelonLoader/Il2CppAssemblies`. As referências e versões do pacote devem ser ajustadas à instalação real; não há garantia de compatibilidade apenas pelo número de versão declarado.
