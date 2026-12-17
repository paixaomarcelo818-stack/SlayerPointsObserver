# NEXUS — Slayer Points Observer

Aplicativo Android de demonstração para painel flutuante local, diagnóstico básico de permissões e consulta manual de atualizações publicadas no GitHub.

> **Escopo:** o NEXUS não altera dados, pontuação, memória ou funcionamento de jogos. Os botões de multiplicador são apenas demonstrações visuais locais.

## Estado do projeto

- Aplicativo Android nativo em Kotlin.
- Pacote: `com.slayerpointsobserver`.
- Versão atual do código: `0.1.0`.
- SDK mínimo: Android 8.0 (API 26).
- Compilação: Java 17 e Gradle 8.7.
- O workflow de CI executa os testes do Core (.NET 8) e compila um APK de depuração.

## Recursos

- Painel flutuante que o usuário inicia e encerra manualmente.
- Controles demonstrativos que alteram somente o estado visual da interface.
- Exibição do estado das permissões de sobreposição e notificações.
- Atalhos para as telas oficiais de configurações do Android.
- Consulta manual à API oficial de releases do GitHub.
- Abertura da página oficial da versão publicada; o aplicativo não instala atualizações silenciosamente.

## Permissões Android

| Permissão | Finalidade |
| --- | --- |
| `INTERNET` | Consultar a API pública de releases do GitHub. |
| `SYSTEM_ALERT_WINDOW` | Exibir o painel flutuante após autorização explícita do usuário nas configurações do Android. |
| `FOREGROUND_SERVICE` | Manter o serviço do painel enquanto estiver ativo. |
| `FOREGROUND_SERVICE_SPECIAL_USE` | Declarar o tipo especial do serviço em primeiro plano. |
| `POST_NOTIFICATIONS` | Exibir a notificação do serviço em versões compatíveis do Android. |

O aplicativo não deve solicitar permissões que não sejam necessárias à função descrita. O NEXUS não tenta contornar controles do Android; a concessão é feita pelo próprio sistema.

## Compilar e testar

### Requisitos

- JDK 17.
- Android SDK compatível com compileSdk 35.
- Gradle 8.7.
- .NET SDK 8 para os testes do Core.

### Android — APKs de validação

Na raiz do repositório:

```bash
gradle -p android assembleDebug
gradle -p android assembleRelease
```

Saídas esperadas:

```text
android/app/build/outputs/apk/debug/app-debug.apk
android/app/build/outputs/apk/release/app-release-unsigned.apk
```

O APK `release-unsigned` é apenas para validar a variante de lançamento e **não está assinado nem pronto para instalação/distribuição**. A assinatura final deve ser feita pelo responsável do projeto, em ambiente confiável, usando uma chave protegida que nunca seja enviada ao GitHub ou ao chat.

### Testes do Core

Na raiz do repositório:

```bash
dotnet run --project tests/Core.Tests/Core.Tests.csproj
```

O GitHub Actions executa essas duas verificações em pushes e pull requests.

## Segurança e distribuição

- Um resultado verde na CI confirma apenas os passos automatizados executados; não é uma certificação de segurança.
- APKs `debug` são para desenvolvimento e teste, não para distribuição pública.
- Antes de distribuir, gere uma variante `release`, proteja a chave de assinatura fora do repositório e teste a instalação em dispositivos reais.
- Nunca envie senhas, tokens, keystores ou chaves privadas para commits, issues ou mensagens.
- Faça revisão independente das permissões, dependências, tráfego de rede e comportamento do aplicativo antes de uma publicação.
- Não prometa ausência total de malware com base apenas em análise estática ou compilação.

## Atualizações

O verificador consulta somente a API oficial de releases deste repositório. Ele apresenta a página da publicação para o usuário; não baixa nem instala APK automaticamente. Instale somente versões que você consiga verificar e cuja origem seja confiável.

## Contribuição

Mantenha as alterações focadas no escopo de diagnóstico e demonstração. Mudanças de permissões devem incluir justificativa técnica, validação na CI e testes em versões Android compatíveis.
