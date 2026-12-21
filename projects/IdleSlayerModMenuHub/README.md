# IdleSlayerModMenuHub — protótipo experimental

O menu permanece isolado do núcleo original do SlayerPointsObserver. A arquitetura separa regras numéricas puras da camada que depende de MelonLoader e Unity.

## Componentes

- `IdleSlayerModMenuHub/`: integração experimental com MelonLoader, preferências e interface Unity IMGUI/OnGUI.
- `IdleSlayerModMenuCore/`: biblioteca independente do jogo com regras de faixa e aplicação de multiplicadores.
- `tests/IdleSlayerModMenuCore.Tests/`: testes automatizados sem dependência das DLLs privadas do jogo.
- `.github/workflows/modmenu-static-check.yml`: CI para compilar o núcleo, executar os testes e validar o contrato estático do projeto.

## Regras numéricas

O intervalo permitido para multiplicadores é inclusivo: **2x a 200x**.

- `Normalize(NaN)` retorna 2x.
- `Normalize(+Infinity)` retorna 200x; `Normalize(-Infinity)` retorna 2x.
- Valores finitos abaixo/acima da faixa são limitados ao respectivo extremo.
- `IsValid` rejeita NaN, infinitos e valores fora da faixa.
- `Apply` aceita apenas bases finitas e positivas; bases negativas, zero, NaN ou infinitas retornam zero.
- O cálculo de `Apply` usa `double` intermediário e satura o resultado em `float.MaxValue` para evitar propagação de infinito por overflow.

Essas são regras de proteção do núcleo matemático. Não significam que os ganhos do jogo estejam sendo alterados.

## Estado funcional

- Preferências persistentes via MelonPreferences: implementadas, ainda sem validação na instalação real.
- Controles de moedas e Slayer Points entre 2x e 200x: interface e armazenamento de valores implementados.
- Salvar, minimizar e desativar todas as opções: controles implementados.
- Regras puras de faixa/aplicação: implementadas e cobertas por testes automatizados.
- Callback `MelonMod.OnGUI()`: corresponde ao callback IMGUI documentado pelo MelonLoader; isso valida a escolha da API, não comprova a renderização no Idle Slayer.
- Multiplicadores que alteram ganhos reais: **não implementados**. Marcar os controles não muda os ganhos do jogo.
- Descoberta de métodos: somente reflexão de leitura para diagnóstico. Nenhum patch de gameplay está ativo.
- Integração com SaveManager: não implementada; o protótipo não deve escrever no save.

## Validação automatizada

O teste independente atual cobre 20 cenários, incluindo limites, NaN, infinitos, bases inválidas e overflow. O GitHub Actions executou com sucesso a compilação do núcleo e os testes na branch `fix/multiplier-numeric-robustness`. Isso não equivale a teste de integração dentro do jogo.

## Os três pontos ainda pendentes

### 1. Menu dentro do jogo

A estrutura usa o callback oficial `OnGUI()` e Unity IMGUI. Falta compilar a DLL final contra as assemblies exatas da instalação-alvo e verificar visualmente abertura, arraste, botões, escala e comportamento em diferentes resoluções. A CI atual não faz esse teste de integração.

### 2. Multiplicadores reais

Os controles apenas guardam preferências. Não existe método de ganho confirmado nem patch de gameplay. Para avançar, é necessário inspecionar as assemblies da versão exata do jogo e confirmar nomes, assinaturas, tipos e momento de chamada. Não adicionar patches Harmony especulativos nem editar o save.

### 3. Android

O projeto atual é uma integração MelonLoader/Unity configurada para assemblies locais de PC. A compatibilidade Android não está confirmada; não reutilizar automaticamente a DLL de PC em Android. Uma versão Android exigiria uma trilha de integração própria e validação específica com o jogo e o loader compatíveis.

## Limites de compatibilidade

A CI consegue compilar e testar o núcleo independente, mas não compila a DLL final do mod sem as assemblies da instalação real. É necessário confirmar a versão instalada do Idle Slayer, a versão do MelonLoader, a arquitetura IL2CPP e as assemblies disponíveis.

## Próximas etapas técnicas

1. Obter um ambiente de teste legítimo com as assemblies correspondentes à instalação.
2. Compilar e validar inicialização e interface sem tocar no save.
3. Identificar APIs reais de ganho antes de avaliar qualquer integração de gameplay reversível.
4. Manter Android como alvo separado até existir suporte de loader e jogo comprovado.

Não considerar o protótipo pronto para uso no jogo até passar por compilação e teste de integração no ambiente-alvo.
