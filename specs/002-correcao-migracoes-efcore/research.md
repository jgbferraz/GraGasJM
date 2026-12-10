# Research: Correção das migrações EF Core

## Decision

Substituir os três `DateTime.Now` em `OnModelCreating` por valores literais
estáticos. Os horários serão iguais aos valores já registrados pela migration
inicial, evitando uma alteração de dados desnecessária no banco.

## Rationale

O EF Core compara o modelo atual com a snapshot da última migration.
`DateTime.Now` gera um valor diferente a cada construção do modelo. Esse
comportamento explica o `PendingModelChangesWarning` durante `Database.Migrate`.

## Alternatives Considered

### Suprimir o warning

Rejeitada. Suprimir o evento ocultaria o problema sem tornar o modelo
determinístico.

### Alterar o seed sem migration

Rejeitada. O modelo e a snapshot ficariam dessincronizados até que uma
migration fosse criada.

### Usar apenas `DateTime.UtcNow`

Rejeitada para este código. Embora seja estável no comportamento de tempo real,
continua sendo calculado dinamicamente e não serve ao `HasData`.

### Usar uma data fixa igual à migration inicial

Aprovada. Preserva os registros existentes e impede variação entre execuções.

## Implementation Notes

- Contexto ativo: `GRAGAZInfrastructure/Data/ApplicationDbContext.cs`
- Migration inicial: `GRAGAZInfrastructure/Migrations/20260608180136_InitialCreate.cs`
- Snapshot atual: `GRAGAZInfrastructure/Migrations/ApplicationDbContextModelSnapshot.cs`
