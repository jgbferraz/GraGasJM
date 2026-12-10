# Tasks: Dashboard de Vendas Mensais (005-dashboard-vendas-mensal)

**MVP Scope**: Phases 1–3 (User Story 1 only)
- P13 card functional, water and coal cards show 0
- Demonstrates core concept: monthly sales aggregation by classification

---

## Phase 1: Setup (Shared Infrastructure)

### Domain Enum

- [ ] T001 [P] Create ClassificacaoProduto enum
  - **File**: `GRAGAZDomain\Enums\ClassificacaoProduto.cs`
  - **Description**: Create enum with values: P13, AguaMineral, Carvao. Use `[EnumMember(Value = "...")]` attributes for database values.
  - **Reference**: data-model.md § ClassificacaoProduto enum
  - **Dependencies**: None

### Dependency Injection Setup

- [ ] T002 [P] Update ApplicationDbContext to add Classificacao to Produto
  - **File**: `GRAGAZInfrastructure\Data\ApplicationDbContext.cs`
  - **Description**: Add `.Property(p => p.Classificacao)` to Produto entity mapping. Set nullable and default value per data-model.md.
  - **Reference**: data-model.md § Produto entity changes
  - **Dependencies**: T001

- [ ] T003 [P] Register IRelatorioVendaRepository in DependencyInjection
  - **File**: `GRAGAZApplication\DependencyInjection.cs`
  - **Description**: Add `services.AddScoped<IRelatorioVendaRepository, RelatorioVendaRepository>();` following existing pattern.
  - **Reference**: plan.md § DI Registration
  - **Dependencies**: T001

- [ ] T004 [P] Register ObterTotaisVendasMensaisUseCase in DependencyInjection
  - **File**: `GRAGAZApplication\DependencyInjection.cs`
  - **Description**: Add `services.AddScoped<IObterTotaisVendasMensaisUseCase, ObterTotaisVendasMensaisUseCase>();` following existing pattern.
  - **Dependencies**: T001

---

## Phase 2: Foundational (Blocking Prerequisites)

### EF Core Migration

- [ ] T005 Create EF Core migration for Classificacao column
  - **File**: `GRAGAZInfrastructure\Data\Migrations\AddClassificacaoProduto.cs`
  - **Description**: Create migration that adds `Classificacao` column to `Produtos` table. Run `dotnet ef migrations add AddClassificacaoProduto` and manually edit migration file to set default values per data-model.md. Ensure migration is idempotent and handles legacy products.
  - **Reference**: data-model.md § Migration strategy
  - **Dependencies**: T002

### Repository Interface & Implementation

- [ ] T006 [US1] Create IRelatorioVendaRepository interface
  - **File**: `GRAGAZApplication\Relatorios\IRelatorioVendaRepository.cs`
  - **Description**: Define interface with method: `Task<IEnumerable<VendaMensalPorClassificacao>> ObterTotaisVendasMensaisAsync(int ano, int mes);`. Return type groups total amount by classification for given month/year.
  - **Reference**: contracts/ObterTotaisVendas_QueryResult.json § Result structure
  - **Dependencies**: T001

- [ ] T007 [US1] Implement RelatorioVendaRepository.ObterTotaisVendasMensaisAsync
  - **File**: `GRAGAZInfrastructure\Repositories\RelatorioVendaRepository.cs`
  - **Description**: Implement interface. Query Venda → VendaItem → Produto by Classificacao. Group by Classificacao, sum total value per classification for given month/year. Handle nulls and use datetime filtering per quickstart.md validation scenarios.
  - **Reference**: plan.md § Query logic; contracts/ObterTotaisVendas_QueryResult.json
  - **Dependencies**: T006, T005

### Use Case & Commands

- [ ] T008 [US1] Create ObterTotaisVendasMensaisCommand class
  - **File**: `GRAGAZApplication\Relatorios\ObterTotaisVendasMensaisCommand.cs`
  - **Description**: Create command with properties: `int Ano`, `int Mes`. Add validation: año > 0 && mes between 1–12.
  - **Reference**: plan.md § Command structure
  - **Dependencies**: T001

- [ ] T009 [US1] Create IObterTotaisVendasMensaisUseCase interface
  - **File**: `GRAGAZApplication\Relatorios\IObterTotaisVendasMensaisUseCase.cs`
  - **Description**: Define interface with method: `Task<OperationResult<TotaisVendasMensaisDto>> ExecuteAsync(ObterTotaisVendasMensaisCommand command);`
  - **Reference**: plan.md § Use case interface
  - **Dependencies**: T008

- [ ] T010 [US1] Implement ObterTotaisVendasMensaisUseCase
  - **File**: `GRAGAZApplication\Relatorios\ObterTotaisVendasMensaisUseCase.cs`
  - **Description**: Implement IObterTotaisVendasMensaisUseCase. Validate command, call repository, map to DTO, return OperationResult. Handle exceptions and return appropriate error codes per AGENTS.md.
  - **Reference**: plan.md § Use case implementation; spec.md § Acceptance criteria
  - **Dependencies**: T009, T007, T008

### DTOs & Value Objects

- [ ] T011 [US1] Create TotaisVendasMensaisDto
  - **File**: `GRAGAZApplication\Common\TotaisVendasMensaisDto.cs`
  - **Description**: Create DTO with properties: `int Ano`, `int Mes`, `IEnumerable<VendaPorClassificacaoDto> VendasPorClassificacao`. Use `decimal` for monetary values with precision 18,2 per AGENTS.md.
  - **Reference**: contracts/ObterTotaisVendas_QueryResult.json
  - **Dependencies**: T001

- [ ] T012 [US1] Create VendaPorClassificacaoDto
  - **File**: `GRAGAZApplication\Common\VendaPorClassificacaoDto.cs`
  - **Description**: Create DTO with properties: `string Classificacao`, `decimal TotalVendas`, `int QuantidadeItensVendidos`. Use enums for Classificacao or string mapping from ClassificacaoProduto.
  - **Reference**: contracts/ObterTotaisVendas_QueryResult.json
  - **Dependencies**: T001

---

## Phase 3: User Story 1 (P1) — Gerente acompanha quantidade vendida de P13

### Tests for P13 Classification

- [ ] T013 [US1] Create ObterTotaisVendasMensaisUseCaseTests.cs base class
  - **File**: `tests\GraGasJM.Application.Tests\Relatorios\ObterTotaisVendasMensaisUseCaseTests.cs`
  - **Description**: Create test class with FakeRelatorioVendaRepository. Set up common arrange/act pattern following CriarVendaUseCaseTests.cs structure.
  - **Reference**: spec.md § P1 acceptance criteria; existing test patterns
  - **Dependencies**: T010, T011, T012

- [ ] T014 [US1] Test: Valid monthly aggregation for P13 (single month)
  - **File**: `tests\GraGasJM.Application.Tests\Relatorios\ObterTotaisVendasMensaisUseCaseTests.cs`
  - **Description**: Create test that verifies a single month of P13 sales returns correct total. Assert OperationResult.IsSuccess && TotalVendas > 0 for P13 classification.
  - **Reference**: spec.md § P1 acceptance criteria
  - **Dependencies**: T013

- [ ] T015 [US1] Test: Empty month returns zero for P13
  - **File**: `tests\GraGasJM.Application.Tests\Relatorios\ObterTotaisVendasMensaisUseCaseTests.cs`
  - **Description**: Test that month with no P13 sales returns TotalVendas = 0 for P13 classification. Assert other classifications also present but = 0.
  - **Reference**: spec.md § P1 acceptance criteria
  - **Dependencies**: T013

- [ ] T016 [US1] Test: P13 total excludes other classifications
  - **File**: `tests\GraGasJM.Application.Tests\Relatorios\ObterTotaisVendasMensaisUseCaseTests.cs`
  - **Description**: Test that P13 total only includes P13 items, not agua or carvao. Assert AguaMineral.TotalVendas and Carvao.TotalVendas are separate and not included in P13.
  - **Reference**: spec.md § P1 acceptance criteria
  - **Dependencies**: T013

- [ ] T017 [US1] Test: Date boundaries (month filtering)
  - **File**: `tests\GraGasJM.Application.Tests\Relatorios\ObterTotaisVendasMensaisUseCaseTests.cs`
  - **Description**: Test that only sales in the requested month are included. Create sales in Dec and Jan; query Dec should not include Jan sales.
  - **Reference**: quickstart.md § Validation scenario: Date boundaries
  - **Dependencies**: T013

- [ ] T018 [US1] Test: Invalid command returns error
  - **File**: `tests\GraGasJM.Application.Tests\Relatorios\ObterTotaisVendasMensaisUseCaseTests.cs`
  - **Description**: Test invalid Ano (≤0) and invalid Mes (outside 1–12). Assert OperationResult.IsSuccess == false && ErrorCode set appropriately.
  - **Reference**: spec.md § Error handling
  - **Dependencies**: T013

### UI Implementation for P13

- [ ] T019 [US1] Update Index.razor to call ObterTotaisVendasMensaisUseCase
  - **File**: `GRAGAZBlazor\Pages\Index.razor`
  - **Description**: Inject IObterTotaisVendasMensaisUseCase. In OnInitializedAsync, call with current month/year. Store result in component property.
  - **Reference**: spec.md § P1 UI requirements; plan.md § UI design
  - **Dependencies**: T010

- [ ] T020 [US1] Add P13 sales card to Index.razor
  - **File**: `GRAGAZBlazor\Pages\Index.razor`
  - **Description**: Create card component displaying P13 total sales and quantity. Use Syncfusion card/statistic component. Display "R$ [amount]" and "[quantity] unidades" in Portuguese. Handle loading/error states.
  - **Reference**: plan.md § UI design; spec.md § P1 acceptance criteria
  - **Dependencies**: T019

- [ ] T021 [US1] Add water (Água Mineral) placeholder card to Index.razor
  - **File**: `GRAGAZBlazor\Pages\Index.razor`
  - **Description**: Create card for water sales showing "R$ 0,00" and "0 unidades" initially. Card should be ready for P2 implementation.
  - **Reference**: spec.md § P2 preview; plan.md § UI design
  - **Dependencies**: T019

- [ ] T022 [US1] Add coal (Carvão) placeholder card to Index.razor
  - **File**: `GRAGAZBlazor\Pages\Index.razor`
  - **Description**: Create card for coal sales showing "R$ 0,00" and "0 unidades" initially. Card should be ready for P2 implementation.
  - **Reference**: spec.md § P2 preview; plan.md § UI design
  - **Dependencies**: T019

### Validation & Integration for P1

- [ ] T023 [US1] Run existing tests to ensure no regression
  - **Description**: Execute `dotnet test tests\GraGasJM.Application.Tests\GraGasJM.Application.Tests.csproj`. All existing tests must pass. Focus on Venda-related tests (CriarVendaUseCaseTests, etc.).
  - **Reference**: AGENTS.md § Testing
  - **Dependencies**: T014, T015, T016, T017, T018

- [ ] T024 [US1] Manual smoke test: P13 card displays correct total
  - **Description**: Run application with `dotnet run --project GRAGAZBlazor`. Navigate to Index.razor. Verify P13 card shows correct total sales for current month. Verify water and coal cards show "R$ 0,00".
  - **Reference**: quickstart.md § Validation scenarios
  - **Dependencies**: T020, T021, T022

---

## Phase 4: User Story 2 (P2) — Gerente acompanha água mineral e carvão

### Tests for Water & Coal Classifications

- [ ] T025 [US2] Test: Water (Água Mineral) aggregation
  - **File**: `tests\GraGasJM.Application.Tests\Relatorios\ObterTotaisVendasMensaisUseCaseTests.cs`
  - **Description**: Create test for AguaMineral classification. Verify water-only sales return correct total in AguaMineral DTO. Assert P13 and Carvao = 0 in same response.
  - **Reference**: spec.md § P2 acceptance criteria
  - **Dependencies**: T013

- [ ] T026 [US2] Test: Coal (Carvão) aggregation
  - **File**: `tests\GraGasJM.Application.Tests\Relatorios\ObterTotaisVendasMensaisUseCaseTests.cs`
  - **Description**: Create test for Carvao classification. Verify coal-only sales return correct total in Carvao DTO. Assert P13 and AguaMineral = 0 in same response.
  - **Reference**: spec.md § P2 acceptance criteria
  - **Dependencies**: T013

- [ ] T027 [US2] Test: Mixed classifications in one month
  - **File**: `tests\GraGasJM.Application.Tests\Relatorios\ObterTotaisVendasMensaisUseCaseTests.cs`
  - **Description**: Test month with P13, water, and coal sales. Verify each classification total is correct and independent.
  - **Reference**: spec.md § P2 acceptance criteria
  - **Dependencies**: T013

### UI Enhancement for Water & Coal

- [ ] T028 [US2] Update Index.razor water card with live data
  - **File**: `GRAGAZBlazor\Pages\Index.razor`
  - **Description**: Replace water card placeholder with dynamic data from TotaisVendasMensaisDto.AguaMineral. Display "R$ [amount]" and "[quantity] unidades".
  - **Reference**: spec.md § P2 UI requirements
  - **Dependencies**: T021, T025

- [ ] T029 [US2] Update Index.razor coal card with live data
  - **File**: `GRAGAZBlazor\Pages\Index.razor`
  - **Description**: Replace coal card placeholder with dynamic data from TotaisVendasMensaisDto.Carvao. Display "R$ [amount]" and "[quantity] unidades".
  - **Reference**: spec.md § P2 UI requirements
  - **Dependencies**: T022, T026

- [ ] T030 [US2] Verify Index.razor responsiveness across devices
  - **Description**: Test Index.razor cards on mobile (320px), tablet (768px), and desktop (1920px). All three cards must display legibly and not overflow. Use browser dev tools or Syncfusion responsive design guidelines.
  - **Reference**: spec.md § P2 non-functional requirements
  - **Dependencies**: T028, T029

### Validation & Integration for P2

- [ ] T031 [US2] Run all tests including P1 & P2
  - **Description**: Execute `dotnet test tests\GraGasJM.Application.Tests\GraGasJM.Application.Tests.csproj`. All tests from T014–T027 must pass.
  - **Reference**: AGENTS.md § Testing
  - **Dependencies**: T025, T026, T027

- [ ] T032 [US2] Manual smoke test: All three cards display correct totals
  - **Description**: Run application. Navigate to Index.razor. Verify P13, water, and coal cards all display correct totals for current month. Verify responsiveness.
  - **Reference**: quickstart.md § Validation scenarios
  - **Dependencies**: T028, T029, T030

---

## Phase 5: User Story 3 (P3) — Distinção entre produto cheio e vasilhame vazio

### Classification Migration & Seeding

- [ ] T033 [US3] Migrate legacy products to correct Classificacao values
  - **File**: `GRAGAZInfrastructure\Data\Migrations\AddClassificacaoProduto.cs` (extend)
  - **Description**: Extend migration to set Classificacao based on product name or existing rules. P13 products → P13, water products (20L) → AguaMineral, coal → Carvao. Use `UPDATE Produtos SET Classificacao = ...` based on product naming patterns.
  - **Reference**: data-model.md § Migration strategy; AGENTS.md § Product rules
  - **Dependencies**: T005

- [ ] T034 [US3] Create seed data for classification tests
  - **File**: `tests\GraGasJM.Application.Tests\Relatorios\ObterTotaisVendasMensaisUseCaseTests.cs` (extend)
  - **Description**: Add test helper method to create products with explicit Classificacao values. Include: P13-cheio, P13-vazio (if applicable), Agua20L, Carvao. Store in FakeRelatorioVendaRepository for P3 tests.
  - **Reference**: spec.md § P3 requirements; data-model.md
  - **Dependencies**: T013

### Tests for Classification Distinction

- [ ] T035 [US3] Test: P13 (full) vs. P13 (empty) classification distinction
  - **File**: `tests\GraGasJM.Application.Tests\Relatorios\ObterTotaisVendasMensaisUseCaseTests.cs`
  - **Description**: If distinction exists in data-model.md, verify totals separate P13-cheio and P13-vazio correctly. Otherwise, verify P13 classification does NOT distinguish and reports aggregate.
  - **Reference**: spec.md § P3 acceptance criteria; data-model.md
  - **Dependencies**: T034

- [ ] T036 [US3] Test: Legacy products without Classificacao handled correctly
  - **File**: `tests\GraGasJM.Application.Tests\Relatorios\ObterTotaisVendasMensaisUseCaseTests.cs`
  - **Description**: Test repository behavior when encountering null Classificacao (pre-migration legacy data). Verify query does not crash. Assert behavior matches data-model.md default handling.
  - **Reference**: data-model.md § Null handling
  - **Dependencies**: T034

- [ ] T037 [US3] Test: Classify new products correctly during sale
  - **File**: `tests\GraGasJM.Application.Tests\Relatorios\ObterTotaisVendasMensaisUseCaseTests.cs`
  - **Description**: Create test ensuring new products with explicit Classificacao are included in correct aggregation. Verify CriarVendaUseCase respects product Classificacao.
  - **Reference**: spec.md § P3 acceptance criteria
  - **Dependencies**: T034

### Validation & Integration for P3

- [ ] T038 [US3] Run migration in development database
  - **Description**: Execute `dotnet ef database update` on local SQLite database. Verify Classificacao column added to Produtos table and legacy products migrated. Check gragas.db with SQLite browser if needed.
  - **Reference**: AGENTS.md § Database migration; data-model.md
  - **Dependencies**: T033

- [ ] T039 [US3] Run all tests including P3
  - **Description**: Execute `dotnet test tests\GraGasJM.Application.Tests\GraGasJM.Application.Tests.csproj`. All tests from T014–T037 must pass. Focus on data consistency.
  - **Reference**: AGENTS.md § Testing
  - **Dependencies**: T035, T036, T037

- [ ] T040 [US3] Manual smoke test: Legacy + new products classified correctly
  - **Description**: Run application. Navigate to Index.razor. Verify P13, water, and coal cards display correct totals even if database contains legacy (null Classificacao) products. Cards should not error.
  - **Reference**: quickstart.md § Validation scenarios
  - **Dependencies**: T038, T039

---

## Phase 6: Polish & Cross-Cutting

### Documentation

- [ ] T041 Update project README or feature documentation
  - **Description**: Add section to README.md or create spec/005-dashboard-vendas-mensal/README.md documenting dashboard feature, usage, and limitations. Include screenshots if applicable.
  - **Reference**: spec.md § Feature overview
  - **Dependencies**: T040

### Performance & Optimization

- [ ] T042 [P] Analyze query performance in RelatorioVendaRepository
  - **Description**: Review ObterTotaisVendasMensaisAsync query. Ensure indexes exist on Classificacao, DataVenda (Venda). Consider execution plan. Add database index if necessary.
  - **Reference**: plan.md § Query optimization
  - **Dependencies**: T007

- [ ] T043 [P] Add caching consideration for repeated queries
  - **Description**: Document any caching strategy (or lack thereof) for monthly aggregations. If caching added, verify cache invalidation on new sales.
  - **Reference**: plan.md § Performance considerations
  - **Dependencies**: T010

### Code Cleanup & Quality

- [ ] T044 Run code quality checks
  - **Description**: Execute `dotnet build` and any linters. Fix warnings related to null-safety, naming conventions, or unused code introduced in this feature.
  - **Reference**: AGENTS.md § Code style
  - **Dependencies**: T040

- [ ] T045 Review and document any assumptions or design decisions
  - **File**: `specs\005-dashboard-vendas-mensal\research.md` (extend if needed)
  - **Description**: Document why ClassificacaoProduto is an enum, why use TotaisVendasMensaisDto, any trade-offs in query strategy, and links to spec acceptance criteria.
  - **Reference**: plan.md § Design decisions
  - **Dependencies**: T040

### End-to-End Validation

- [ ] T046 Execute quickstart.md validation scenarios
  - **Description**: Run all scenarios in quickstart.md. Verify dashboard displays correct totals for each test case (edge dates, empty months, mixed classifications, etc.).
  - **Reference**: quickstart.md
  - **Dependencies**: T040

- [ ] T047 Final full test suite run
  - **Description**: Execute `dotnet test tests/GraGasJM.Application.Tests/GraGasJM.Application.Tests.csproj --verbosity normal`. All tests must pass. No regressions in existing functionality.
  - **Reference**: AGENTS.md § Testing; spec.md § Acceptance criteria
  - **Dependencies**: T046

---

## Completion Checklist

**MVP (End of T024)**:
- [ ] ClassificacaoProduto enum created
- [ ] Classificacao column added to Produto via migration
- [ ] ObterTotaisVendasMensaisUseCase implemented and tested
- [ ] RelatorioVendaRepository query implemented
- [ ] P13 card displays monthly total and quantity on Index.razor
- [ ] Water and coal cards show 0
- [ ] All tests from T014–T018 pass
- [ ] Manual smoke test passes (T024)

**Full Feature (End of T047)**:
- [ ] All 47 tasks completed
- [ ] User Story 1 (P1): P13 dashboard complete
- [ ] User Story 2 (P2): Water and coal cards populated
- [ ] User Story 3 (P3): Classification distinction validated
- [ ] All tests pass (T047)
- [ ] Code quality checked (T044)
- [ ] Documentation updated (T041, T045)
- [ ] Quickstart scenarios validated (T046)

---

## Task Dependency Graph (ASCII Reference)

```
T001 (ClassificacaoProduto) → T002, T003, T004, T008, T011, T012
T002 → T005
T003 → Unused until T007
T004 → Unused until T010
T005 → T007
T006 → T007
T007 → T010
T008 → T009, T010
T009 → T010
T010 → T019
T011 → T012
T013 (Test base) → T014–T018, T025–T027, T034–T037
T019 → T020, T021, T022
T020, T021, T022 → T023, T024
T023 → T032
T024 → End of MVP
T025, T026, T027 → T031
T028, T029, T030 → T032
T031 → Unused
T032 → Phase 4 complete
T033 → T038
T034 → T035, T036, T037
T035, T036, T037 → T039
T038, T039 → T040
T040 → T041, T042, T043, T044, T045, T046
T046 → T047
T047 → Feature complete
```

---

**Generated**: 2026-12-10  
**Feature**: 005-dashboard-vendas-mensal  
**MVP Target**: 24 tasks (Phases 1–3)  
**Full Feature**: 47 tasks (Phases 1–6)
