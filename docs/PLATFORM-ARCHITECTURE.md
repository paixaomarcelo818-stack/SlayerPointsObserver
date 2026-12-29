# Arquitetura multiplataforma

## Objetivo

Compartilhar regras, validação e formato de configuração entre plataformas sem tratar um plugin desktop como se fosse um aplicativo Android. O núcleo não deve depender de Unity, MelonLoader, Android SDK, Windows ou APIs específicas de sistema.

## Camadas

```text
projects/
  IdleSlayerModMenuCore/       # regras puras, compartilhadas
  IdleSlayerModMenuHub/        # adaptador desktop MelonLoader/Unity (net6.0)
platforms/
  android/                     # aplicativo/adaptador Android independente
  windows/                     # integração desktop
  linux/                       # integração desktop, sujeita ao loader/runtime
```

Fluxo de dependências:

- O núcleo compartilhado não referencia assemblies do jogo nem frameworks de interface.
- Cada plataforma implementa sua própria interface, armazenamento e integração com o jogo.
- A integração com ganhos reais fica isolada atrás de um adaptador específico da versão do jogo.
- A UI apenas altera preferências e chama serviços; não deve conter lógica de cálculo.
- Configuração deve ser versionada, validada e migrável. Dados desconhecidos devem ser preservados quando possível.

## Estado real por alvo

| Alvo | Situação | O que falta |
|---|---|---|
| Windows x64 | Protótipo MelonLoader | Build contra DLLs reais, teste de carregamento e teste de UI |
| Linux | Não validado | Confirmar runtime do jogo, loader e assemblies; build e teste no ambiente |
| Android ARM64 | Não implementado | Escolher uma integração Android compatível e independente; validar SDK, arquitetura e versão do jogo |
| Android x86/x64 | Não suportado pelo loader atual documentado | Não reutilizar a DLL desktop |

A CI atual compila o Hub contra um shim. Isso verifica sintaxe e ligações contra a API simulada, não comprova funcionamento real em nenhuma plataforma.

## Contratos para integração

Uma implementação futura deve fornecer serviços separados para:

1. carregar/salvar preferências;
2. apresentar controles de toque ou mouse;
3. consultar capacidades e versão do jogo;
4. aplicar modificações somente quando a API exata estiver confirmada;
5. desligar a integração com segurança se a versão não for reconhecida.

Não implementar chamadas por reflexão ou patches Harmony baseados apenas em nomes presumidos. Cada integração deve ter testes para assinatura, faixa numérica, overflow, ativação/desativação e falha segura.

## Android

O projeto Android deve ser um aplicativo/adapter independente, não uma DLL MelonLoader renomeada. O Android ARM64 exige um mecanismo de integração próprio compatível com a versão instalada do Idle Slayer. Até esse mecanismo ser identificado e testado, a interface Android pode ser desenvolvida como protótipo isolado, mas não pode alegar que altera o jogo.

## Critérios para declarar suporte

Um alvo só pode ser marcado como suportado depois de:

- compilar com dependências reais daquele alvo;
- iniciar no dispositivo/ambiente real;
- demonstrar interface e persistência;
- confirmar integração com a versão exata do jogo;
- passar testes funcionais e de regressão;
- documentar limitações e procedimento de desativação.

Nenhum desses critérios é substituído por um build de shim ou por testes do núcleo compartilhado.

## Contrato compartilhado já implementado

`projects/IdleSlayerModMenuCore/PlatformContracts.cs` contém os tipos independentes de plataforma:

- `PlatformTarget` identifica Windows x64, Linux x64 e Android ARM64.
- `PlatformCapabilities` descreve o ambiente, versão do jogo e estado de integração.
- `ModMenuSettings` representa preferências portáveis, com versão de esquema e normalização 2x–200x.
- `IPlatformAdapter` define a fronteira para capacidades e persistência de cada adaptador.
- `ISettingsStore`, `FileSettingsStore`, `SettingsXmlCodec` e `SettingsRepository` fornecem persistência XML versionada e independente de UI. O caminho do arquivo é responsabilidade do adaptador.
- O Hub implementa `IPlatformAdapter` e mapeia o contrato para as preferências já gerenciadas pelo MelonLoader. O adaptador identifica Windows/Linux x64 quando executado nesses ambientes, mas mantém o estado `DetectionOnly`.

O repositório recupera valores padrão quando o arquivo está ausente ou inválido e informa o motivo por `LastLoadError`; falhas de gravação são propagadas. A gravação em arquivo usa um temporário e substituição do arquivo anterior. Isso não adiciona dependência externa ao Core.

O campo `CanModifyGame` só retorna verdadeiro quando o adaptador informa `Verified`. Isso é um contrato de segurança, não uma prova automática: somente uma implementação testada no jogo real deve usar esse estado. Nenhuma integração de gameplay Android/Windows/Linux foi declarada pronta por esta alteração.


## Compatibilidade por versão do jogo

`projects/IdleSlayerModMenuCore/GameVersionCompatibility.cs` fornece um serviço independente de plataforma e um manifesto explícito. O manifesto inicial registra Idle Slayer 7.4.4 como `KnownTargetUnverified`, porque esse número foi informado como versão-alvo, mas as assemblies correspondentes e a execução real ainda não foram inspecionadas.

Cada adaptador deve fornecer a versão por `IGameVersionProvider`. O Hub ainda não possui um provedor conectado à instalação real; portanto, o estado de execução permanece `NotDetected`. Versões desconhecidas ou malformadas não são aceitas automaticamente. Uma entrada só pode receber `Verified` após validação documentada com assemblies reais e testes no jogo.

`PlatformCapabilities.CanModifyGame` exige tanto `GameIntegrationStatus.Verified` quanto `GameVersionCompatibilityStatus.Verified`. A compilação de CI, os testes do manifesto e a versão-alvo informada não substituem esse processo.

Esta verificação não é um atualizador: ela não consulta releases, não baixa DLLs/APKs e não substitui arquivos. A atualização do próprio Mod Menu continua como trabalho separado.
