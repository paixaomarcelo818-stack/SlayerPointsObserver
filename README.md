# SlayerPointsObserver

**Versão-alvo informada para a integração experimental:** Idle Slayer **7.4.5** (Android versionCode **896**, identificador provisório a confirmar no pacote instalado). A versão 7.4.5 está no manifesto como **alvo não verificado**; ainda é necessário confirmar as assemblies dessa instalação antes de implementar ou declarar compatibilidade com APIs de gameplay.

Projeto experimental de diagnóstico e observação para Idle Slayer. O repositório mantém o núcleo de diagnóstico separado do protótipo experimental de menu.

## Estrutura

- `src/Core/`: núcleo independente de diagnóstico.
- `tests/Core.Tests/`: runner de testes sem dependência das DLLs privadas do jogo.
- `tests/HubCompileStubs/`: shim mínimo de API usado para compilar o código do Hub na CI sem redistribuir assemblies do jogo.
- `projects/IdleSlayerModMenuCore/`: regras numéricas, contratos de plataforma e persistência XML independente de framework para o protótipo do menu.
- `projects/IdleSlayerModMenuHub/`: protótipo de interface Unity IMGUI/MelonLoader, preferências e integração ainda não validada.
- `scripts/`: verificadores e atalhos para o build local do Hub.
- `.github/workflows/`: automações de build, testes e validação estrutural. As actions usam versões atuais, permissões mínimas de leitura e limites de tempo por job.

## Estado atual

- Core original e Core do protótipo: compilação automatizada confirmada.
- Runner de testes: 77 verificações; a execução mais recente da CI no commit integrado do PR #11 terminou com sucesso. Os workflows rodam também em pull requests.
- Hub: o código é compilado na CI contra um shim de API e tem scripts de build para a instalação local. A compilação contra as assemblies reais do jogo ainda está pendente.
- Persistência compartilhada: contrato `ISettingsStore`, armazenamento de arquivo XML, codec versionado e repositório com recuperação para padrões em arquivo ausente/corrompido; o Hub liga o contrato às preferências do MelonLoader.
- Multiplicadores de 2x a 200x: regras matemáticas, preferências e validação implementadas, mas **não alteram os ganhos reais do jogo**.
- Verificação de atualizações: botão manual consulta a última release estável do GitHub, compara versões e oferece abrir a página da release. Não baixa nem instala arquivos; ainda não existe release estável publicada.
- Diagnóstico: preferência de log implementada e testada; a varredura reflexiva inicial é ignorada quando a opção está desativada. Os candidatos agora são reportados com DLL de origem, versão, assinatura, parâmetros, retorno e tipo estático/instância.
- Compatibilidade por versão: serviço local com manifesto explícito. Idle Slayer **7.4.5** consta somente como **alvo não verificado**; o versionCode 896 é uma referência provisória de tracker externo. A execução real ainda não possui um provedor de versão conectado às assemblies do jogo.
- Android: existe um protótipo independente em `platforms/android/`, empacotado como aplicativo WebView e compilado pela CI. Ele consulta somente metadados públicos do pacote `com.pabloleban.IdleSlayer`; não injeta código, não lê dados internos e não modifica a jogabilidade. O teste de build na CI não substitui a instalação e validação em aparelho.

**Importante:** a compilação com shim detecta erros de C# e inconsistências com a superfície mínima de API modelada. Ela não certifica as APIs binárias reais do MelonLoader nem a execução no jogo. Na integração do PR #11, os quatro checks do commit final passaram, incluindo testes, validação estrutural, compilação do Core/Hub com shim e build do APK Android. Isso não comprova execução no aparelho nem compatibilidade de gameplay.

## Arquitetura multiplataforma

A arquitetura compartilhada, persistência de configurações e o estado das plataformas estão documentados em [docs/PLATFORM-ARCHITECTURE.md](docs/PLATFORM-ARCHITECTURE.md). Os adaptadores têm diretórios separados em `platforms/`; o núcleo permanece independente de plataforma. **Isso é uma base arquitetural, não suporte funcional já concluído**: o aplicativo Android atual é um companion WebView sem integração de gameplay; Linux não foi validado e Windows aguarda teste contra assemblies reais.

## Build e testes independentes

Requer .NET SDK 8:

```bash
dotnet build src/Core/Core.csproj -c Release --warnaserror
dotnet build projects/IdleSlayerModMenuCore/IdleSlayerModMenuCore.csproj -c Release --warnaserror
dotnet build tests/Core.Tests/Core.Tests.csproj -c Release --warnaserror -p:UseHubCompileStubs=true
dotnet run --no-build --project tests/Core.Tests/Core.Tests.csproj -c Release
```

## Compilação do Hub na instalação local

O Hub direciona para `net6.0`. Configure `IDLESLAYER_PATH` para a instalação do jogo, que deve conter as assemblies usadas pelo protótipo, e execute o helper correspondente.

PowerShell:

```powershell
.\scripts\build-idle-slayer-modmenu.ps1 -GamePath "C:\caminho\para\Idle Slayer"
```

Bash:

```bash
IDLESLAYER_PATH="/caminho/para/Idle Slayer" bash scripts/build-idle-slayer-modmenu.sh
```

O build local requer:
- `MelonLoader/net6/MelonLoader.dll`
- `MelonLoader/net6/0Harmony.dll` (dependência do MelonLoader)
- `MelonLoader/Il2CppAssemblies/UnityEngine.CoreModule.dll`
- `MelonLoader/Il2CppAssemblies/UnityEngine.IMGUIModule.dll`

Não adicione DLLs proprietárias do jogo ao repositório. O loader deve ter sido executado ao menos uma vez para gerar as assemblies IL2CPP.

## Documentação e acompanhamento

- [README do protótipo Hub](projects/IdleSlayerModMenuHub/README.md)
- [Auditoria de integração](projects/IdleSlayerModMenuHub/INTEGRATION-AUDIT.md)
- [Avaliação de compatibilidade Android](platforms/android/COMPATIBILITY.md)
- [Pull request #7 — arquitetura multiplataforma e persistência](https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/pull/7)

O protótipo não deve ser considerado pronto para uso no jogo até passar por compilação integrada e testes no ambiente-alvo. Nenhum patch de ganho presumido nem alteração de save está ativo.
