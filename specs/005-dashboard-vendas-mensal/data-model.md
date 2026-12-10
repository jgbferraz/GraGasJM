# Modelo de Dados: Dashboard de Vendas Mensais

**Data**: 2026-12-10  
**Feature**: 005-dashboard-vendas-mensal

## Visão Geral

O dashboard de vendas mensais exige que produtos sejam classificados em uma de seis categorias distintas. Esta classificação é armazenada como um enum no domínio e refletida no banco de dados através de uma nova coluna na tabela `Produtos`.

---

## Novo Enum: ClassificacaoProduto

**Local**: `GRAGAZDomain/Enums/ClassificacaoProduto.cs`

**Propósito**: Distinguir os seis tipos de produtos para cálculos de vendas mensais.

**Valores**:

```csharp
public enum ClassificacaoProduto
{
    [Display(Name = "Gás P13")]
    GasP13 = 1,

    [Display(Name = "Vasilhame P13")]
    VasilhameP13 = 2,

    [Display(Name = "Galão de Água")]
    GalaoDeAgua = 3,

    [Display(Name = "Vasilhame de Água")]
    VasilhameDeAgua = 4,

    [Display(Name = "Saco de Carvão Pequeno")]
    SacoCarvaoP = 5,

    [Display(Name = "Saco de Carvão Grande")]
    SacoCarvaoG = 6
}
```

**Notas**:
- Valores numéricos (1-6) são armazenados no banco; nomes são para código e UI
- Atributo `[Display]` permite rótulos localizáveis em português
- Enum é fechado (não há valores adicionais previstos)
- Classificação é **obrigatória** para todos os produtos

---

## Modificação: Entidade Produto

**Local**: `GRAGAZDomain/Models/Produto.cs`

**Mudanças**:

### Propriedade Nova

```csharp
[Required(ErrorMessage = "A classificação do produto é obrigatória")]
public ClassificacaoProduto Classificacao { get; set; }
```

**Colocação**: Logo após a propriedade `Categoria` (que agrupa por tipo funcional: Combustível, Bebidas, Carvão).

**Significado**:
- `Categoria`: Tipo genérico (Combustível, Bebidas, Carvão) — existente, não muda
- `Classificacao`: Distinção fina (P13 vs. Vasilhame P13) — **nova**, necessária para o dashboard

**Exemplo de relação**:
| Produto | Categoria | Classificacao |
|---------|-----------|---------------|
| Botijão de Gás P13 | Combustível | GasP13 |
| Vasilhame P13 | Combustível | VasilhameP13 |
| Galão de Água Mineral 20L | Bebidas | GalaoDeAgua |
| Vasilhame de Água Retornado | Bebidas | VasilhameDeAgua |
| Saco de Carvão Pequeno | Carvão | SacoCarvaoP |
| Saco de Carvão Grande | Carvão | SacoCarvaoG |

---

## Entidade ItemVenda (Sem Mudanças)

**Local**: `GRAGAZDomain/Models/ItemVenda.cs`

**Situação**: Nenhuma mudança necessária.

**Por quê**: 
- Já contém FK `ProdutoId` que permite acessar `Produto.Classificacao`
- Já contém `Quantidade` que é o valor agregado no dashboard
- Já tem acesso a `Venda.DataVenda` para filtro de período

**Estrutura atual (apenas referência)**:
```csharp
public class ItemVenda
{
    public int Id { get; set; }
    public int VendaId { get; set; }
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    
    public Venda? Venda { get; set; }
    public Produto? Produto { get; set; }
}
```

---

## Entidade Venda (Sem Mudanças)

**Local**: `GRAGAZDomain/Models/Venda.cs`

**Situação**: Nenhuma mudança necessária.

**Por quê**: 
- Já contém `DataVenda` que define o período do mês corrente
- Já tem FK para `ItemVenda` que conecta à classificação via `Produto`
- Nenhuma nova lógica de negócio afeta Venda

**Propriedade Crítica**:
- `DateTime DataVenda`: Define se a venda é incluída no mês corrente

---

## Mapeamento EF Core

**Local**: `GRAGAZInfrastructure/Data/ApplicationDbContext.cs`

**Mudanças no OnModelCreating**:

```csharp
modelBuilder.Entity<Produto>()
    .Property(p => p.Classificacao)
    .HasConversion<string>()  // Armazena como string no SQLite
    .IsRequired();             // Nunca nulo

// Ou alternativa (armazenar como int):
modelBuilder.Entity<Produto>()
    .Property(p => p.Classificacao)
    .HasConversion<int>();    // Armazena como int (1-6)
```

**Decisão**: **Usar `.HasConversion<string>`** para melhor legibilidade no banco de dados durante desenvolvimento.

**Índice Recomendado** (opcional, para performance futura):
```csharp
modelBuilder.Entity<Produto>()
    .HasIndex(p => p.Classificacao)
    .HasName("idx_produto_classificacao");
```

---

## Schema do Banco de Dados (SQLite)

### Coluna Nova em Tabela Produtos

```sql
ALTER TABLE Produtos 
ADD COLUMN Classificacao TEXT NOT NULL DEFAULT 'GasP13';
```

Ou no padrão EF Core Migration:

```csharp
migrationBuilder.AddColumn<string>(
    name: "Classificacao",
    table: "Produtos",
    type: "TEXT",
    nullable: false,
    defaultValue: "GasP13");
```

### Sem Tabelas Novas

- Nenhuma tabela de referência criada
- Enum é armazenado como string ou int
- Relacionamentos não mudam

---

## Seed de Dados (Migração)

**Local**: `ApplicationDbContext.OnModelCreating()` ou arquivo de migração posterior.

**Mapeamento de Produtos Legados**:

Produtos existentes (do seed atual) serão mapeados assim:

```csharp
// Atualizar seed data ao adicionar Classificacao
modelBuilder.Entity<Produto>().HasData(
    new Produto
    {
        Id = 1,
        Nome = "Botijão de Gás P13",
        Categoria = CategoriaProduto.Combustivel,
        Classificacao = ClassificacaoProduto.GasP13,
        Descricao = "Botijão de gás GLP 13kg",
        PrecoVenda = 115.00m,
        PrecoCompra = 90.00m,
        QuantidadeEstoque = 20,
        EstoqueMinimo = 5,
        Ativo = true,
        DataCadastro = /* ... */
    },
    new Produto
    {
        Id = 2,
        Nome = "Galão de Água Mineral 20L",
        Categoria = CategoriaProduto.Bebidas,
        Classificacao = ClassificacaoProduto.GalaoDeAgua,
        // ...
    },
    // ... mais produtos
);
```

**Estratégia para Dados Existentes**:
1. Se banco vazio: seed inicial já inclui Classificacao
2. Se banco com dados: migration SQL mapeia nomes → enums
3. Se produtos sem match: deixar como nulo temporariamente, validar pós-migração

---

## Consulta de Agregação (Referência)

**Para implementação futura** (não faz parte do modelo, apenas referência):

```csharp
// Pseudocódigo: consulta que calcula totais
var hoje = DateTime.UtcNow;
var primeiroDiaDoMes = new DateTime(hoje.Year, hoje.Month, 1);
var ultimoDiaDoMes = primeiroDiaDoMes.AddMonths(1).AddSeconds(-1);

var totais = await context.ItensVenda
    .Where(iv => iv.Venda!.DataVenda >= primeiroDiaDoMes 
             && iv.Venda!.DataVenda <= ultimoDiaDoMes)
    .GroupBy(iv => iv.Produto!.Classificacao)
    .Select(g => new 
    { 
        Classificacao = g.Key, 
        Total = g.Sum(x => x.Quantidade) 
    })
    .ToListAsync();
```

**Por quê está aqui**: Valida que o modelo de dados suporta a agregação necessária.

---

## Validações de Domínio

**Regras obrigatórias**:

1. ✅ Produto.Classificacao nunca é nulo
2. ✅ Classificacao é uma das seis enum values
3. ✅ Produtos existentes são mapeados completamente na migração
4. ✅ ItemVenda.Quantidade > 0 (já existe, não muda)
5. ✅ Venda.DataVenda nunca é nulo (já existe, não muda)

---

## Compatibilidade com Constituição

✅ **Arquitetura**: Padrão de camadas mantido; Classificacao é atributo do domínio  
✅ **Migrations**: Usando EF Core; mudanças rastreáveis  
✅ **Sem Regressão**: Nenhuma entidade ou propriedade existente é removida ou alterada  
✅ **Precisão Monetária**: Nenhuma mudança; decimals mantêm 18,2  

---

## Resumo de Mudanças

| Item | Ação | Arquivo |
|------|------|---------|
| **ClassificacaoProduto enum** | ✨ Criar | `GRAGAZDomain/Enums/ClassificacaoProduto.cs` |
| **Produto.Classificacao** | 🔧 Adicionar | `GRAGAZDomain/Models/Produto.cs` |
| **EF Core Config** | 🔧 Atualizar | `GRAGAZInfrastructure/Data/ApplicationDbContext.cs` |
| **Migration** | ✨ Criar | `GRAGAZInfrastructure/Migrations/[timestamp]_AddProductClassification.cs` |
| **ItemVenda** | ➖ Sem mudança | `GRAGAZDomain/Models/ItemVenda.cs` |
| **Venda** | ➖ Sem mudança | `GRAGAZDomain/Models/Venda.cs` |

