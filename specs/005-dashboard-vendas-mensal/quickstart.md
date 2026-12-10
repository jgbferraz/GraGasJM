# Guia de Validação: Dashboard de Vendas Mensais

**Data**: 2026-12-10  
**Feature**: 005-dashboard-vendas-mensal

## Visão Geral

Este documento fornece os passos necessários para validar que o Dashboard de Vendas Mensais está funcionando corretamente. Inclui cenários de teste, dados de pré-requisito e critérios de verificação.

---

## Pré-requisitos

Antes de testar o dashboard, confirme:

1. ✅ Projeto compila sem erros: `dotnet build GraGasJM.sln`
2. ✅ Banco de dados foi migrado: `dotnet ef database update`
3. ✅ Produtos existentes foram classificados com enum `ClassificacaoProduto`
4. ✅ Página Index.razor foi atualizada com 3 cards SfCard
5. ✅ Use case `IObterTotaisVendasMensaisUseCase` foi registrado em DI
6. ✅ Repositório `IRelatorioVendaRepository` foi implementado

**Verificação rápida de pré-requisito**:
```powershell
# Terminal: na pasta do projeto
dotnet build GraGasJM.sln
dotnet run --project GRAGAZBlazor/GraGasJM.csproj
# Acesse http://localhost:5000 (ou porta configurada)
```

---

## Dados de Teste Recomendados

Para testar o dashboard, crie ou verifique os seguintes dados no banco:

### Produtos Base (Já Seedados)

| ID | Nome | Classificacao |
|----|------|---------------|
| 1 | Botijão de Gás P13 | GasP13 |
| 2 | Galão de Água Mineral 20L | GalaoDeAgua |
| 3 | Saco de Carvão Pequeno | SacoCarvaoP |
| (outras) | ... | ... |

**Ação**: Confirmar que todos os 6 tipos estão presentes:
- Gás P13
- Vasilhame P13
- Galão de Água
- Vasilhame de Água
- Saco de Carvão Pequeno
- Saco de Carvão Grande

**Verificação SQL** (opcional):
```sql
SELECT DISTINCT Classificacao, COUNT(*) as Quantidade
FROM Produtos
GROUP BY Classificacao
ORDER BY Classificacao;
```

### Vendas de Teste (Período do Mês Corrente)

Crie vendas no mês corrente com as seguintes distribuições:

**Cenário 1: Distribuição Equilibrada**

```
Data: 2026-12-05 (mês corrente)

Venda #1:
  - 10 × Botijão P13 (GasP13)
  - 5 × Vasilhame P13 (VasilhameP13)
  - Total esperado em Dashboard: GasP13=10, VasilhameP13=5

Venda #2:
  - 8 × Galão Água (GalaoDeAgua)
  - 4 × Vasilhame Água (VasilhameDeAgua)
  - Total esperado em Dashboard: GaloesAgua=8, VasilhamesAgua=4

Venda #3:
  - 20 × Carvão Pequeno (SacoCarvaoP)
  - 10 × Carvão Grande (SacoCarvaoG)
  - Total esperado em Dashboard: CarvaoP=20, CarvaoG=10
```

**Resultado esperado após essas vendas**:
- Card 1: Gás P13 vendido = **10** | Vasilhames P13 vendidos = **5**
- Card 2: Galões de Água vendidos = **8** | Vasilhames de Água vendidos = **4**
- Card 3: Sacos de Carvão Pequenos vendidos = **20** | Sacos de Carvão Grandes vendidos = **10**

---

## Cenários de Validação

### Validação 1: Exibição Inicial dos Cards

**Objetivo**: Confirmar que os 3 cards aparecem corretamente na página Index.razor

**Passos**:
1. Abra `http://localhost:5000/` (página inicial)
2. Aguarde carregamento completo
3. Localize os 3 cards na página

**Critérios de Sucesso**:
- ✅ 3 cards SfCard visíveis com títulos em português
- ✅ Card 1: "Botijão de Gás P13" com 2 campos
- ✅ Card 2: "Água Mineral" com 2 campos
- ✅ Card 3: "Carvão" com 2 campos
- ✅ Todos os campos mostram números inteiros (sem casas decimais)

---

### Validação 2: Totais Corretos — Mês com Vendas

**Objetivo**: Validar que os somatórios refletem exatamente o mês corrente

**Passos**:
1. Registre as 3 vendas do "Cenário 1" (Validação 1) usando a UI ou banco
2. Aguarde finalização da persistência
3. Recarregue a página Index.razor (F5)
4. Verifique os valores exibidos

**Critérios de Sucesso**:
- ✅ Card 1 exibe: Gás P13 vendido = **10** e Vasilhames P13 = **5**
- ✅ Card 2 exibe: Galões de Água = **8** e Vasilhames de Água = **4**
- ✅ Card 3 exibe: Carvão Pequeno = **20** e Carvão Grande = **10**

**Validação Alternativa (SQL)**:
```sql
SELECT 
  SUM(CASE WHEN p.Classificacao = 'GasP13' THEN iv.Quantidade ELSE 0 END) as GasP13,
  SUM(CASE WHEN p.Classificacao = 'VasilhameP13' THEN iv.Quantidade ELSE 0 END) as VasilhameP13,
  -- ... outros casos
FROM ItemVenda iv
JOIN Produto p ON iv.ProdutoId = p.Id
JOIN Venda v ON iv.VendaId = v.Id
WHERE v.DataVenda >= '2026-12-01' AND v.DataVenda < '2027-01-01';
```

Deve retornar exatamente os valores esperados.

---

### Validação 3: Sem Vendas no Período

**Objetivo**: Validar que o sistema exibe 0 quando não há vendas em uma categoria

**Passos**:
1. Crie um novo banco de dados (ou limpe as vendas do mês corrente)
2. Acesse `http://localhost:5000/`
3. Verifique os valores exibidos nos 3 cards

**Critérios de Sucesso**:
- ✅ Todos os 6 campos exibem **0**
- ✅ Nenhuma mensagem de erro
- ✅ Cards mantêm layout normal (não contraem nem inchão)

---

### Validação 4: Exclusão de Mês Anterior

**Objetivo**: Validar que vendas do mês anterior não são incluídas

**Passos**:
1. No banco, insira uma venda com `DataVenda = 2026-11-30 10:00:00` (mês anterior)
   - 50 × Gás P13
2. Insira uma venda com `DataVenda = 2026-12-05 14:00:00` (mês corrente)
   - 30 × Gás P13
3. Acesse `http://localhost:5000/`

**Critérios de Sucesso**:
- ✅ Card 1 exibe Gás P13 vendido = **30** (apenas a venda de dezembro)
- ✅ Venda de novembro não está incluída no somatório

**Validação com SQL**:
```sql
-- Deve retornar 30, não 80
SELECT SUM(iv.Quantidade)
FROM ItemVenda iv
JOIN Produto p ON iv.ProdutoId = p.Id
JOIN Venda v ON iv.VendaId = v.Id
WHERE p.Classificacao = 'GasP13'
  AND v.DataVenda >= '2026-12-01'
  AND v.DataVenda < '2027-01-01';
```

---

### Validação 5: Inclusão da Primeira Data do Mês

**Objetivo**: Validar que vendas às 00:00:00 do 1º dia são incluídas

**Passos**:
1. Insira uma venda com `DataVenda = 2026-12-01 00:00:00` (exatamente meia-noite)
   - 1 × Gás P13
2. Acesse `http://localhost:5000/` (ou recarregue)

**Critérios de Sucesso**:
- ✅ Venda de 2026-12-01 00:00:00 é incluída no somatório
- ✅ Card 1 reflete este adicional de 1 unidade

---

### Validação 6: Exclusão de Mês Seguinte

**Objetivo**: Validar que vendas do próximo mês não são incluídas

**Passos**:
1. Insira uma venda com `DataVenda = 2027-01-01 00:00:00` (próximo mês)
   - 100 × Gás P13
2. Insira uma venda com `DataVenda = 2026-12-31 23:59:59` (último segundo de dezembro)
   - 50 × Gás P13
3. Acesse `http://localhost:5000/`

**Critérios de Sucesso**:
- ✅ Venda de janeiro (2027-01-01) não está incluída
- ✅ Venda de 2026-12-31 23:59:59 está incluída
- ✅ Card 1 exibe Gás P13 vendido = **50** (não 150)

---

### Validação 7: Distinção Entre Produtos Similares

**Objetivo**: Validar que "Gás P13" e "Vasilhame P13" são contabilizados separadamente

**Passos**:
1. Insira duas vendas no mês corrente:
   - Venda A: 100 × Botijão P13 (GasP13)
   - Venda B: 60 × Vasilhame P13 (VasilhameP13)
2. Recarregue a página Index.razor

**Critérios de Sucesso**:
- ✅ Card 1 exibe: Gás P13 vendido = **100**
- ✅ Card 1 exibe: Vasilhames P13 vendidos = **60**
- ✅ Os dois valores são distintos e nunca se confundem

---

### Validação 8: Responsividade em Diferentes Tamanhos

**Objetivo**: Validar que os 3 cards se adaptam ao tamanho da tela

**Passos**:
1. Acesse `http://localhost:5000/` em um navegador
2. Abra o DevTools (F12)
3. Teste em diferentes viewports:

   a) **Desktop** (1920×1080):
      - Recolha o DevTools (F12 novamente)
      - Verifique que os 3 cards aparecem lado a lado em uma linha

   b) **Tablet** (768×1024):
      - Redimensione a janela ou use a view de tablet no DevTools
      - Verifique que os cards se reorganizam (ex: 2 cards + 1 card em 2 linhas)

   c) **Mobile** (375×667):
      - Use a view de mobile no DevTools
      - Verifique que os cards aparecem em uma coluna (1 card por linha)

**Critérios de Sucesso**:
- ✅ Desktop: 3 cards lado a lado (ou conforme Bootstrap col-lg-4)
- ✅ Tablet: 2 cards em primeira linha, 1 em segunda (ou conforme col-md-6)
- ✅ Mobile: 1 card por linha (ou conforme col-sm-12)
- ✅ Sem quebra de layout, scroll horizontal ou truncamento de texto

---

### Validação 9: Atualização ao Recarregar

**Objetivo**: Validar que dados novos aparecem ao recarregar a página

**Passos**:
1. Acesse `http://localhost:5000/`
2. Anote os valores dos cards
3. Em outra aba ou outro cliente, registre uma nova venda (ex: 10 × Gás P13)
4. Volte à página anterior e recarregue (F5)
5. Verifique os novos valores

**Critérios de Sucesso**:
- ✅ Após recarregar, Card 1 exibe o novo total (anterior + 10)
- ✅ Sem necessidade de fechar/abrir a página
- ✅ Dados refletem estado atual do banco

---

### Validação 10: Sem Produtos com Classificação Nula

**Objetivo**: Validar que produtos sem classificação não causam erro

**Passos**:
1. No banco, crie um produto sem classificação (Classificacao = NULL):
   ```sql
   INSERT INTO Produtos (Nome, Categoria, Classificacao, ...)
   VALUES ('Teste Nulo', 1, NULL, ...);
   ```
2. Venda 5 unidades deste produto
3. Acesse `http://localhost:5000/`

**Critérios de Sucesso**:
- ✅ Dashboard carrega sem erro
- ✅ Totais dos 6 cards refletem apenas produtos classificados
- ✅ 5 unidades do produto "Teste Nulo" não aparecem em nenhum card
- ✅ Logs da aplicação registram aviso sobre produto não classificado (opcional)

---

## Verificação de Responsabilidade das Camadas

### Camada Domain

✅ **ClassificacaoProduto enum** definido  
✅ **Produto.Classificacao** é propriedade obrigatória  
✅ Nenhuma lógica de agregação aqui (apenas armazena classificação)

**Teste Rápido**:
```csharp
var produto = new Produto { 
    Classificacao = ClassificacaoProduto.GasP13 
};
Assert.Equal(ClassificacaoProduto.GasP13, produto.Classificacao);
```

### Camada Infrastructure

✅ **EF Core** mapeia `Classificacao` como coluna no banco  
✅ **IRelatorioVendaRepository** implementa query GROUP BY  
✅ **Migration** adiciona coluna com valores iniciais

**Teste Rápido**:
```csharp
// Verificar que a query retorna dados corretos
var totais = await relatorioRepo.ObterTotaisVendasMesCorrenteAsync();
Assert.NotNull(totais);
```

### Camada Application

✅ **IObterTotaisVendasMensaisUseCase** orquestra a consulta  
✅ **TotaisVendasMensaisDto** estrutura a resposta  
✅ **OperationResult<T>** envolve sucesso/erro

**Teste Rápido**:
```csharp
var resultado = await useCase.ExecuteAsync(new ObterTotaisVendasMensaisCommand());
Assert.True(resultado.Success);
Assert.NotNull(resultado.Data);
```

### Camada Blazor

✅ **Index.razor** não acessa DbContext diretamente  
✅ **OnInitializedAsync** chama o use case  
✅ **3 cards SfCard** exibem os 6 valores

**Teste Rápido**:
```csharp
// Verificar que a página carrega sem exceção
// (testes de integração Blazor dependem de rig de teste)
```

---

## Checklist de Aceitação

| Critério | Validado | Data |
|----------|----------|------|
| RF-001: 6 classificações existem | ☐ | _____ |
| RF-002: Período do mês definido corretamente | ☐ | _____ |
| RF-003: Totais agregados por categoria | ☐ | _____ |
| RF-004: Card P13 com 2 campos | ☐ | _____ |
| RF-005: Card Água com 2 campos | ☐ | _____ |
| RF-006: Card Carvão com 2 campos | ☐ | _____ |
| RF-007: Exibição de zero sem erro | ☐ | _____ |
| RF-008: Formato inteiro (sem decimais) | ☐ | _____ |
| RF-009: Responsividade (desktop/tablet/mobile) | ☐ | _____ |
| RF-010: Dados atualizados ao recarregar | ☐ | _____ |
| RF-011: Conformidade arquitetural (sem DbContext em Blazor) | ☐ | _____ |
| AC-001: Produtos mapeados para 6 classificações | ☐ | _____ |
| AC-002–AC-007: Somas por classificação corretas | ☐ | _____ |
| AC-008: Mês sem vendas retorna 0 | ☐ | _____ |
| AC-009: Primeira data do mês incluída | ☐ | _____ |
| AC-010: Mês anterior excluído | ☐ | _____ |
| AC-011: Próximo mês excluído | ☐ | _____ |
| AC-012: Reatividade ao recarregar | ☐ | _____ |
| AC-013: SfCard mantido | ☐ | _____ |
| AC-014: Responsividade mantida | ☐ | _____ |

---

## Troubleshooting

### Problema: Cards não aparecem na página

**Possíveis causas**:
- Use case não foi registrado em DI
- Repository não foi implementado
- Classificacao ainda é nula em alguns produtos

**Solução**:
1. Verificar `GRAGAZApplication/DependencyInjection.cs` — use case registrado?
2. Verificar `GRAGAZInfrastructure/DependencyInjection.cs` — repositório registrado?
3. Verificar banco de dados — todos os produtos têm Classificacao?

---

### Problema: Totais incorretos

**Possíveis causas**:
- Query não filtra período corretamente
- GROUP BY não agrega por Classificacao
- Produtos sem Classificacao interferem

**Solução**:
1. Executar query SQL de validação (ver seção "Validação 2")
2. Verificar lógica de período em `ObterTotaisVendasMesCorrenteAsync()`
3. Adicionar WHERE para excluir Classificacao nula

---

### Problema: Valores negativos aparecem

**Possíveis causas**:
- Anomalia nos dados (quantidade negativa em ItemVenda)
- Lógica de retorno de vasilhame (desconta do total?)

**Solução**:
1. Verificar se sistema permite quantidades negativas em ItemVenda
2. Confirmar que "vasilhame" é classificação separada, não dedução

---

## Próximas Etapas Após Validação

1. ✅ Todas as validações passam → Feature considerada **PRONTA**
2. → Executar testes automatizados de integração
3. → Revisar em homologação (produção-like)
4. → Deploy para produção

