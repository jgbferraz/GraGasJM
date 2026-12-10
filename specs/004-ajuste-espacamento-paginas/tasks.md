# Tasks: Refinamento de espaçamento e consistência visual

**Input**: Design documents from `/specs/004-ajuste-espacamento-paginas/`

**Prerequisites**: plan.md (required), spec.md (required), research.md, data-model.md, contracts/, quickstart.md

**Tests**: Testes automatizados não foram exigidos para esta feature visual; validação guiada por cenários.

**Organization**: Tasks agrupadas por user story para permitir implementação e validação independentes.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: pode rodar em paralelo (arquivos diferentes, sem dependências abertas)
- **[Story]**: mapeia tarefa para a user story (US1, US2, US3)
- Caminhos de arquivo explícitos em cada tarefa

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Preparar baseline de estilos e mapear lacunas de espaçamento antes dos ajustes.

- [x] T001 Inventariar gaps de espaçamento e inconsistências nas páginas `GRAGAZBlazor/Pages/Index.razor`, `GRAGAZBlazor/Pages/Produtos.razor`, `GRAGAZBlazor/Pages/Vendas.razor` e `GRAGAZBlazor/Pages/Compras.razor`.
- [x] T002 Consolidar tokens de espaçamento e classes utilitárias em `GRAGAZBlazor/wwwroot/css/site.css` conforme `data-model.md` (`ScreenSection.spacingTop`, `ScreenSection.spacingBottom`).

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Criar padrão base reutilizável de layout/estado para todas as páginas alvo.

- [x] T003 Definir padrão visual compartilhado para seções, cards e grids em `GRAGAZBlazor/wwwroot/css/site.css` conforme `data-model.md` (`ScreenSection.id`, `ScreenSection.title`, `PageVisualTemplate.hasContentCard`, `PageVisualTemplate.hasDataGrid`).
- [x] T004 [P] Padronizar estados visuais globais de carregamento e vazio em `GRAGAZBlazor/wwwroot/css/site.css` conforme `data-model.md` (`ScreenSection.state`, `PageVisualTemplate.supportsResponsiveLayout`).
- [x] T005 [P] Padronizar apresentação de mensagens de alerta e confirmação em `GRAGAZBlazor/wwwroot/css/site.css` conforme `data-model.md` (`AlertBlock.severity`, `AlertBlock.marginBefore`, `AlertBlock.marginAfter`, `AlertBlock.message`, `AlertBlock.relatedSection`).

**Checkpoint**: Base visual consistente pronta para aplicação por user story.

---

## Phase 3: User Story 1 - Hierarquia visual do dashboard (Priority: P1) 🎯 MVP

**Goal**: Garantir separação visual clara entre blocos de indicadores, alerta e grade na Home.

**Independent Test**: Abrir a Home e confirmar distinção visual entre cards, alerta e grid sem confusão de agrupamento.

- [x] T006 [US1] Reorganizar estrutura de seções do dashboard em `GRAGAZBlazor/Pages/Index.razor` conforme `data-model.md` (`ScreenSection.id`, `ScreenSection.title`, `ScreenSection.spacingTop`, `ScreenSection.spacingBottom`, `ScreenSection.state`).
- [x] T007 [US1] Ajustar espaçamentos verticais entre KPIs, alerta e bloco de resumo em `GRAGAZBlazor/wwwroot/css/site.css` conforme `data-model.md` (`AlertBlock.marginBefore`, `AlertBlock.marginAfter`, `AlertBlock.relatedSection`).
- [x] T008 [US1] Padronizar estado de alerta/sucesso de estoque no dashboard em `GRAGAZBlazor/Pages/Index.razor` e `GRAGAZBlazor/wwwroot/css/site.css` conforme `data-model.md` (`AlertBlock.severity`, `AlertBlock.message`, `ScreenSection.state`).
- [x] T009 [US1] Refinar bloco de grade do dashboard em `GRAGAZBlazor/Pages/Index.razor` para manter separação e legibilidade conforme `data-model.md` (`PageVisualTemplate.hasDataGrid`, `PageVisualTemplate.supportsResponsiveLayout`).

**Checkpoint**: US1 concluída e validável isoladamente.

---

## Phase 4: User Story 2 - Consistência entre páginas operacionais (Priority: P2)

**Goal**: Unificar estrutura visual de Produtos, Vendas e Compras.

**Independent Test**: Navegar entre as três páginas e identificar o mesmo padrão de cabeçalho, ações e listagem.

- [x] T010 [P] [US2] Padronizar cabeçalho e área de ações em `GRAGAZBlazor/Pages/Produtos.razor` conforme `data-model.md` (`PageVisualTemplate.pageName`, `PageVisualTemplate.hasHeader`, `PageVisualTemplate.hasPrimaryActionArea`).
- [x] T011 [P] [US2] Padronizar cabeçalho e área de ações em `GRAGAZBlazor/Pages/Vendas.razor` conforme `data-model.md` (`PageVisualTemplate.pageName`, `PageVisualTemplate.hasHeader`, `PageVisualTemplate.hasPrimaryActionArea`).
- [x] T012 [P] [US2] Padronizar cabeçalho e área de ações em `GRAGAZBlazor/Pages/Compras.razor` conforme `data-model.md` (`PageVisualTemplate.pageName`, `PageVisualTemplate.hasHeader`, `PageVisualTemplate.hasPrimaryActionArea`).
- [x] T013 [US2] Harmonizar blocos de listagem e mensagens de estado em `GRAGAZBlazor/Pages/Produtos.razor`, `GRAGAZBlazor/Pages/Vendas.razor` e `GRAGAZBlazor/Pages/Compras.razor` conforme `data-model.md` (`PageVisualTemplate.hasContentCard`, `PageVisualTemplate.hasDataGrid`, `ScreenSection.state`).

**Checkpoint**: US2 concluída com padrão consistente entre páginas operacionais.

---

## Phase 5: User Story 3 - Aparência profissional sem perda de clareza (Priority: P3)

**Goal**: Elevar acabamento visual mantendo legibilidade e previsibilidade.

**Independent Test**: Revisão visual interna confirma melhora de organização sem perda de entendimento.

- [x] T014 [US3] Ajustar tipografia, contraste e ritmo visual global em `GRAGAZBlazor/wwwroot/css/site.css` preservando linguagem das páginas conforme `data-model.md` (`ScreenSection.title`, `PageVisualTemplate.supportsResponsiveLayout`).
- [x] T015 [US3] Refinar shell visual e navegação lateral em `GRAGAZBlazor/Shared/MainLayout.razor.css` e `GRAGAZBlazor/Shared/NavMenu.razor.css` mantendo coerência com o padrão das páginas operacionais.
- [x] T016 [US3] Revisar consistência final de componentes Syncfusion/Bootstrap nas páginas `GRAGAZBlazor/Pages/Index.razor`, `GRAGAZBlazor/Pages/Produtos.razor`, `GRAGAZBlazor/Pages/Vendas.razor` e `GRAGAZBlazor/Pages/Compras.razor`.

**Checkpoint**: US3 concluída com acabamento visual profissional e legível.

---

## Phase N: Polish & Cross-Cutting Concerns

- [x] T017 Atualizar `specs/004-ajuste-espacamento-paginas/quickstart.md` com checklist final de validação visual.
- [x] T018 Executar validação manual completa dos cenários em `specs/004-ajuste-espacamento-paginas/quickstart.md` e registrar resultado.
- [x] T019 Executar `dotnet build GRAGAZBlazor/GraGasJM.csproj` para confirmar ausência de regressão.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 (Setup)**: sem dependências.
- **Phase 2 (Foundational)**: depende da Phase 1 e bloqueia as user stories.
- **Phase 3 (US1)**: depende da Phase 2.
- **Phase 4 (US2)**: depende da Phase 2.
- **Phase 5 (US3)**: depende de US1 e US2 para acabamento final coerente.
- **Phase N (Polish)**: depende das três user stories concluídas.

### User Story Dependencies

- **US1**: entrega MVP (problema principal de espaçamento do dashboard).
- **US2**: independente funcionalmente de US1, mas reutiliza base visual comum.
- **US3**: consolida acabamento após padrões aplicados em US1/US2.

### Parallel Opportunities

- Phase 2: T004 e T005 em paralelo.
- US2: T010, T011 e T012 em paralelo.
- Polish: T017 pode ocorrer antes de T019.

---

## Parallel Example: User Story 2

```text
T010 em GRAGAZBlazor/Pages/Produtos.razor
T011 em GRAGAZBlazor/Pages/Vendas.razor
T012 em GRAGAZBlazor/Pages/Compras.razor
```

---

## Implementation Strategy

### MVP First (US1)

1. Concluir Setup e Foundational.
2. Entregar US1 (espaçamento claro entre cards, alerta e grid na Home).
3. Validar visualmente o dashboard.

### Incremental Delivery

1. US1: correção de hierarquia visual do dashboard.
2. US2: consistência estrutural de Produtos, Vendas e Compras.
3. US3: acabamento profissional sem perder legibilidade.
4. Polish: validação final e build.
