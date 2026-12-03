# Tasks: Registro de venda com multiplos itens

**Input**: Documentos em `/specs/001-registro-venda-multiplos-itens/`

**Prerequisites**: plan.md (required), spec.md (required), research.md, data-model.md, quickstart.md

## Phase 1: Consolidacao da feature existente

- [ ] T001 Confirmar que `VendaForm.razor` envia todos os itens ao `CriarVendaCommand`
- [ ] T002 Confirmar o mapeamento EF de `Venda`, `ItemVenda` e `Produto`
- [ ] T003 Confirmar que a pagina Blazor nao acessa `ApplicationDbContext`

## Phase 2: Cobertura de testes da venda

**Purpose**: Cobrir todos os criterios de aceite da especificacao

- [ ] T004 [P] Adicionar teste para venda sem itens
- [ ] T005 [P] Adicionar testes para quantidade zero e negativa
- [ ] T006 [P] Adicionar teste para produto inexistente
- [ ] T007 [P] Adicionar teste para produto inativo
- [ ] T008 [P] Adicionar testes P13 em dinheiro e PIX
- [ ] T009 [P] Adicionar testes P13 em cartao de debito e credito
- [ ] T010 Adicionar teste para venda com varios itens e baixa completa do estoque
- [ ] T011 Adicionar teste para falha tecnica apos inicio da transacao

## Phase 3: Consistencia tecnica

- [ ] T012 Avaliar e corrigir o estado em memoria do estoque quando uma transacao falha
- [ ] T013 Garantir que cada item seja registrado com o preco unitario calculado pela politica
- [ ] T014 Validar que o estoque nao seja alterado antes da confirmacao da transacao
- [ ] T015 Revisar mensagens de falha exibidas pela interface

## Phase 4: Validacao final

- [ ] T016 Executar o projeto de testes da aplicacao
- [ ] T017 Executar o projeto Blazor e validar o fluxo manual
- [ ] T018 Conferir criterios da especificacao contra os testes e a interface
