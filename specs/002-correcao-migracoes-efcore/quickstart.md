# Quickstart: Correção das migrações EF Core

## Pré-requisitos

- .NET 10 instalado.
- Solução restaurada.
- Banco SQLite localizado em `GRAGAZBlazor/App_Data/gragas.db`.
- Pacote EF Core Tools disponível no ambiente.

## Criar a migração

Na raiz da solução:

```powershell
dotnet ef migrations add CorrigirSeedProdutos `
  --project GRAGAZInfrastructure/GraGasJM.Infrastructure.csproj `
  --startup-project GRAGAZBlazor/GraGasJM.csproj `
  --context ApplicationDbContext `
  --output-dir Migrations
```

Antes de aplicar, revisar o diff da migration e confirmar que não há mudança
de schema ou relação fora do objetivo.

## Validar modelo pendente

```powershell
dotnet ef migrations has-pending-model-changes `
  --project GRAGAZInfrastructure/GraGasJM.Infrastructure.csproj `
  --startup-project GRAGAZBlazor/GraGasJM.csproj `
  --context ApplicationDbContext
```

Resultado esperado: nenhum modelo pendente.

## Validar build e inicialização

```powershell
dotnet build GraGasJM.sln
dotnet run --project GRAGAZBlazor/GraGasJM.csproj
```

Resultado esperado:

- Build concluído sem erros.
- Aplicação abre a tela inicial.
- Nenhum `PendingModelChangesWarning` é lançado.
- Os três produtos seed não são duplicados.
