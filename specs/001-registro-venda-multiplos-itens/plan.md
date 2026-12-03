# Implementation Plan: Registro de venda com multiplos itens

**Branch**: `001-registro-venda-multiplos-itens` | **Date**: 2026-12-03 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-registro-venda-multiplos-itens/spec.md`

## Summary

Permitir que a interface registre uma venda com varios produtos, valide os dados e o estoque, aplique o preco da politica P13 quando aplicavel e confirme venda e baixa de estoque em uma unica transacao. A implementacao existente ja possui o comando, o caso de uso, a interface Blazor, os repositorios e o Unit of Work; o plano deve confirmar os criterios da especificacao e corrigir lacunas de validacao ou consistencia.

## Technical Context

**Language/Version**: C# com .NET 10

**Primary Dependencies**: Blazor Server, Entity Framework Core, SQLite, Syncfusion Blazor

**Storage**: SQLite em `GRAGAZBlazor/App_Data/gragas.db`

**Testing**: xUnit no projeto `tests/GraGasJM.Application.Tests`

**Target Platform**: Aplicacao web Blazor Server

**Project Type**: Aplicacao web em camadas: Blazor, Application, Domain e Infrastructure

**Performance Goals**: Operacao adequada para uma revenda local; sem requisito de alta concorrencia definido

**Constraints**: Valores monetarios em `decimal` com precisao 18,2; estoque nao pode ficar negativo; interface nao acessa DbContext diretamente

**Scale/Scope**: Uma venda com varios itens para o catalogo atual de produtos

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

Pre-design:

- Arquitetura em camadas: aprovada.
- Casos de uso com comando e `OperationResult<T>`: aprovados.
- Repositorios e `IUnitOfWork`: aprovados.
- Operacao de venda e estoque transacional: aprovada.
- Valores monetarios: aprovados.
- Testes positivos e negativos: parcialmente aprovados; a cobertura atual precisa ser ampliada.

Gate de conformidade: nenhum novo projeto ou dependencia externa e necessario.

## Project Structure

### Documentation (this feature)

```text
specs/001-registro-venda-multiplos-itens/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
└── quickstart.md
```

### Source Code (repository root)

```text
GRAGAZBlazor/
└── Pages/VendaForm.razor

GRAGAZApplication/
├── Vendas/CriarVendaCommand.cs
├── Vendas/CriarVendaUseCase.cs
├── Vendas/VendaPricingPolicy.cs
└── Interfaces/
    ├── ICriarVendaUseCase.cs
    ├── IVendaRepository.cs
    ├── IProdutoRepository.cs
    └── IUnitOfWork.cs

GRAGAZDomain/
├── Models/Venda.cs
├── Models/ItemVenda.cs
└── Enums/FormaPagamento.cs

GRAGAZInfrastructure/
├── Data/ApplicationDbContext.cs
└── Repositories/UnitOfWork.cs

tests/GraGasJM.Application.Tests/
└── UnitTest1.cs
```

**Structure Decision**: Usar a arquitetura em camadas existente. A interface alimenta `CriarVendaCommand`; `CriarVendaUseCase` valida, calcula, baixa estoque e grava pela transacao do `IUnitOfWork`. Nao criar camada ou contrato HTTP novo, pois a feature opera dentro do fluxo Blazor Server atual.

## Complexity Tracking

Nenhum desvio da constituicao identificado. Os pontos que precisam de verificacao sao cobertura automatizada e consistencia da baixa de estoque em falhas tecnicas.
