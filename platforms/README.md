# Adaptadores por plataforma

Esta pasta reserva o espaço para integrações independentes. O código compartilhado permanece em `projects/IdleSlayerModMenuCore`.

- `android/`: futuro app/adaptador Android ARM64; ainda sem integração com os ganhos do jogo.
- `windows/`: documentação do adaptador MelonLoader desktop existente em `projects/IdleSlayerModMenuHub`.
- `linux/`: avaliação de compatibilidade pendente.

Não coloque DLLs do jogo, assemblies proprietárias, saves ou binários extraídos do dispositivo neste repositório. Consulte [a arquitetura multiplataforma](../docs/PLATFORM-ARCHITECTURE.md) antes de adicionar um adaptador.
