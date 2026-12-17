# Slayer Points Observer — protótipo Android

Este módulo cria um aplicativo Android independente com uma bolha flutuante e o painel NEXUS.

## Painel NEXUS

- Visual escuro com detalhes verde-água, cartões organizados e rolagem.
- Cabeçalho com identidade do app e status da sessão.
- Atalhos demonstrativos em grade.
- Seções separadas para monitoramento local, alertas técnicos e informações.
- Bolha flutuante para abrir e fechar o painel.

## Escopo e segurança

- Aplicativo independente do Idle Slayer.
- Solicita a permissão Android de exibição sobre outros apps.
- Os controles 2x, 5x, 80x, 100x, 200x e ALERTA são apenas estados visuais locais.
- **Nenhum controle altera pontos, memória, arquivos, compras, partidas ou dados do jogo.**
- O painel não acessa monitoramento interno, ferramentas administrativas privadas ou dados de outros jogadores.
- Alertas referem-se somente ao funcionamento local do próprio aplicativo.

## Estado do jogo e compatibilidade no painel

- O painel informa claramente que não há conexão nem detecção do jogo.
- A compatibilidade da versão do jogo aparece como não verificada, pois o app não consulta nem inspeciona o jogo.
- Automação de jogo permanece desativada.
- O status de atualização refere-se somente ao próprio NEXUS: consulta releases estáveis ao abrir a tela principal.
- O painel flutuante também oferece uma verificação manual da release estável do NEXUS e pode abrir a página oficial quando encontra uma versão mais nova.
- A instalação de uma nova versão continua dependendo da confirmação do usuário e do Android.

## Atualizações do aplicativo

- Ao abrir o app, consulta a última release estável do repositório oficial no GitHub; também há verificação manual.
- Se detectar uma versão mais nova, mostra a versão e as notas e permite abrir a página oficial da release.
- A instalação continua sob controle do Android e do usuário. O protótipo não baixa nem instala APK silenciosamente.

## Limitações atuais do atualizador

- A verificação depende de uma release estável publicada no GitHub. Se não houver release, ou não houver internet, o app informa que não conseguiu verificar.
- O atualizador ainda não baixa, valida hash/assinatura nem instala o pacote automaticamente.
- A compatibilidade com atualizações do Idle Slayer não é detectada automaticamente; precisa de uma fonte oficial de versão e de testes para cada versão do jogo.
- Não existe ainda verificação periódica em segundo plano.

## Build

Abra esta pasta em um ambiente Android com JDK 17, Android SDK 35 e Gradle 8.7 ou compatível. O redesign ainda precisa ser compilado e testado em dispositivo Android.
