# Tasks: Correção das migrações EF Core

**Input**: Design documents from `/specs/002-correcao-migracoes-efcore/`

**Prerequisites**: plan.md (required), spec.md (required), research.md,
data-model.md, quickstart.md

**Tests**: Nenhum teste novo foi solicitado. A validação será feita pelos
comandos focados da especificação e pelo build da solução.

**Organization**: Tasks agrupadas por user story para permitir implementação
e validação independentes.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Pode executar em paralelo com outra task (arquivos diferentes).
- **[Story]**: US1, US2 ou US3 conforme a user story.
- Todas as tasks incluem caminho exato.

## Phase 1: Setup

- [x] T001 Confirmar que `ApplicationDbContext` ativo é
  `GRAGAZInfrastructure/Data/ApplicationDbContext.cs` e documentar a resolução
  em `specs/002-correcao-migracoes-efcore/research.md`.
- [x] T002 Confirmar a migration inicial e os valores atuais de seed em
  `GRAGAZInfrastructure/Migrations/20260608180136_InitialCreate.cs`.

---

## Phase 2: Foundational

**Purpose**: Corrigir a causa compartilhada antes das validações das stories.

- [x] T003 Substituir os três usos de `DateTime.Now` por valores estáticos em
  `GRAGAZInfrastructure/Data/ApplicationDbContext.cs`, preservando os campos
  de `data-model.md`.
- [x] T004 Confirmar que não existe nenhum uso dinâmico em `HasData` em
  `GRAGAZInfrastructure/Data/ApplicationDbContext.cs`.

**Checkpoint**: Modelo EF Core determinístico pronto para gerar migration.

---

## Phase 3: User Story 1 - Inicialização segura (Priority: P1)

**Goal**: Aplicar ou confirmar migrações sem
`PendingModelChangesWarning`.

**Independent Test**: Iniciar o projeto Blazor com o banco existente e observar
uma inicialização sem a exceção pendente.

- [x] T005 [US1] Confirmar que não é necessária uma nova migration após alinhar
  o seed e as conversões EF em `GRAGAZInfrastructure/Migrations`.
- [x] T006 [US1] Revisar o diff gerado e confirmar que não altera entidades,
  relações, índices ou estoque fora da seed em
  `GRAGAZInfrastructure/Migrations`.
- [x] T007 [US1] Validar `dotnet ef migrations has-pending-model-changes`
  contra `ApplicationDbContext`.

**Checkpoint**: User Story 1 validada independentemente.

---

## Phase 4: User Story 2 - Dados iniciais estáveis (Priority: P2)

**Goal**: Manter os três produtos seed estáveis e sem duplicação.

**Independent Test**: Construir o modelo duas vezes e validar os três registros
por ID no banco.

- [x] T008 [P] [US2] Validar os atributos estáticos do Produto 1 conforme
  `data-model.md` em `GRAGAZInfrastructure/Data/ApplicationDbContext.cs`.
- [x] T009 [P] [US2] Validar os atributos estáticos do Produto 2 conforme
  `data-model.md` em `GRAGAZInfrastructure/Data/ApplicationDbContext.cs`.
- [x] T010 [P] [US2] Validar os atributos estáticos do Produto 3 conforme
  `data-model.md` em `GRAGAZInfrastructure/Data/ApplicationDbContext.cs`.

**Checkpoint**: User Stories 1 e 2 validadas independentemente.

---

## Phase 5: User Story 3 - Migração revisável (Priority: P3)

**Goal**: Preservar migration e snapshot EF Core rastreáveis.

**Independent Test**: Confirmar que a nova migration e a snapshot representam o
mesmo modelo.

- [x] T011 [US3] Revisar a atualização de
  `GRAGAZInfrastructure/Migrations/ApplicationDbContextModelSnapshot.cs`.
- [x] T012 [US3] Confirmar que o banco existente não duplica os três produtos
  após reiniciar o aplicativo.

**Checkpoint**: Todas as user stories estão implementadas e verificadas.

---

## Phase N: Polish & Cross-Cutting Concerns

- [x] T013 Executar `dotnet build GraGasJM.sln`.
- [x] T014 Executar `dotnet run --project GRAGAZBlazor/GraGasJM.csproj` e
  validar a inicialização em `quickstart.md`.
- [x] T015 Executar o projeto focado de testes
  `tests/GraGasJM.Application.Tests/GraGasJM.Application.Tests.csproj`.
- [x] T016 Atualizar o checklist da feature em
  `specs/002-correcao-migracoes-efcore/checklists/requirements.md`.

---

## Dependencies & Execution Order

- **Setup (Phase 1)**: não possui dependências.
- **Foundational (Phase 2)**: depende de Setup e bloqueia todas as stories.
- **User Story 1 (P1)**: depende da correção foundational.
- **User Story 2 (P2)**: depende da correção foundational e pode ser revisada
  em paralelo após T004.
- **User Story 3 (P3)**: depende da migration gerada pela US1.
- **Polish**: depende das três stories.

## Parallel Example: User Story 2

```text
T008 validar Produto 1
T009 validar Produto 2
T010 validar Produto 3
```

## Implementation Strategy

### MVP First

1. Completar Setup.
2. Completar Foundational.
3. Completar User Story 1.
4. Validar startup e modelo pendente.

### Incremental Delivery

1. Corrigir o seed determinístico.
2. Gerar e revisar a migration.
3. Validar os produtos seed e reinicialização.
4. Executar build e testes focados.
