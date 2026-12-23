# Auditoria de integração — Idle Slayer Mod Menu Hub

Data da revisão: 2026-12-21  
Branch: `feat/platform-neutral-architecture`  
Pull request: https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/pull/7

**Versão-alvo informada:** Idle Slayer **7.4.4**. Essa versão foi declarada pelo usuário; a compatibilidade binária ainda depende de conferir as assemblies geradas por essa instalação.

## 1. Interface e API MelonLoader

**Estado no código:** o menu usa `MelonMod.OnGUI()` e Unity IMGUI. A referência oficial do MelonLoader descreve `OnGUI` como callback executado a cada evento IMGUI e recomenda usá-lo para desenhar elementos IMGUI.

**Validação automatizada adicionada:** a CI compila o código do Hub contra um shim local reduzido em `tests/HubCompileStubs/`. Esse build encontra erros de sintaxe, referências internas ausentes e inconsistências com a superfície de API mínima modelada no shim.

**Limite importante:** o shim não é o binário real do MelonLoader nem as assemblies Unity do Idle Slayer. Não prova compatibilidade binária, carregamento do mod, renderização ou comportamento em jogo.

**Próximo requisito:** compilar contra a instalação-alvo e fazer teste visual controlado, sem alterar dados de progresso.

## 2. Referências do Hub

A revisão removeu o pacote NuGet HarmonyX e as referências antecipadas a assemblies de jogo/Il2CppInterop. O projeto referencia o `0Harmony.dll` da instalação por ser dependência pública usada pelo próprio MelonLoader, além dos módulos Unity usados pela interface:
- `MelonLoader/net6/MelonLoader.dll`
- `MelonLoader/net6/0Harmony.dll` (dependência do loader)
- `MelonLoader/Il2CppAssemblies/UnityEngine.CoreModule.dll`
- `MelonLoader/Il2CppAssemblies/UnityEngine.IMGUIModule.dll`

As referências ao Core independente são mantidas. Se uma futura integração de gameplay passar a utilizar classes do jogo ou Harmony, as referências específicas devem ser adicionadas quando houver código e API comprovados, não antecipadamente.

A documentação oficial do MelonLoader orienta que as assemblies de IL2CPP e Unity sejam referenciadas a partir da pasta gerada pelo loader, após uma primeira execução do jogo com MelonLoader.

## 3. Multiplicadores

O núcleo independente limita valores ao intervalo inclusivo de 2x a 200x e trata NaN, infinitos, entradas inválidas e overflow.

**Limitação funcional:** toggles e sliders atualizam preferências e estado da interface. Eles ainda não alteram os ganhos reais de moedas ou Slayer Points. A preferência `EnableDiagnostics` agora controla os registros e pula a varredura reflexiva de métodos quando desativada.

**Bloqueio técnico:** não há assemblies da instalação-alvo para confirmar nomes, assinaturas, parâmetros e ciclo de vida de uma API real de ganho. A descoberta de métodos por reflexão é somente diagnóstica e não prova que um método seja seguro para interceptar. O relatório atualizado inclui a DLL de origem, sua versão, localização e a assinatura completa de cada método candidato, incluindo parâmetros, retorno e se é estático ou de instância; isso facilita uma análise posterior da instalação exata.

**Decisão:** não instalar patches Harmony presumidos, não escrever em campos desconhecidos e não modificar saves. A integração real só deve ser feita após inspeção das assemblies exatas e testes reversíveis.

## 4. Android

O protótipo Hub atual é um mod MelonLoader direcionado a `net6.0` e ainda não foi compilado nem executado em Android. Na matriz oficial consultada nesta revisão, o MelonLoader lista Android ARM64 como **WIP (trabalho em andamento)** e Android x86/x64 como não compatível. Isso não confirma que a versão Android do Idle Slayer possa carregar este mod. A documentação de criação de mods do Idle Slayer descreve um fluxo baseado em .NET 6, instalação do jogo e MelonLoader ou Mod Manager, sem comprovar suporte Android.

**Decisão:** não declarar a DLL deste Hub compatível com Android. Um alvo Android exige um loader Android funcional para esta versão do jogo, assemblies correspondentes e testes reais de carregamento/interface. Referências: https://github.com/LavaGang/MelonLoader/ e https://idleslayermoddinghub.co.uk/creating-mods.

## 5. CI confirmada

As execuções mais recentes terminaram com sucesso: [Mod Menu Validation — run 50896659041](https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/actions/runs/50896659041) e [Testes do projeto — run 50896659165](https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/actions/runs/50896659165).

A suíte de testes contém 63 verificações. Na execução confirmada, todas as 63 passaram; os builds do Core, runner e Hub por shim terminaram com zero avisos e zero erros.

**Escopo da CI atual:**
- compila os Core independentes;
- executa os 63 testes do runner compartilhado, incluindo verificações do comportamento do Hub, persistência e diagnóstico de métodos candidatos;
- compila o código do Hub contra o shim local;
- valida a sintaxe dos scripts Bash e PowerShell, os arquivos obrigatórios e o XML do projeto;
- usa `actions/checkout@v7` e `actions/setup-dotnet@v6`;
- usa permissões mínimas `contents: read`, limites de tempo por job e falha de build quando há avisos (`--warnaserror`);
- executa o workflow de testes em `push` e `pull_request`.

**Fora do escopo da CI:** compilar contra as DLLs privadas da instalação do jogo, carregar o mod, testar a interface real, testar a API de ganho ou certificar Android. A compilação do Hub na CI continua usando um shim local.

## 6. Próximas etapas objetivas

1. Obter ambiente de teste com as assemblies correspondentes à instalação, sem adicioná-las ao repositório.
2. Executar o script local com `IDLESLAYER_PATH` configurado.
3. Corrigir eventuais diferenças de API observadas no build real.
4. Testar carregamento e interface dentro do jogo, sem tocar no save.
5. Só então investigar uma API de ganho e avaliar integração reversível com testes próprios.
6. Tratar Android como trilha de compatibilidade separada.

## Fontes técnicas

- MelonLoader Quick Start: https://github.com/LavaGang/MelonWiki/blob/master/docs/modders/quickstart.md
- MelonLoader source — MelonBase callbacks/logger: https://github.com/LavaGang/MelonLoader/blob/master/MelonLoader/Melons/MelonBase.cs
- MelonLoader current platform support: https://github.com/LavaGang/MelonLoader

## Conclusão

A CI verifica o Core, os testes, a estrutura e uma compilação do Hub com API shim. O Hub ainda não foi compilado contra os binários reais da instalação. Os controles 2x–200x continuam sendo preferências e UI, não modificadores de ganho. O funcionamento dentro do jogo e a compatibilidade Android permanecem sem comprovação.
