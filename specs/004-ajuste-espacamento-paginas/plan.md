# Implementation Plan: Refinamento de espaçamento e consistência visual

**Branch**: `004-ajuste-espacamento-paginas` | **Date**: 2026-12-09 | **Spec**: `specs/004-ajuste-espacamento-paginas/spec.md`

**Input**: Feature specification from `/specs/004-ajuste-espacamento-paginas/spec.md`

**Note**: This template is filled in by the `/speckit-plan` command; its definition describes the execution workflow.

## Summary

Refinar o dashboard para separar visualmente indicadores, alerta e grade, além de padronizar a estrutura de Produtos, Vendas e Compras com baixo risco. A abordagem será de ajuste incremental em Razor + CSS compartilhado, preservando comportamento funcional e regras de negócio.

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the project. The structure here is presented in advisory capacity to guide
  the iteration process.
-->

**Language/Version**: C# / .NET 10 (Blazor Server)

**Primary Dependencies**: Blazor Server, Syncfusion Blazor (Cards/Grid/Notifications), Bootstrap (utilitários), CSS customizado

**Storage**: SQLite via EF Core (inalterado)

**Testing**: `dotnet build` + validação manual guiada por cenários visuais da spec

**Target Platform**: Web desktop (navegadores modernos usados pela operação)

**Project Type**: Aplicação web monolítica (Blazor Server)

**Performance Goals**: Sem impacto perceptível de carregamento nas páginas de gestão após ajustes visuais

**Constraints**: Não alterar regras de negócio, não alterar persistência, manter mensagens em português, manter risco baixo e mudanças reversíveis

**Scale/Scope**: 4 páginas principais (Home, Produtos, Vendas, Compras) + estilos compartilhados de layout

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **Arquitetura em camadas preservada**: PASS (apenas camada Blazor/UI será alterada).
- **Sem acesso direto novo ao DbContext em páginas não autorizadas**: PASS (sem mudança de fluxo de dados).
- **Regras de domínio e casos de uso preservados**: PASS (feature exclusivamente visual).
- **Qualidade e validação mínima exigida**: PASS (`dotnet build` + cenários manuais definidos em quickstart).

## Project Structure

### Documentation (this feature)

```text
specs/004-ajuste-espacamento-paginas/
├── plan.md              # This file (/speckit-plan command output)
├── research.md          # Phase 0 output (/speckit-plan command)
├── data-model.md        # Phase 1 output (/speckit-plan command)
├── quickstart.md        # Phase 1 output (/speckit-plan command)
├── contracts/           # Phase 1 output (/speckit-plan command)
└── tasks.md             # Phase 2 output (/speckit-tasks command - NOT created by /speckit-plan)
```

### Source Code (repository root)
<!--
  ACTION REQUIRED: Replace the placeholder tree below with the concrete layout
  for this feature. Delete unused options and expand the chosen structure with
  real paths (e.g., apps/admin, packages/something). The delivered plan must
  not include Option labels.
-->

```text
GRAGAZBlazor/
├── Pages/
│   ├── Index.razor
│   ├── Produtos.razor
│   ├── Vendas.razor
│   └── Compras.razor
├── Shared/
│   ├── MainLayout.razor
│   ├── MainLayout.razor.css
│   ├── NavMenu.razor
│   └── NavMenu.razor.css
└── wwwroot/
    └── css/
        └── site.css
```

**Structure Decision**: Aplicar refinamento visual somente na camada `GRAGAZBlazor` (páginas e estilos compartilhados), sem alterações em `Application`, `Domain` ou `Infrastructure`.

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| Nenhuma | N/A | N/A |

## Constitution Check (Post-Design)

- **Arquitetura em camadas preservada**: PASS (artefatos limitam implementação à camada Blazor).
- **Domínio e persistência inalterados**: PASS (contrato e quickstart explicitam não-regressão funcional).
- **Qualidade e validação**: PASS (quickstart define build e cenários de validação end-to-end).

## Progress Snapshot

- Implementação em andamento com foco inicial concluído para US1 (hierarquia visual do dashboard).
- Ajustes de consistência visual aplicados também nas páginas operacionais (Produtos, Vendas e Compras).
- Próximo marco operacional: revisão visual final pelo usuário no navegador após refresh completo.
