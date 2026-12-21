# Auditoria de integração — Idle Slayer Mod Menu Hub

Data da revisão: 2026-12-21  
Branch: `fix/hub-build-ci-and-tests`  
Pull request: https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/pull/6

## 1. Interface no jogo

**Estado no código:** a interface usa `MelonMod.OnGUI()` e Unity IMGUI. O menu possui controles para moedas, Slayer Points, salvar preferências, desativar os estados e minimizar a janela.

**Ainda não validado:** compilação do Hub contra as assemblies exatas da instalação do Idle Slayer; carregamento pelo MelonLoader; renderização real; escala, posicionamento e interação em diferentes resoluções.

**Próximo requisito:** compilar com `IDLESLAYER_PATH` apontando para uma instalação compatível e fazer teste visual controlado, sem alterar dados de progresso.

## 2. Multiplicadores

O núcleo independente limita valores ao intervalo inclusivo de 2x a 200x e trata NaN, infinitos, entradas inválidas e overflow.

**Limitação funcional:** toggles e sliders atualizam preferências e estado da interface. Eles ainda não alteram os ganhos reais de moedas ou Slayer Points.

**Bloqueio técnico:** não há assemblies da instalação-alvo no CI para confirmar nomes, assinaturas, parâmetros e ciclo de vida de uma API real de ganho. A descoberta de métodos por reflexão é somente diagnóstica e não prova que um método seja seguro para interceptar.

**Decisão:** não instalar patches Harmony presumidos, não escrever em campos desconhecidos e não modificar saves. A integração real só deve ser feita após inspeção das assemblies exatas e testes reversíveis.

## 3. Android

O projeto Hub referencia assemblies locais de MelonLoader, Unity e IL2CPP e tem alvo .NET 6. Isso não constitui um pacote Android nem prova compatibilidade com o jogo Android.

**Decisão:** não declarar a DLL de desktop compatível com Android. Um alvo Android exige confirmar versão do jogo, arquitetura, loader e assemblies correspondentes, além de compilar e testar nesse ambiente.

## 4. CI confirmada

As execuções abaixo terminaram com sucesso:

- [Mod Menu Validation — run 50858994984](https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/actions/runs/50858994984): validação estrutural, build do Core independente e testes.
- [Testes do projeto — run 50858995168](https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/actions/runs/50858995168): build do Core original e execução dos testes.
- [Mod Menu Validation — run 50859450604](https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/actions/runs/50859450604): nova validação estrutural, build do Core independente e testes após atualização documental.
- [Testes do projeto — run 50859450930](https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/actions/runs/50859450930): nova execução do build e testes após atualização documental.

A suíte contém 39 verificações: 18 casos de diagnóstico e 21 casos das regras de multiplicador.

**Escopo do CI:** os workflows não compilam o Hub final contra as DLLs locais do jogo. CI verde não equivale a teste de carregamento, teste visual ou compatibilidade Android.

## 5. Próximas etapas objetivas

1. Obter ambiente de teste com assemblies correspondentes à instalação, sem adicioná-las ao repositório.
2. Confirmar versões e caminhos de MelonLoader, Unity, IL2CPP e do jogo.
3. Executar build do Hub com `IDLESLAYER_PATH` configurado.
4. Corrigir erros de compilação/API observados, sem presumir assinaturas.
5. Testar carregamento e interface em ambiente de teste.
6. Só então investigar uma API de ganho e avaliar integração reversível com testes próprios.
7. Tratar Android como trilha de compatibilidade separada.

## Conclusão

O Core independente compila e os workflows atuais estão verdes. O menu e as preferências estão estruturados, mas os multiplicadores ainda não afetam os ganhos do jogo. A compilação integrada do Hub, o funcionamento dentro do jogo e a compatibilidade Android permanecem pendentes de validação prática.
