# Monitoramento e alertas — SlayerPointsObserver

## Objetivo

Adicionar ao projeto uma camada de avisos e controles de segurança para o próprio painel, sem presumir acesso interno ao jogo.

## Funcionalidades propostas

- Estado visível do painel: ativo, pausado ou com erro.
- Aviso local quando o serviço do painel falhar ou for encerrado inesperadamente.
- Botão de ação rápida para parar o serviço do painel.
- Histórico local de alertas técnicos, com data/hora e descrição.
- Reativação manual pelo usuário.
- Futuro adaptador para avisos oficiais do jogo, somente quando houver uma API, feed público ou integração autorizada e documentada.

## Limites importantes

- Não rastrear contas, sessões, localização ou atividade privada de administradores/moderadores.
- Não tentar identificar administradores dentro do jogo por meios ocultos.
- Não detectar ou contornar sistemas anti-cheat, fiscalização ou medidas disciplinares.
- Não automatizar ações contra contas de jogadores.
- Não afirmar que um alerta veio de um administrador se a fonte não fornecer essa informação de forma oficial e verificável.

## Critérios para integração com eventos oficiais

Uma fonte só poderá ser conectada quando:
1. for oficial, pública ou explicitamente autorizada;
2. documentar os eventos e os limites de uso;
3. não exigir credenciais de terceiros nem coleta de dados privados;
4. permitir atribuir cada alerta à fonte real, sem inferências.

## Estado de implementação

Este documento registra o escopo. O protótipo Android atual ainda não implementa integração com eventos administrativos do jogo. Os controles de multiplicador existentes são demonstrações visuais e não alteram os dados do jogo.
