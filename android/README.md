# Slayer Points Observer — Android prototype

Este módulo cria um aplicativo Android separado com uma bolha flutuante e um painel de demonstração.

## Interface NEXUS\n\nO painel flutuante usa o tema NEXUS: visual escuro, detalhes em verde-água, status do serviço, controles demonstrativos e área de monitoramento técnico. O nome NEXUS identifica a interface do Slayer Points Observer.\n\n## Estado atual

- Aplicativo independente do Idle Slayer.
- Solicita a permissão Android de exibição sobre outros apps.
- Mostra uma bolha flutuante que abre um painel.
- Os botões 2x, 5x, 80x, 100x e 200x apenas alternam estados visuais locais.
- **Nenhum botão altera pontos, memória, arquivos, compras ou dados do jogo.**
- Ao abrir o app, consulta a última release estável do repositório oficial no GitHub; também há um botão para repetir a verificação.
- Se detectar uma versão mais nova, mostra a versão e as notas e permite abrir a página oficial da release.
- A instalação continua sob controle do Android e do usuário. O protótipo não baixa nem instala APK silenciosamente.

## Limitações atuais do atualizador

- A verificação depende de uma release estável publicada no GitHub. Se não houver release, ou não houver internet, o app informa que não conseguiu verificar.
- O atualizador ainda não baixa, valida hash/assinatura nem instala o pacote automaticamente.
- A compatibilidade com atualizações do Idle Slayer ainda não é detectada automaticamente; precisa de uma fonte oficial de versão e de testes para cada versão do jogo.
- Não existe ainda verificação periódica em segundo plano. A consulta ocorre ao abrir o app ou tocar em "Verificar atualizações".

A interface externa é apenas a primeira etapa. Qualquer integração futura precisa ser tecnicamente viável, autorizada e compatível com as regras do jogo e do Android.

## Build

Abra esta pasta em um ambiente Android com JDK 17, Android SDK 35 e Gradle 8.7 ou compatível.
