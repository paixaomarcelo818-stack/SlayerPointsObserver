# SlayerPointsObserver

Projeto experimental de diagnóstico e observação para Idle Slayer. O repositório mantém o núcleo de diagnóstico separado do protótipo experimental de menu.

## Estrutura

- `src/Core/`: núcleo independente de diagnóstico.
- `tests/Core.Tests/`: runner de testes sem dependência das DLLs privadas do jogo.
- `projects/IdleSlayerModMenuCore/`: regras numéricas independentes para o protótipo do menu.
- `projects/IdleSlayerModMenuHub/`: protótipo de interface Unity IMGUI/MelonLoader, preferências e integração ainda não validada.
- `.github/workflows/`: automações de build, testes e validação estática.

## Estado atual

- Core original e Core do protótipo: compilação automatizada confirmada.
- Runner de testes: 39 verificações, com execuções recentes do GitHub Actions concluídas com sucesso.
- Hub: estrutura de projeto e interface prototipada; build final contra as assemblies do jogo ainda não foi confirmado.
- Multiplicadores de 2x a 200x: regras matemáticas e preferências implementadas, mas **não alteram os ganhos reais do jogo**.
- Android: compatibilidade não confirmada.

## Build e testes independentes

Requer .NET 8 SDK:

```bash
dotnet build src/Core/Core.csproj -c Release
dotnet build projects/IdleSlayerModMenuCore/IdleSlayerModMenuCore.csproj -c Release
dotnet run --project tests/Core.Tests/Core.Tests.csproj -c Release
```

## Build do protótipo Hub

A compilação do Hub exige uma instalação de referência do Idle Slayer com as assemblies correspondentes do MelonLoader, Unity e IL2CPP. Configure `IDLESLAYER_PATH` para o diretório dessa instalação e execute:

```bash
dotnet build projects/IdleSlayerModMenuHub/IdleSlayerModMenu.csproj -c Release
```

Não adicione DLLs proprietárias do jogo ao repositório. A CI pública não possui essas dependências e não compila o Hub integrado.

## Documentação e acompanhamento

- [README do protótipo Hub](projects/IdleSlayerModMenuHub/README.md)
- [Auditoria de integração](projects/IdleSlayerModMenuHub/INTEGRATION-AUDIT.md)
- [Pull request #6 — build configuration e testes](https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/pull/6)

O protótipo não deve ser considerado pronto para uso no jogo até passar por compilação integrada e testes no ambiente-alvo. Nenhum patch de ganho presumido nem alteração de save está ativo.
