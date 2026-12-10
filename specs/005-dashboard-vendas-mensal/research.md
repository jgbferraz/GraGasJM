# Pesquisa e Esclarecimentos: Dashboard de Vendas Mensais

**Data**: 2026-12-10  
**Feature**: 005-dashboard-vendas-mensal

## Decisões Técnicas Resolvidas

### 1. Classificação de Produtos: Enum vs. Tabela de Referência

**Questão**: Como armazenar as seis classificações (P13, Vasilhame P13, Galão de Água, etc.)?

**Análise**:
- **Opção A**: Enum no domínio (`ClassificacaoProduto`)
  - ✅ Domínio conhece todas as 6 categorias
  - ✅ Sem queries JOIN desnecessárias
  - ✅ Consistente com enum `CategoriaProduto` existente
  - ✅ Facilita migração de produtos existentes
  - ❌ Classificações não podem ser alteradas em tempo de execução
  
- **Opção B**: Tabela de referência (Classificacao)
  - ✅ Flexibilidade futura
  - ✅ Possível rastreamento de mudanças
  - ❌ Complexidade adicional (FK em Produto)
  - ❌ Lógica de negócio se espalha em dados
  
**Decisão**: **ENUM `ClassificacaoProduto`** no domínio.

**Justificativa**:
- As 6 classificações são fixas e bem-definidas na especificação
- Padrão coerente com `CategoriaProduto` existente
- Simplifica queries de agregação
- Menor overhead no banco de dados
- Facilita type-safety em C#

---

### 2. Organização do Novo Caso de Uso

**Questão**: Onde organizar o caso de uso `ObterTotaisVendasMensaisUseCase`?

**Análise**:
- **Estrutura atual**: `GRAGAZApplication/Vendas` contém `CriarVendaUseCase`
- **Escopo**: Consulta de vendas do mês corrente por classificação
- **Padrão**: Casos de uso em Application, agrupados por domínio

**Decisão**: **Nova pasta `GRAGAZApplication/Relatorios`**

**Justificativa**:
- Consulta/relatório é diferente de criação de venda (CriarVendaUseCase)
- Facilita reutilização se houver outros relatórios no futuro
- Separa conceitos: "operações de venda" vs. "análises de venda"
- Mantém organização limpa à medida que o projeto cresce

**Estrutura**:
```
GRAGAZApplication/
├── Vendas/
│   ├── CriarVendaUseCase.cs
│   ├── ...
├── Relatorios/
│   ├── ObterTotaisVendasMensaisUseCase.cs
│   ├── IObterTotaisVendasMensaisUseCase.cs
└── ...
```

---

### 3. Interface e Contrato

**Questão**: Como estruturar a interface e o objeto retornado?

**Decisão**: 
- Interface: `IObterTotaisVendasMensaisUseCase`
- Comando de entrada: `ObterTotaisVendasMensaisCommand` (vazio ou contendo mês/ano opcionais)
- Resposta: `OperationResult<TotaisVendasMensaisDto>`

**Estrutura TotaisVendasMensaisDto**:
```csharp
public record TotaisVendasMensaisDto(
    int GasP13Vendido,
    int VasilhameP13Vendido,
    int GaloesAguaVendidos,
    int VasilhamesAguaVendidos,
    int CarvaosPequenosVendidos,
    int CarvaosGrandesVendidos,
    DateTime MesReferencia  // Primeiro dia do mês consultado
);
```

**Justificativa**:
- Record é imutável e ideal para DTOs
- Nomes descritivos refletem a especificação
- Inclui referência do mês para evitar ambiguidade
- Retorna 6 valores distintos que a UI precisa

---

### 4. Consulta de Dados: Repositório vs. Query Specializada

**Questão**: Como buscar os dados do banco? Usar repositório ou query direta?

**Análise**:
- **Opção A**: Usar `IVendaRepository` existente
  - ✅ Padrão atual
  - ✅ Encapsulação
  - ❌ Pode exigir muitas queries sequenciais
  
- **Opção B**: Query especializada em repositório novo
  - ✅ Otimização: uma query com GROUP BY
  - ✅ Encapsulação clara
  - ✅ Facilita testes
  - ✅ Desacopla Blazor da complexidade de agregação

**Decisão**: **Nova interface `IRelatorioVendaRepository`** com método:
```csharp
Task<TotaisVendidosPorClassificacao> ObterTotaisVendasMesCorrenteAsync();
```

**Justificativa**:
- Query única + eficiente com GROUP BY
- Responsabilidade bem delimitada
- Facilita cache futuro se necessário
- Reutilizável por outros casos de uso de relatório

---

### 5. Período do Mês Corrente: Implementação de Data/Hora

**Questão**: Como calcular "mês corrente" com precisão de segundo?

**Decisão**: 
- **Início**: `DateTime.UtcNow.AddDays(-DateTime.UtcNow.Day + 1).Date` (00:00:00 do dia 1)
- **Fim**: `DateTime.UtcNow.AddMonths(1).AddDays(-DateTime.UtcNow.AddMonths(1).Day + 1).Date.AddDays(-1).AddHours(23).AddMinutes(59).AddSeconds(59)` (23:59:59 do último dia)

**OU mais legível**:
```csharp
var hoje = DateTime.UtcNow;
var primeiroDiaDoMes = new DateTime(hoje.Year, hoje.Month, 1, 0, 0, 0);
var ultimoDiaDoMes = primeiroDiaDoMes.AddMonths(1).AddSeconds(-1);
```

**Justificativa**:
- Precisão de segundo conforme RF-002
- UTC evita ambiguidades de fuso horário
- Reutilizável em toda a lógica de período

---

### 6. Integração com Classificações: Migração de Dados Legados

**Questão**: Como mapear produtos existentes para uma das 6 classificações?

**Decisão**: **Migração EF Core + seed data na migration**

**Estratégia**:
1. Adicionar coluna `Classificacao` em Produto (nullable inicialmente)
2. Migration SQL ou C# para mapear nomes existentes → enum valores
3. Seed/migration atualizar registros conhecidos:
   - "Botijão de Gás P13" → `ClassificacaoProduto.GasP13`
   - "Vasilhame P13" → `ClassificacaoProduto.VasilhameP13`
   - Etc.
4. Validação: produtos sem classificação aparecem em log de migração

**Justificativa**:
- Rastreabilidade via EF Core Migrations
- Pode ser auditada e revertida se necessário
- Dados históricos preservados
- Fácil validação pós-migração

---

### 7. Padrão Visual: Responsividade e Componentes

**Questão**: Como estruturar os 3 cards responsivos?

**Decisão**: 
- Manter `SfCard` do Syncfusion (conforme RF-009)
- Usar Bootstrap grid: `col-lg-4 col-md-6 col-sm-12`
- Cada card contém 2 campos internos

**Estrutura por card**:
```html
<div class="row">
    <div class="col-lg-4 col-md-6 col-sm-12">
        <SfCard>
            <div class="card-header">Botijão de Gás P13</div>
            <div class="card-content">
                <div>Gás P13 vendido: <strong>50</strong></div>
                <div>Vasilhames P13 vendidos: <strong>30</strong></div>
            </div>
        </SfCard>
    </div>
    <!-- Cards 2 e 3 -->
</div>
```

**Justificativa**:
- Alinha com CSS existente no projeto
- Syncfusion SfCard mantém estilo consistente
- Bootstrap garante responsividade sem código adicional

---

### 8. Atualização de Dados: Sem Cache

**Questão**: Dados são consultados apenas ao carregar ou há refresh automático?

**Decisão**: **Consulta ao carregar (RF-010)**
- `OnInitializedAsync` chama o caso de uso
- Sem WebSocket, polling ou SignalR
- Usuário recarrega página para ver vendas novas

**Justificativa**:
- Especificação explícita: "Sempre que a página Index.razor é carregada"
- Simplicidade: sem dependências de comunicação real-time
- Performance: query executada uma vez por visita
- Consistência: sempre reflete estado atual do banco

---

### 9. Tratamento de Erros e Casos Negativos

**Questão**: Como lidar com falhas de query ou produtos não classificados?

**Decisão**:

| Cenário | Tratamento |
|---------|-----------|
| Produto sem classificação | Excluído do somatório (logging em aplicação) |
| Query falha (banco offline) | `OperationResult.Failure()` retorna erro; Blazor exibe mensagem genérica |
| DataVenda nula (dados legados) | Venda excluída da query (WHERE DataVenda IS NOT NULL) |
| Nenhuma venda no mês | Todos 6 campos exibem **0** |
| Quantidade negativa (anomalia) | Incluída no somatório (reflete realidade do banco) |

**Justificativa**:
- Especificação precisa (CN-001 a CN-005)
- Falhas não travam a UI; erros apresentados ao usuário
- Dados anômalos refletem realidade (não mascaramos problemas)

---

### 10. Testes e Validação

**Questão**: Como validar que os totais estão corretos?

**Decisão**: 
- **Testes unitários**: Mock do repositório com dados conhecidos
- **Testes de integração**: SQLite in-memory com seed de 20 vendas de teste
- **Testes de período**: Vendas em 1º dia vs. 31º dia vs. mês anterior

**Cenários**:
1. ✅ Vendas do mês incluídas, mês anterior/seguinte excluídas
2. ✅ Classificações separadas: "Gás P13" ≠ "Vasilhame P13"
3. ✅ Mês sem vendas retorna 0 em todos os 6 campos
4. ✅ Recarregar página reflete vendas novas

**Justificativa**:
- Cobertura de critérios de aceitação (AC-001 a AC-014)
- Facilita regressão futura
- Valida agregação correta

---

## Stack Técnico Confirmado

| Aspecto | Escolha | Razão |
|--------|--------|-------|
| **Linguagem** | C# / .NET 10 | Existente no projeto |
| **UI Framework** | Blazor Server | Existente no projeto |
| **Banco** | SQLite + EF Core | Existente no projeto |
| **Componentes** | Syncfusion SfCard | Existente no projeto |
| **CSS Grid** | Bootstrap + inline | Existente no projeto |
| **Padrão de Dados** | Enum ClassificacaoProduto | Nova adição |
| **Padrão de Código** | UseCase + OperationResult | Existente no projeto |

---

## Dependências e Integração

### Tabelas Afetadas
1. **Produto** (adicionar coluna `Classificacao` do tipo `ClassificacaoProduto`)
2. **Venda** (apenas leitura de DataVenda)
3. **ItemVenda** (apenas leitura de Quantidade)

### Arquivos a Criar/Modificar
- **Domain**: Novo enum `ClassificacaoProduto.cs`
- **Application**: Nova pasta `Relatorios/` com use case
- **Infrastructure**: Novo repositório `IRelatorioVendaRepository`
- **Blazor**: Atualizar `Index.razor` com 3 cards
- **Migrations**: Nova migração EF Core para Classificacao

### Dependências Externas
- Nenhuma dependência nova
- Usa componentes e padrões existentes

---

## Riscos e Mitigações

| Risco | Probabilidade | Impacto | Mitigação |
|------|--------------|--------|-----------|
| Produtos sem classificação | Média | Baixo | Validação pós-migração, logging |
| Performance com muitas vendas | Baixa | Médio | Query com GROUP BY, índice em (DataVenda, ClassificacaoProduto) |
| Fuso horário (Hora local vs. UTC) | Baixa | Médio | Usar `DateTime.UtcNow` ou `DateTime.Now` conforme política do projeto |
| Cache obsoleto em sessão | Muito Baixa | Médio | RF-010 garante sem cache |

---

## Próximos Passos (Implantação)

1. ✅ Pesquisa (este documento)
2. → Design (data-model.md, contracts/, quickstart.md)
3. → Tasks (tasks.md com subtarefas ordenadas)
4. → Implementação (seguindo tasks.md)

