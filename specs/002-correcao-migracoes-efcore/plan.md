# Implementation Plan: Correção das migrações EF Core

**Branch**: `002-correcao-migracoes-efcore` | **Date**: 2026-12-07 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/002-correcao-migracoes-efcore/spec.md`

## Summary

Estabilizar os dados iniciais do modelo EF Core substituindo `DateTime.Now`
por valores estáticos no seed dos três produtos. Em seguida, gerar uma
migração revisável na camada Infrastructure, validar o snapshot do modelo e
confirmar a inicialização do banco SQLite sem `PendingModelChangesWarning`.

## Technical Context

**Language/Version**: C# com .NET 10

**Primary Dependencies**: Entity Framework Core 10.0.0 e SQLite

**Storage**: `GRAGAZBlazor/App_Data/gragas.db`

**Testing**: xUnit no projeto `tests/GraGasJM.Application.Tests`

**Target Platform**: Aplicação web Blazor Server

**Project Type**: Correção interna em aplicação em camadas

**Performance Goals**: Inicialização local sem aviso ou falha de migração

**Constraints**: Dados seed determinísticos; não suprimir warnings; não
alterar o estoque ou as regras de compra e venda

**Scale/Scope**: Contexto EF Core, três produtos seed e migrations da
Infrastructure

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

Pre-design:

- Arquitetura em camadas: aprovada.
- EF Core e SQLite ficam em `GRAGAZInfrastructure`: aprovados.
- O Blazor não acessará o `DbContext` diretamente: aprovado.
- Regras de compra e venda não serão modificadas: aprovado.
- Dados seed determinísticos são exigidos pela especificação: aprovado.

Gate de conformidade: não há dependência nova nem mudança de arquitetura.

## Project Structure

### Documentation (this feature)

```text
specs/002-correcao-migracoes-efcore/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
└── tasks.md
```

### Source Code (repository root)

```text
GRAGAZInfrastructure/
├── Data/ApplicationDbContext.cs
└── Migrations/
    ├── ApplicationDbContextModelSnapshot.cs
    └── nova-migracao.cs

GRAGAZBlazor/
└── Program.cs

tests/GraGasJM.Application.Tests/
└── testes de aplicação existentes
```

**Structure Decision**: Reutilizar a estrutura existente. A alteração ocorre no
modelo EF Core da Infrastructure e na migration gerada pelo tooling EF Core.
Não criar contratos HTTP ou projetos novos.

## Complexity Tracking

Nenhum desvio da constituição foi identificado.
