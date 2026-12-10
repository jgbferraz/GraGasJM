# Tasks: FrontEnd visual moderno

**Input**: Design documents from `/specs/003-frontend-visual-moderno/`

**Prerequisites**: plan.md (required), spec.md (required), research.md, data-model.md, quickstart.md

**Tests**: Testes automatizados não foram exigidos para esta feature visual; validação guiada por cenários.

**Organization**: Tasks agrupadas por user story para permitir evolução incremental de baixo risco.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: pode rodar em paralelo (arquivos diferentes, sem dependências abertas)
- **[Story]**: mapeia tarefa para a user story (US1, US2, US3)
- Caminhos de arquivo explícitos em cada tarefa

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Preparar base visual compartilhada sem alterar regras de negócio.

- [ ] T001 Inventariar estilos repetidos nas páginas `GRAGAZBlazor/Pages/Index.razor`, `GRAGAZBlazor/Pages/Vendas.razor`, `GRAGAZBlazor/Pages/Compras.razor`, `GRAGAZBlazor/Pages/Produtos.razor`, `GRAGAZBlazor/Pages/VendaForm.razor`, `GRAGAZBlazor/Pages/CompraForm.razor` e `GRAGAZBlazor/Pages/ProdutoForm.razor`.
- [ ] T002 Definir tokens visuais base (cores, espaçamentos, tipografia, sombras) em `GRAGAZBlazor/wwwroot/css/app.css`.
- [ ] T003 [P] Consolidar classes utilitárias de layout visual em `GRAGAZBlazor/wwwroot/css/app.css` para substituir CSS duplicado local de páginas.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Base de consistência visual obrigatória antes das stories.

- [ ] T004 Aplicar estrutura visual compartilhada no container global em `GRAGAZBlazor/Shared/MainLayout.razor` e `GRAGAZBlazor/Shared/MainLayout.razor.css`.
- [ ] T005 Padronizar estilos de estados de interface (carregando, vazio, erro) para uso comum em `GRAGAZBlazor/wwwroot/css/app.css`.
- [ ] T006 Definir padrão visual de ações primárias/secundárias e grupo de ações em `GRAGAZBlazor/wwwroot/css/app.css` alinhado a `data-model.md` (`ActionGroup.ação primária`, `ActionGroup.ações secundárias`, `ActionGroup.ordem de exibição`, `ActionGroup.estado habilitado/desabilitado`).

**Checkpoint**: Base visual consistente pronta para aplicação por user story.

---

## Phase 3: User Story 1 - Navegação visual profissional (Priority: P1) 🎯 MVP

**Goal**: Tornar as telas principais visualmente profissionais e claras.

**Independent Test**: Usuário identifica áreas de título, conteúdo e ação principal em até 5 segundos.

- [x] T007 [P] [US1] Modernizar cabeçalho e hierarquia visual de `GRAGAZBlazor/Pages/Vendas.razor` conforme `data-model.md` (`ScreenSection.título`, `ScreenSection.prioridade visual`).
- [x] T008 [P] [US1] Modernizar cabeçalho e hierarquia visual de `GRAGAZBlazor/Pages/Compras.razor` conforme `data-model.md` (`ScreenSection.título`, `ScreenSection.prioridade visual`).
- [x] T009 [P] [US1] Modernizar cabeçalho e hierarquia visual de `GRAGAZBlazor/Pages/Produtos.razor` conforme `data-model.md` (`ScreenSection.título`, `ScreenSection.prioridade visual`).
- [x] T010 [US1] Padronizar botões e ações de linha nas listagens de `GRAGAZBlazor/Pages/Vendas.razor`, `GRAGAZBlazor/Pages/Compras.razor` e `GRAGAZBlazor/Pages/Produtos.razor` conforme `data-model.md` (`ActionGroup.ação primária`, `ActionGroup.ações secundárias`).
- [x] T011 [US1] Revisar estados visuais de carregamento/vazio/erro nas páginas de listagem `GRAGAZBlazor/Pages/Vendas.razor`, `GRAGAZBlazor/Pages/Compras.razor` e `GRAGAZBlazor/Pages/Produtos.razor` conforme `data-model.md` (`ScreenSection.estado`).

**Checkpoint**: US1 concluída e validável isoladamente.

---

## Phase 4: User Story 2 - Dashboard moderno com resumo operacional (Priority: P2)

**Goal**: Exibir dashboard inicial mais moderno, legível e organizado com cards.

**Independent Test**: Gestor identifica os principais resumos do dashboard em até 15 segundos.

- [x] T012 [US2] Reestruturar layout de `GRAGAZBlazor/Pages/Index.razor` com seção de resumo e hierarquia visual conforme `data-model.md` (`ScreenSection.título`, `ScreenSection.subtítulo opcional`, `ScreenSection.estado`).
- [x] T013 [US2] Implementar cards de resumo visuais em `GRAGAZBlazor/Pages/Index.razor` conforme `data-model.md` (`SummaryCard.rótulo`, `SummaryCard.valor principal`, `SummaryCard.descrição curta`, `SummaryCard.estilo semântico`).
- [x] T014 [US2] Padronizar estilo dos cards do dashboard em `GRAGAZBlazor/wwwroot/css/site.css` para manter consistência com as telas de gestão.

**Checkpoint**: US2 concluída com dashboard legível e coerente.

---

## Phase 5: User Story 3 - Experiência consistente em formulários e listagens (Priority: P3)

**Goal**: Unificar experiência visual dos formulários e detalhes.

**Independent Test**: Usuário alterna entre telas de formulário/detalhe sem ruptura visual.

- [ ] T015 [P] [US3] Padronizar visual de `GRAGAZBlazor/Pages/VendaForm.razor` e `GRAGAZBlazor/Pages/VendaDetalhes.razor` com os padrões definidos em `data-model.md` (`ScreenSection.estado`, `ActionGroup.ordem de exibição`).
- [ ] T016 [P] [US3] Padronizar visual de `GRAGAZBlazor/Pages/CompraForm.razor` e `GRAGAZBlazor/Pages/CompraDetalhes.razor` com os padrões definidos em `data-model.md` (`ScreenSection.estado`, `ActionGroup.ordem de exibição`).
- [ ] T017 [P] [US3] Padronizar visual de `GRAGAZBlazor/Pages/ProdutoForm.razor` com os padrões definidos em `data-model.md` (`ScreenSection.estado`, `ActionGroup.estado habilitado/desabilitado`).
- [ ] T018 [US3] Revisar consistência de espaçamento, tipografia e componentes entre formulários e listagens em `GRAGAZBlazor/wwwroot/css/app.css`.

**Checkpoint**: US3 concluída e experiência visual unificada.

---

## Phase N: Polish & Cross-Cutting Concerns

- [ ] T019 [P] Atualizar documentação visual da feature em `specs/003-frontend-visual-moderno/quickstart.md` com checklist de validação final por tela.
- [ ] T020 Executar validação manual completa dos cenários em `specs/003-frontend-visual-moderno/quickstart.md` e registrar resultado na própria feature.
- [ ] T021 Executar `dotnet build GraGasJM.sln` e validar ausência de regressão funcional nas telas alteradas.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 (Setup)**: sem dependências.
- **Phase 2 (Foundational)**: depende da Phase 1 e bloqueia todas as user stories.
- **Phase 3 (US1)**: depende da Phase 2.
- **Phase 4 (US2)**: depende da Phase 2 e pode iniciar após US1 ou em paralelo parcial.
- **Phase 5 (US3)**: depende da Phase 2 e consolida consistência final.
- **Phase N (Polish)**: depende da conclusão das três user stories.

### User Story Dependencies

- **US1**: base de MVP e primeira entrega.
- **US2**: independente funcionalmente de US1, mas reutiliza padrão visual definido.
- **US3**: consolida padrão entre formulários e detalhes após referência de US1/US2.

### Parallel Opportunities

- Phase 1: T003 paralelo com T001/T002 após inventário mínimo.
- US1: T007/T008/T009 em paralelo.
- US3: T015/T016/T017 em paralelo.
- Polish: T019 pode iniciar antes de T021.

---

## Parallel Example: User Story 1

```text
T007 em GRAGAZBlazor/Pages/Vendas.razor
T008 em GRAGAZBlazor/Pages/Compras.razor
T009 em GRAGAZBlazor/Pages/Produtos.razor
```

---

## Implementation Strategy

### MVP First (US1)

1. Concluir Setup e Foundational.
2. Entregar US1 (listagens principais com visual profissional).
3. Validar clareza de ações e estados visuais.

### Incremental Delivery

1. US1: modernização principal de listagens.
2. US2: dashboard moderno com cards.
3. US3: consistência de formulários e detalhes.
4. Polish: validação final e build.
