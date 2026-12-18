# Slayer Points Observer — NEXUS Android

Aplicativo Android independente com painel flutuante para acompanhar manualmente leituras de pontos e calcular estatísticas locais.

## Funções implementadas

- Registrar manualmente o total de pontos mostrado pelo usuário.
- Salvar leituras e horários no armazenamento privado do aplicativo.
- Manter até 5.000 registros locais.
- Calcular ganho acumulado, tempo observado, média por hora, maior ganho entre leituras e reinicializações detectadas.
- Projetar valores usando multiplicadores locais permitidos (1x, 2x, 5x e 10x), com validação de overflow.
- Guardar a última escolha de multiplicador.
- Verificar releases do próprio NEXUS no GitHub e abrir a página oficial quando houver atualização.
- Painel flutuante controlado pelo usuário, com permissões concedidas pelo Android.

## Limites explícitos

- As leituras são digitadas pelo usuário; o aplicativo não lê memória, arquivos ou estado interno do Idle Slayer.
- Os multiplicadores servem somente para cálculos de projeção dentro do NEXUS. Não multiplicam pontos no jogo.
- Não há conexão com servidores do jogo, automação de partidas, alteração de ranking, compras, anúncios ou sincronização.
- A compatibilidade com versões do jogo não é detectada.
- Atualizações do NEXUS não são instaladas silenciosamente: a instalação depende do usuário e do Android.

## Privacidade

O histórico é armazenado localmente em SharedPreferences privadas do aplicativo. Não há envio dessas leituras para servidores externos.

## Build

O workflow GitHub Actions executa os testes Kotlin, os testes do Core .NET 8 e compila APKs Android Debug e Release. O APK Release gerado pelo workflow é sem assinatura de distribuição.
