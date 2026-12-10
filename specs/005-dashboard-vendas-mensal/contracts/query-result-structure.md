# Contrato de Dados: Resultado de Consulta de Totais Mensais

**Data**: 2026-12-10  
**Feature**: 005-dashboard-vendas-mensal

## Visão Geral

Este documento descreve o formato dos dados retornados pela consulta de totais de vendas mensais, que é utilizado pela página Index.razor para exibir os três cards informativos.

---

## Estrutura de Resposta

### Tipo Retornado: `TotaisVendasMensaisDto`

**Localização**: `GRAGAZApplication/Relatorios/Dtos/TotaisVendasMensaisDto.cs`

**Formato**: Record imutável (C# 9+)

```csharp
public record TotaisVendasMensaisDto(
    int GasP13Vendido,
    int VasilhameP13Vendido,
    int GaloesAguaVendidos,
    int VasilhamesAguaVendidos,
    int CarvaosPequenosVendidos,
    int CarvaosGrandesVendidos,
    DateTime MesReferencia
);
```

---

## Descrição de Campos

| Campo | Tipo | Descrição | Intervalo | Exemplo |
|-------|------|-----------|-----------|---------|
| `GasP13Vendido` | `int` | Quantidade total de botijões P13 (cheios/novos) vendidos no mês | ≥ 0 | 50 |
| `VasilhameP13Vendido` | `int` | Quantidade total de vasilhames P13 (vazios/retornados) vendidos no mês | ≥ 0 | 30 |
| `GaloesAguaVendidos` | `int` | Quantidade total de galões de água (cheios/novos) vendidos no mês | ≥ 0 | 25 |
| `VasilhamesAguaVendidos` | `int` | Quantidade total de vasilhames de água (vazios/retornados) vendidos no mês | ≥ 0 | 15 |
| `CarvaosPequenosVendidos` | `int` | Quantidade total de sacos de carvão pequenos vendidos no mês | ≥ 0 | 100 |
| `CarvaosGrandesVendidos` | `int` | Quantidade total de sacos de carvão grandes vendidos no mês | ≥ 0 | 45 |
| `MesReferencia` | `DateTime` | Data referência do mês consultado (sempre 1º dia, 00:00:00) | Válida | 2026-12-01 00:00:00 |

---

## Mapeamento para Cards da UI

### Card 1: Botijão de Gás P13

**Exibe**:
- Campo 1: "Gás P13 vendido: `{GasP13Vendido}`"
- Campo 2: "Vasilhames P13 vendidos: `{VasilhameP13Vendido}`"

### Card 2: Água Mineral

**Exibe**:
- Campo 1: "Galões de Água vendidos: `{GaloesAguaVendidos}`"
- Campo 2: "Vasilhames de Água vendidos: `{VasilhamesAguaVendidos}`"

### Card 3: Carvão

**Exibe**:
- Campo 1: "Sacos de Carvão Pequenos vendidos: `{CarvaosPequenosVendidos}`"
- Campo 2: "Sacos de Carvão Grandes vendidos: `{CarvaosGrandesVendidos}`"

---

## Envolvente: OperationResult

**Formato**: O contrato acima é embrulhado em `OperationResult<TotaisVendasMensaisDto>`

**Estrutura**:

```csharp
public class OperationResult<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? ErrorMessage { get; set; }
    public ErrorCode? ErrorCode { get; set; }
}
```

### Caso de Sucesso

```json
{
  "Success": true,
  "Data": {
    "GasP13Vendido": 50,
    "VasilhameP13Vendido": 30,
    "GaloesAguaVendidos": 25,
    "VasilhamesAguaVendidos": 15,
    "CarvaosPequenosVendidos": 100,
    "CarvaosGrandesVendidos": 45,
    "MesReferencia": "2026-12-01T00:00:00Z"
  },
  "ErrorMessage": null,
  "ErrorCode": null
}
```

### Caso de Erro

```json
{
  "Success": false,
  "Data": null,
  "ErrorMessage": "Erro ao consultar vendas do mês",
  "ErrorCode": "DatabaseError"
}
```

---

## Regras de Validação

### Entrada (Implícita)

- Nenhuma entrada necessária; sempre consulta o mês corrente do `DateTime.UtcNow`

### Saída (Garantias)

1. ✅ Todos os 6 campos são ≥ 0
2. ✅ Nenhum campo é nulo
3. ✅ `MesReferencia` é sempre o 1º dia do mês, às 00:00:00 (hora UTC)
4. ✅ Se nenhuma venda no mês, todos os campos são `0` (nunca nulos)
5. ✅ Valores refletem somatório correto de `ItemVenda.Quantidade`

---

## Exemplos de Resposta

### Exemplo 1: Mês com Vendas

**Mês**: Dezembro 2026 | **Data de Query**: 2026-12-10

```csharp
new TotaisVendasMensaisDto(
    GasP13Vendido: 150,
    VasilhameP13Vendido: 80,
    GaloesAguaVendidos: 60,
    VasilhamesAguaVendidos: 40,
    CarvaosPequenosVendidos: 200,
    CarvaosGrandesVendidos: 90,
    MesReferencia: new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc)
)
```

### Exemplo 2: Mês sem Vendas

**Mês**: Novembro 2026 | **Data de Query**: 2026-11-01 (primeira hora do mês)

```csharp
new TotaisVendasMensaisDto(
    GasP13Vendido: 0,
    VasilhameP13Vendido: 0,
    GaloesAguaVendidos: 0,
    VasilhamesAguaVendidos: 0,
    CarvaosPequenosVendidos: 0,
    CarvaosGrandesVendidos: 0,
    MesReferencia: new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc)
)
```

### Exemplo 3: Vendas Apenas de Algumas Categorias

**Mês**: Janeiro 2026 | **Realidade**: Vendidos apenas P13 e Água

```csharp
new TotaisVendasMensaisDto(
    GasP13Vendido: 25,
    VasilhameP13Vendido: 10,
    GaloesAguaVendidos: 15,
    VasilhamesAguaVendidos: 5,
    CarvaosPequenosVendidos: 0,     // ← Nenhuma venda
    CarvaosGrandesVendidos: 0,       // ← Nenhuma venda
    MesReferencia: new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
)
```

---

## Interpretação de Valores Nulos

**Nenhum campo é nulo**.

| Situação | Resultado |
|----------|-----------|
| Nenhuma venda de P13 no mês | `GasP13Vendido = 0` |
| Banco de dados offline | `OperationResult.Success = false` com mensagem de erro |
| Classificação de produto ausente | Campo correspondente exclui esse produto (0 no somatório) |

---

## Precisão e Formato

- **Formato de Quantidade**: Inteiro (sem casas decimais)
- **Formato de Data**: ISO 8601 em UTC (ex: `2026-12-01T00:00:00Z`)
- **Sem Localização**: Nenhuma formatação específica de locale (pt-BR, etc.); dados brutos são processados na UI

---

## Integração com Use Case

**Interface**:

```csharp
public interface IObterTotaisVendasMensaisUseCase
{
    Task<OperationResult<TotaisVendasMensaisDto>> ExecuteAsync(
        ObterTotaisVendasMensaisCommand command);
}
```

**Comando de Entrada**:

```csharp
public record ObterTotaisVendasMensaisCommand
{
    // Vazio ou contendo opcionalmente ano/mês
    // Para versão inicial: sempre consulta mês corrente
}
```

**Fluxo**:
1. Blazor chama `IObterTotaisVendasMensaisUseCase.ExecuteAsync()`
2. Use case consulta repositório de vendas
3. Repositório agrega por `Produto.Classificacao`
4. Use case monta `TotaisVendasMensaisDto`
5. Retorna `OperationResult<TotaisVendasMensaisDto>`
6. Blazor exibe os 6 valores nos 3 cards

---

## Responsabilidade de Derivação

**Quem calcula os totais**: `IRelatorioVendaRepository.ObterTotaisVendasMesCorrenteAsync()`

**Quem formata**: `IObterTotaisVendasMensaisUseCase` monta o DTO a partir dos dados do repositório

**Quem exibe**: `Index.razor` (Blazor) consome o DTO e renderiza os cards

---

## Notas de Implementação

1. **Imutabilidade**: Record garante que não pode ser modificado após criação
2. **Serialização**: Se usado em API REST, `System.Text.Json` pode serializar records diretamente
3. **Testabilidade**: Record simplifica setup em testes (sem getters/setters complexos)
4. **Performance**: Sem queries N+1; agregação é feita em uma única query GROUP BY

