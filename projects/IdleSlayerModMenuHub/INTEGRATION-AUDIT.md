# Auditoria dos três pontos pendentes

Data: 2026-12-21
Branch: `feature/idle-slayer-modmenu-foundation`

## 1. Interface no jogo

**Resultado da auditoria estática:** a escolha de `MelonMod.OnGUI()` é válida para Unity IMGUI. A documentação oficial descreve `OnGUI` como callback chamado nos eventos IMGUI e mostra desenho de elementos Unity a partir dele.

**Ainda não comprovado:** compilação do mod final contra as assemblies do Idle Slayer; renderização no jogo; escala e posicionamento em resoluções reais; interação com os controles do jogo.

**Próximo requisito:** build de integração em instalação-alvo e teste visual sem modificar dados de jogo.

## 2. Multiplicadores de moedas e Slayer Points

**Resultado da auditoria estática:** os valores 2x–200x são apenas preferências. Os métodos `SetCoinEnabled`, `SetSlayerPointsEnabled` e os setters de valor não alteram ganhos do jogo.

**Bloqueio:** não há assemblies da instalação-alvo disponíveis neste repositório/CI para confirmar uma API de ganho e suas assinaturas. Encontrar nomes parecidos por reflexão não seria prova suficiente.

**Decisão segura:** não criar patch Harmony, não escrever em campos presumidos e não editar save. Implementação real fica bloqueada até análise das assemblies exatas e testes reversíveis.

## 3. Android

**Resultado da auditoria de plataforma:** a matriz oficial do MelonLoader indica Android ARM64 como WIP (work in progress), não como plataforma estável/garantida. A DLL atual depende de referências MelonLoader/Unity/IL2CPP locais de PC.

**Decisão:** Android é um alvo separado. Não prometer compatibilidade nem distribuir a DLL de PC como se fosse compatível com Android. Exigiria validar versão do jogo Android, arquitetura ARM64, loader/port compatível e assemblies correspondentes.

## Fontes técnicas

- MelonLoader Quick Start: https://github.com/LavaGang/MelonWiki/blob/master/docs/modders/quickstart.md
- MelonLoader plataforma e estado de suporte: https://github.com/LavaGang/MelonLoader
- Callback OnGUI no código-base: https://github.com/LavaGang/MelonLoader/blob/master/MelonLoader/Melons/MelonBase.cs

## Conclusão

A interface tem uma implementação coerente com o callback documentado, mas não foi executada no jogo. Os multiplicadores reais não estão implementados. Android continua sem compatibilidade confirmada. Os testes verdes da CI cobrem o núcleo independente e contratos estáticos, não esses três testes de integração.
