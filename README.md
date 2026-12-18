# NEXUS — Slayer Points Observer

Aplicativo Android nativo para registrar manualmente leituras de pontos e calcular estatísticas locais.

> **Limite importante:** o NEXUS não lê nem modifica a memória, os arquivos, as recompensas ou a pontuação do Idle Slayer. Os valores são informados manualmente pelo usuário. Não há multiplicador de jogo neste aplicativo.

## Recursos implementados

- Painel flutuante iniciado e encerrado pelo usuário.
- Registro manual do total de pontos exibido no jogo.
- Histórico local de até 5.000 leituras.
- Cálculo de ganho observado, tempo entre leituras, média por hora, maior ganho entre leituras e reinicializações detectadas.
- Verificação do estado das permissões de sobreposição e notificações.
- Atalhos para as configurações oficiais do Android.
- Consulta manual da última release estável no GitHub.

## Limitações

- O aplicativo não se conecta ao processo do Idle Slayer.
- Não altera recompensas, almas, pontos, memória ou arquivos do jogo.
- Não oferece multiplicadores, cheats ou bypass.
- As estatísticas dependem de leituras digitadas pelo usuário e não são telemetria automática do jogo.
- A consulta de atualização abre a página da release; não instala APK automaticamente.

## Compilar

Requisitos: JDK 17, Android SDK compatível com compileSdk 35 e Gradle 8.7.

```bash
gradle -p android assembleDebug
gradle -p android assembleRelease
```

APK de depuração esperado: `android/app/build/outputs/apk/debug/app-debug.apk`.

O APK release gerado sem assinatura não está pronto para distribuição. A assinatura deve ser feita pelo responsável do projeto em ambiente confiável.

## Testes do Core

Com .NET SDK 8 instalado:

```bash
dotnet run --project tests/Core.Tests/Core.Tests.csproj
```

A CI verifica os testes do Core e a compilação Android. Uma CI verde não substitui testes em dispositivo físico.

## Segurança

O app solicita apenas permissões necessárias ao painel flutuante e à consulta de releases. O usuário concede permissões nas configurações do Android. Não coloque tokens, senhas ou chaves de assinatura no repositório.
