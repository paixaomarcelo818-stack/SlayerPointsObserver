# IdleSlayerModMenuHub — protótipo experimental

**Versão-alvo para a próxima validação:** Idle Slayer **7.4.4**. O número da versão orienta a auditoria, mas não substitui a inspeção das DLLs correspondentes nem o teste real no jogo.

O menu permanece isolado do núcleo original do SlayerPointsObserver. A arquitetura separa regras numéricas puras da camada que depende de MelonLoader e Unity.

## Componentes

- `IdleSlayerModMenuHub/`: integração experimental com MelonLoader, preferências e interface Unity IMGUI/OnGUI.
- `IdleSlayerModMenuCore/`: biblioteca independente do jogo com regras de faixa e aplicação de multiplicadores.
- `tests/Core.Tests/`: runner sem dependência das DLLs privadas do jogo; cobre o Core original, as regras numéricas e o comportamento de gerenciadores do Hub com o shim de API.
- `tests/HubCompileStubs/`: API mínima de compilação usada somente pela CI para verificar o código C# do Hub sem redistribuir assemblies de terceiros.
- `.github/workflows/modmenu-static-check.yml`: CI para compilar os núcleos, executar os testes, compilar o Hub contra o shim e validar os scripts Bash/PowerShell, XML e arquivos obrigatórios.

## Regras numéricas

O intervalo permitido é inclusivo: **2x a 200x**.

- `Normalize(NaN)` retorna 2x.
- `Normalize(+Infinity)` retorna 200x; `Normalize(-Infinity)` retorna 2x.
- Valores finitos fora da faixa são limitados ao extremo correspondente.
- `IsValid` rejeita NaN, infinitos e valores fora da faixa.
- `Apply` retorna zero para bases não finitas, negativas ou zero.
- O cálculo usa intermediário `double` e satura overflow em `float.MaxValue`.

Essas regras protegem o núcleo matemático. Não significam que os ganhos do jogo estejam sendo alterados.

## Estado funcional

- Preferências via MelonPreferences: implementadas no código; `ConfigManager` implementa `IPlatformAdapter`, converte os valores para `ModMenuSettings` e mantém `DetectionOnly` para não alegar integração de gameplay.
- Persistência portátil no Core: `SettingsRepository` + `SettingsXmlCodec` + `FileSettingsStore`; cada adaptador independente pode fornecer um caminho e armazenamento próprios. O Hub continua usando MelonPreferences como armazenamento real.
- Controles de moedas e Slayer Points de 2x a 200x: interface e armazenamento de valores presentes.
- Salvar, minimizar, desativar multiplicadores e ativar/desativar registros de diagnóstico: controles presentes.
- Regras matemáticas, comportamento do Hub, diagnóstico, persistência e comparação de releases são cobertos pelo runner compartilhado de 77 testes.
- Callback `MelonMod.OnGUI()`: usado pelo protótipo para desenhar a interface IMGUI.
- **Instalação automática de atualizações: não implementada.** O menu agora oferece uma verificação manual da última release estável do GitHub. Compara tags de versão, informa se há atualização e permite abrir a página oficial da release; não baixa assets nem substitui arquivos. O repositório ainda não tem release estável publicada.
- **Multiplicadores que alteram ganhos reais: não implementados.** Os toggles não mudam os ganhos do jogo.
- Diagnóstico: a preferência `EnableDiagnostics` controla mensagens no log e evita a varredura de métodos na inicialização quando está desativada.
- Compatibilidade de versão: `GameVersionCompatibilityService` usa um manifesto de versões exatas. A versão-alvo 7.4.4 está como `KnownTargetUnverified`; versões desconhecidas, inválidas ou ausentes mantêm a integração desativada. O contrato `IGameVersionProvider` está pronto para um adaptador real, mas o Hub ainda não tem um provedor ligado às assemblies do jogo, então a versão aparece como não detectada na execução atual.
- A tela e o log exibem o estado da compatibilidade. `CanModifyGame` exige simultaneamente integração e versão em estado `Verified`; nenhum alvo está marcado assim por padrão.
- Descoberta de métodos: reflexão somente de leitura para diagnóstico. O relatório inclui DLL de origem, versão, assinatura completa, parâmetros, retorno e tipo estático/instância. Nenhum patch de gameplay está ativo.
- Integração com SaveManager: não implementada; o protótipo não deve escrever no save.

## Validação automatizada

O runner `tests/Core.Tests/Core.Tests.csproj` contém **77 casos** no total, cobrindo o Core original, regras numéricas, comportamento do Hub, diagnóstico de métodos candidatos, persistência XML/arquivo, contrato do adaptador e comparação de versões de releases. O projeto de testes referencia `src/Core`, `IdleSlayerModMenuCore` e o Hub compilado com o shim local.

A CI também compila e testa o Hub contra `tests/HubCompileStubs/ApiStubs.cs`. O shim permite verificar as ligações internas, estados dos gerenciadores e comportamento das preferências sem distribuir DLLs privadas. **Ele não é o MelonLoader real e não substitui uma compilação contra as DLLs instaladas.**

Últimas execuções confirmadas da etapa anterior (71 testes); a validação da verificação de releases (77 testes) está em andamento:
- **Mod Menu Validation** — [run 50898591362](https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/actions/runs/50898591362): etapa anterior passou com builds com `--warnaserror`, compilação do Hub contra o shim e validação estrutural.
- **Testes do projeto** — [run 50898591411](https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/actions/runs/50898591411): etapa anterior passou com 71 testes.

## Executar os testes localmente

Com o .NET SDK 8, execute o build do runner indicando o shim para o Hub e depois rode os testes:

```bash
dotnet build tests/Core.Tests/Core.Tests.csproj --configuration Release --warnaserror -p:UseHubCompileStubs=true
dotnet run --no-build --project tests/Core.Tests/Core.Tests.csproj --configuration Release
```

Esse fluxo não precisa das DLLs privadas do jogo. Ele testa o Core e os gerenciadores do Hub contra o shim local; não comprova compatibilidade com o MelonLoader instalado.

Os workflows usam `actions/checkout@v7` e `actions/setup-dotnet@v6`, permissões mínimas `contents: read`, limites de tempo por job e execução de testes também em pull requests. A CI não executa o jogo nem testa a renderização real do menu.

## Compilação do Hub na instalação real

O Hub direciona para `net6.0` e referencia o Core do mod menu, que direciona para `netstandard2.0`. O caminho da instalação não fica fixado no projeto. Configure `IDLESLAYER_PATH` ou passe a propriedade MSBuild `IdleSlayerPath`.

O build local referencia o loader, a dependência HarmonyX distribuída com ele e os módulos Unity usados pela interface:
- `MelonLoader/net6/MelonLoader.dll`
- `MelonLoader/net6/0Harmony.dll`
- `MelonLoader/Il2CppAssemblies/UnityEngine.CoreModule.dll`
- `MelonLoader/Il2CppAssemblies/UnityEngine.IMGUIModule.dll`

Scripts auxiliares que verificam esses arquivos antes de chamar o build:

PowerShell:

```powershell
.\scripts\build-idle-slayer-modmenu.ps1 -GamePath "C:\caminho\para\Idle Slayer"
```

Bash:

```bash
IDLESLAYER_PATH="/caminho/para/Idle Slayer" bash scripts/build-idle-slayer-modmenu.sh
```

Também é possível executar:

```bash
dotnet build projects/IdleSlayerModMenuHub/IdleSlayerModMenu.csproj -c Release -p:IdleSlayerPath="CAMINHO"
```

O MelonLoader precisa ter sido executado ao menos uma vez para gerar as assemblies IL2CPP. Não copie DLLs proprietárias do jogo para o repositório. A CI pública não possui essas assemblies e não valida a compilação integrada.

## Limitações e próximos passos

1. Compilar com as assemblies da instalação-alvo e corrigir eventuais incompatibilidades de API.
2. Testar carregamento e interface dentro do jogo, sem tocar no save.
3. Inspecionar as assemblies da versão exata antes de considerar qualquer API de ganho. Não adicionar patches Harmony especulativos.
4. Tratar Android como alvo separado. A matriz oficial do MelonLoader consultada marca Android ARM64 como WIP e Android x86/x64 como não compatíveis. A DLL de desktop não deve ser considerada compatível com Android sem loader, assemblies e testes específicos. Veja https://github.com/LavaGang/MelonLoader/.

A referência de desenvolvimento do MelonLoader descreve `OnGUI` como callback de eventos IMGUI e orienta a referenciar manualmente as assemblies do jogo e do Unity: https://github.com/LavaGang/MelonWiki/blob/master/docs/modders/quickstart.md.

Não considerar o protótipo pronto para uso no jogo até passar por build integrado e testes no ambiente-alvo.
