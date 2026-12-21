# Auditoria de integração — Idle Slayer Mod Menu Hub

Data da revisão: 2026-12-21  
Branch revisada: `fix/hub-build-ci-and-tests`  
Commit revisado: `1a67423f442934806c48fa84e476deac0cd3b9f0`  
Pull request: https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/pull/6

## 1. Interface no jogo

**Estado no código:** a interface usa o callback `MelonMod.OnGUI()` e Unity IMGUI. O menu possui controles para moedas, Slayer Points, salvar preferências, desativar os estados e minimizar a janela.

**Ainda não validado:** compilação do Hub contra as assemblies exatas da instalação do Idle Slayer; carregamento pelo MelonLoader; renderização real; escala, posicionamento e interação em diferentes resoluções.

**Próximo requisito:** compilar com `IDLESLAYER_PATH` apontando para uma instalação compatível e fazer teste visual controlado, sem alterar dados de progresso.

## 2. Multiplicadores de moedas e Slayer Points

**Estado real:** os valores configuráveis são limitados ao intervalo inclusivo de 2x a 200x. O núcleo independente normaliza NaN, infinitos e valores fora da faixa; também valida entradas e protege a operação matemática contra bases inválidas e overflow.

**Limitação funcional:** os toggles e sliders atualizam preferências e estado da interface. Eles ainda não alteram os ganhos reais de moedas ou Slayer Points.

**Bloqueio técnico:** não há assemblies da instalação-alvo disponíveis no CI para confirmar nomes, assinaturas, parâmetros e ciclo de vida de uma API real de ganho. A descoberta de métodos por reflexão é somente diagnóstica e não prova que um método seja seguro para interceptar.

**Decisão:** não instalar patches Harmony presumidos, não escrever em campos desconhecidos e não modificar saves. A integração real só deve ser feita após inspeção das assemblies exatas e testes reversíveis.

## 3. Android

**Estado:** compatibilidade Android não foi demonstrada. O projeto Hub atual referencia assemblies locais de MelonLoader, Unity e IL2CPP e tem alvo .NET 6. Isso não constitui um pacote Android.

**Decisão:** não declarar a DLL de desktop compatível com Android. Um alvo Android exigiria confirmar a versão Android do jogo, arquitetura, loader compatível e assemblies correspondentes, além de compilar e testar nesse ambiente.

## 4. Validação automatizada observada

No commit revisado, os seguintes workflows GitHub Actions terminaram com sucesso:

- **Mod Menu Validation** — run 50858994984: validação estrutural e build do Core independente concluídos com sucesso; a execução dos testes do Core e das regras de multiplicador também passou.
- **Testes do projeto** — run 50858995168: build do Core original e execução do runner de testes concluídos com sucesso.

A suíte compartilhada contém 39 verificações: 18 casos existentes de diagnóstico e 21 casos para regras de multiplicador.

**Escopo do CI:** os workflows não compilam o Hub final contra as DLLs locais do jogo. Portanto, CI verde não equivale a teste de carregamento no Idle Slayer, teste visual ou compatibilidade Android.

## 5. Próximas etapas objetivas

1. Obter uma cópia de referência das assemblies da instalação-alvo, sem incluir DLLs proprietárias no repositório.
2. Confirmar versões e caminhos de MelonLoader, Unity, IL2CPP e do jogo.
3. Executar build do Hub com `IDLESLAYER_PATH` configurado.
4. Corrigir erros de API/compilação encontrados, sem presumir assinaturas.
5. Testar carregamento e interface em ambiente de teste.
6. Só então investigar uma API de ganho e implementar integração reversível, com testes específicos.
7. Tratar Android como projeto de compatibilidade separado.

## Conclusão

O Core independente compila e os workflows atuais estão verdes. O menu e as preferências estão estruturados, mas os multiplicadores ainda não afetam os ganhos do jogo. A compilação integrada do Hub, o funcionamento dentro do jogo e a compatibilidade Android permanecem pendentes de validação prática.
