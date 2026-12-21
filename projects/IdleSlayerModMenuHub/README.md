# IdleSlayerModMenuHub — protótipo experimental

O menu permanece isolado do núcleo original do SlayerPointsObserver. A arquitetura agora separa as regras puras de configuração da camada que depende de MelonLoader e Unity.

## Componentes

- `IdleSlayerModMenuHub/`: integração experimental com MelonLoader, preferências e interface Unity OnGUI.
- `IdleSlayerModMenuCore/`: biblioteca independente do jogo com as regras de validação dos multiplicadores.
- `tests/IdleSlayerModMenuCore.Tests/`: testes automatizados sem dependência das DLLs privadas do jogo.
- `.github/workflows/modmenu-static-check.yml`: CI para compilar o núcleo independente, executar os testes e validar a estrutura do projeto.

## Estado funcional

- Preferências persistentes via MelonPreferences: implementadas, ainda sem validação na instalação real.
- Controles de moedas e Slayer Points entre 2x e 200x: interface e armazenamento de valores implementados.
- Salvar, minimizar e desativar todas as opções: controles implementados.
- Regras puras de faixa: implementadas e cobertas por testes automatizados.
- Multiplicadores que alteram ganhos reais: **não implementados**. Marcar os controles não muda os ganhos do jogo.
- Descoberta de métodos: somente reflexão de leitura para diagnóstico. Nenhum patch de gameplay está ativo.
- Integração com SaveManager: não implementada; o protótipo não deve escrever no save.

## Limites de compatibilidade

A CI consegue compilar e testar o núcleo independente, mas não consegue compilar a DLL final do mod sem as assemblies da instalação real. A integração MelonLoader/Unity e o desenho OnGUI ainda precisam ser verificados no alvo.

O projeto de mod usa referências locais configuradas por `IdleSlayerPath`. É necessário confirmar a versão instalada do Idle Slayer, a versão do MelonLoader, a arquitetura IL2CPP e as assemblies disponíveis. Uma DLL para PC/MelonLoader não se torna automaticamente compatível com Android.

## Próximas etapas técnicas

1. Confirmar a execução da CI do núcleo independente.
2. Obter um ambiente de teste legítimo com as assemblies correspondentes à instalação.
3. Validar inicialização e interface sem tocar no save.
4. Somente depois de conhecer as APIs reais, avaliar uma integração de gameplay documentada e reversível.

Não considerar o protótipo pronto para uso no jogo até passar por compilação e teste de integração no ambiente-alvo.
