# IdleSlayerModMenuHub — protótipo experimental

O menu permanece isolado do núcleo original do SlayerPointsObserver. A arquitetura separa regras numéricas puras da camada que depende de MelonLoader e Unity.

## Componentes

- `IdleSlayerModMenuHub/`: integração experimental com MelonLoader, preferências e interface Unity IMGUI/OnGUI.
- `IdleSlayerModMenuCore/`: biblioteca independente do jogo com regras de faixa e aplicação de multiplicadores.
- `tests/Core.Tests/`: runner sem dependência das DLLs privadas do jogo; cobre o Core original e as regras de multiplicadores.
- `.github/workflows/modmenu-static-check.yml`: CI para compilar o núcleo, executar testes e validar o contrato estático do projeto.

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

- Preferências via MelonPreferences: implementadas no código; validação na instalação real pendente.
- Controles de moedas e Slayer Points de 2x a 200x: interface e armazenamento de valores presentes.
- Salvar, minimizar e desativar opções: controles presentes.
- Regras matemáticas: implementadas e cobertas por 21 testes.
- Callback `MelonMod.OnGUI()`: usado pelo protótipo; renderização dentro do Idle Slayer ainda não comprovada.
- **Multiplicadores que alteram ganhos reais: não implementados.** Os toggles não mudam os ganhos do jogo.
- Descoberta de métodos: reflexão somente de leitura para diagnóstico. Nenhum patch de gameplay está ativo.
- Integração com SaveManager: não implementada; o protótipo não deve escrever no save.

## Validação automatizada

O runner `tests/Core.Tests/Core.Tests.csproj` contém **39 casos**: 18 casos existentes de `ObservationLog` e `DiagnosticReport`, mais 21 casos para `MultiplierRange`. O projeto de testes referencia `src/Core` e `IdleSlayerModMenuCore`.

Execuções confirmadas no commit anterior à atualização documental:
- **Mod Menu Validation**, run [50858994984](https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/actions/runs/50858994984): build do Core independente, testes e validação estrutural passaram.
- **Testes do projeto**, run [50858995168](https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/actions/runs/50858995168): build do Core original e testes passaram.

Depois da atualização da auditoria, novas execuções também terminaram com sucesso:
- **Mod Menu Validation**, run [50859450604](https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/actions/runs/50859450604).
- **Testes do projeto**, run [50859450930](https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/actions/runs/50859450930).

A CI não compila a DLL final do mod nem executa o jogo.

## Compilação do Hub

O Hub direciona para `net6.0` e referencia o Core do mod menu, que direciona para `netstandard2.0`. O caminho da instalação não fica fixado no projeto. Configure `IDLESLAYER_PATH` ou passe a propriedade MSBuild `IdleSlayerPath`.

Scripts auxiliares que verificam a presença das assemblies obrigatórias antes de chamar o build:

PowerShell:

```powershell
.\\scripts\\build-idle-slayer-modmenu.ps1 -GamePath "C:\\caminho\\para\\Idle Slayer"
```

Bash:

```bash
IDLESLAYER_PATH="/caminho/para/Idle Slayer" bash scripts/build-idle-slayer-modmenu.sh
```

Também é possível executar `dotnet build projects/IdleSlayerModMenuHub/IdleSlayerModMenu.csproj -c Release -p:IdleSlayerPath="CAMINHO"` diretamente.

A compilação exige as assemblies reais do MelonLoader, Unity e Idle Slayer nos caminhos esperados pelo projeto:
- `MelonLoader/net6/MelonLoader.dll`
- `MelonLoader/net6/Il2CppInterop.Runtime.dll`
- `MelonLoader/net6/Il2CppInterop.Common.dll`
- `MelonLoader/Il2CppAssemblies/Il2Cppmscorlib.dll`
- `MelonLoader/Il2CppAssemblies/Assembly-CSharp.dll`
- `MelonLoader/Il2CppAssemblies/UnityEngine.CoreModule.dll`
- `MelonLoader/Il2CppAssemblies/UnityEngine.IMGUIModule.dll`

Não copie DLLs proprietárias para o repositório. A CI pública não possui essas assemblies e não valida o build integrado.

## Limitações e próximos passos

1. Compilar com as assemblies da instalação-alvo e corrigir eventuais incompatibilidades de API.
2. Testar carregamento e interface dentro do jogo, sem tocar no save.
3. Inspecionar as assemblies da versão exata antes de considerar qualquer API de ganho. Não adicionar patches Harmony especulativos.
4. Tratar Android como alvo separado. A DLL de desktop não deve ser considerada compatível com Android sem loader, assemblies e testes específicos.

Não considerar o protótipo pronto para uso no jogo até passar por build integrado e testes no ambiente-alvo.
