# IdleSlayerModMenuHub — protótipo experimental

O menu permanece isolado do núcleo original do SlayerPointsObserver. A arquitetura separa as regras puras de configuração da camada que depende de MelonLoader e Unity.

## Componentes

- `IdleSlayerModMenuHub/`: integração experimental com MelonLoader, preferências e interface Unity IMGUI/OnGUI.
- `IdleSlayerModMenuCore/`: biblioteca independente do jogo com as regras de validação dos multiplicadores.
- `tests/IdleSlayerModMenuCore.Tests/`: testes automatizados sem dependência das DLLs privadas do jogo.
- `.github/workflows/modmenu-static-check.yml`: CI para compilar o núcleo independente, executar os testes e validar a estrutura do projeto.

## Estado funcional

- Preferências persistentes via MelonPreferences: implementadas, ainda sem validação na instalação real.
- Controles de moedas e Slayer Points entre 2x e 200x: interface e armazenamento de valores implementados.
- Salvar, minimizar e desativar todas as opções: controles implementados.
- Regras puras de faixa: implementadas e cobertas por testes automatizados.
- Callback `MelonMod.OnGUI()`: corresponde ao callback IMGUI documentado pelo MelonLoader; isso valida a escolha da API, não comprova a renderização no Idle Slayer.
- Multiplicadores que alteram ganhos reais: **não implementados**. Marcar os controles não muda os ganhos do jogo.
- Descoberta de métodos: somente reflexão de leitura para diagnóstico. Nenhum patch de gameplay está ativo.
- Integração com SaveManager: não implementada; o protótipo não deve escrever no save.

## Os três pontos ainda pendentes

### 1. Menu dentro do jogo

A estrutura usa o callback oficial `OnGUI()` e Unity IMGUI. Falta compilar a DLL final contra as assemblies exatas da instalação-alvo e verificar visualmente abertura, arraste, botões, escala e comportamento em diferentes resoluções. A CI atual não faz esse teste de integração.

### 2. Multiplicadores reais

Os controles apenas guardam preferências. Não existe método de ganho confirmado nem patch de gameplay. Para avançar com segurança, é necessário inspecionar as assemblies da versão exata do jogo e confirmar nomes, assinaturas, tipos e momento de chamada. Até lá, não adicionar Harmony patches especulativos nem editar o save.

### 3. Android

O projeto atual é uma integração MelonLoader/Unity configurada para assemblies locais de PC. A matriz oficial do MelonLoader lista Android ARM64 como trabalho em andamento; portanto, não se pode declarar compatibilidade com Android nem reutilizar automaticamente a DLL de PC. Uma versão Android exigiria uma trilha de integração própria e validação específica com o jogo e o loader compatíveis.

## Limites de compatibilidade

A CI consegue compilar e testar o núcleo independente, mas não compila a DLL final do mod sem as assemblies da instalação real. É necessário confirmar a versão instalada do Idle Slayer, a versão do MelonLoader, a arquitetura IL2CPP e as assemblies disponíveis.

## Próximas etapas técnicas

1. Obter um ambiente de teste legítimo com as assemblies correspondentes à instalação.
2. Compilar e validar inicialização e interface sem tocar no save.
3. Identificar APIs reais de ganho antes de avaliar qualquer integração de gameplay reversível.
4. Manter Android como alvo separado até existir suporte de loader e jogo comprovado.

Não considerar o protótipo pronto para uso no jogo até passar por compilação e teste de integração no ambiente-alvo.
