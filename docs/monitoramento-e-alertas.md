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

## Atualização automática e compatibilidade

O projeto deverá distinguir duas coisas: atualização do próprio SlayerPointsObserver e verificação de compatibilidade com uma nova versão do jogo.

### Atualizações do SlayerPointsObserver

- Consultar periodicamente a existência de uma versão estável mais recente, usando uma fonte oficial do projeto.
- Exibir a versão instalada, a versão disponível e um resumo das mudanças.
- Baixar atualizações somente de releases oficiais e verificar a integridade do pacote por hash e, quando disponível, assinatura.
- No Android, iniciar o fluxo de instalação aprovado pelo sistema operacional; não tentar instalar silenciosamente nem contornar as permissões do aparelho.
- Fazer cópia de segurança das configurações e dos registros locais antes de uma atualização, quando tecnicamente aplicável.
- Registrar o resultado da atualização e informar claramente quando for necessária uma ação do usuário.
- Prever retorno à versão anterior quando isso for suportado com segurança e sem perda dos dados locais.

### Compatibilidade com atualizações do jogo

- Verificar a versão do jogo por uma fonte oficial ou por informação pública e autorizada. Se não houver uma fonte confiável, solicitar confirmação manual em vez de adivinhar.
- Manter uma matriz de versões do jogo testadas e indicar o estado: compatível, não testado ou incompatível.
- Após uma atualização do jogo, avisar que a compatibilidade precisa ser revalidada; não prometer funcionamento automático antes dos testes.
- Desativar ou manter pausadas as funções dependentes de compatibilidade quando a versão for desconhecida ou não testada, mostrando o motivo.
- Liberar compatibilidade somente depois de correções e testes apropriados, com notas da versão correspondente.

### Limites técnicos e de segurança

- Atualizar o SlayerPointsObserver não significa atualizar, modificar ou controlar o jogo.
- Não modificar arquivos do jogo, injetar código, alterar memória, contornar anti-cheat ou interferir em mecanismos de proteção.
- A verificação de versão deve usar apenas fontes oficiais, públicas ou explicitamente autorizadas.
- Se a fonte de atualização não puder ser validada, não instalar o pacote.

## Limites importantes do monitoramento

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

Este documento registra o escopo planejado. As regras de atualização automática e verificação de compatibilidade ainda precisam ser implementadas e testadas no aplicativo. O protótipo Android atual ainda não implementa integração com eventos administrativos do jogo. Os controles de multiplicador existentes são demonstrações visuais e não alteram os dados do jogo.
