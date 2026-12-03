# Tasks: Registro de venda com multiplos itens

**Input**: Documentos em `/specs/001-registro-venda-multiplos-itens/`

**Prerequisites**: plan.md (required), spec.md (required), research.md, data-model.md, quickstart.md

## Phase 1: Consolidacao da feature existente

- [X] T001 Confirmar que `VendaForm.razor` envia todos os itens ao `CriarVendaCommand`
- [X] T002 Confirmar o mapeamento EF de `Venda`, `ItemVenda` e `Produto`
- [X] T003 Confirmar que a pagina Blazor nao acessa `ApplicationDbContext`

## Phase 2: Cobertura de testes da venda

**Purpose**: Cobrir todos os criterios de aceite da especificacao

- [X] T004 [P] Adicionar teste para venda sem itens
- [X] T005 [P] Adicionar testes para quantidade zero e negativa
- [X] T006 [P] Adicionar teste para produto inexistente
- [X] T007 [P] Adicionar teste para produto inativo
- [X] T008 [P] Adicionar testes P13 em dinheiro e PIX
- [X] T009 [P] Adicionar testes P13 em cartao de debito e credito
- [X] T010 Adicionar teste para venda com varios itens e baixa completa do estoque
- [X] T011 Adicionar teste para falha tecnica apos inicio da transacao

## Phase 3: Consistencia tecnica

- [X] T012 Avaliar e corrigir o estado em memoria do estoque quando uma transacao falha
- [X] T013 Garantir que cada item seja registrado com o preco unitario calculado pela politica
- [X] T014 Validar que o estoque nao seja alterado antes da confirmacao da transacao
- [X] T015 Revisar mensagens de falha exibidas pela interface

## Phase 4: Validacao final

- [X] T016 Executar o projeto de testes da aplicacao
- [X] T017 Executar o projeto Blazor e validar o fluxo manual
- [X] T018 Conferir criterios da especificacao contra os testes e a interface
