# Dashboard de Vendas Mensais

## Estado

Especificação pronta para revisão.

**Data**: 2026-12-10

## Objetivo

Exibir o volume de produtos vendidos no mês atual através de três cards informativos na página inicial, fornecendo ao gerente visibilidade rápida sobre o desempenho de vendas de cada categoria de produto.

## Contexto

Atualmente, a página inicial (Index.razor) exibe três cards que mostram informações de estoque atual. Estes cards devem ser substituídos por cards que mostram quantidades vendidas no mês corrente, permitindo ao usuário acompanhar o desempenho de vendas de forma imediata e sem necessidade de navegação adicional.

## Requisitos Funcionais

### RF-001: Classificação de Produtos

Seis tipos distintos de produtos devem ser classificados explicitamente:

1. Gás P13 (botijão cheio/novo)
2. Vasilhame P13 (botijão vazio/retornado)
3. Galão de Água (galão cheio/novo)
4. Vasilhame de Água (galão vazio/retornado)
5. Saco de Carvão Pequeno
6. Saco de Carvão Grande

**Notas**:
- Classificação não deve depender exclusivamente de análise textual do nome.
- Produtos existentes devem ser mapeados para suas respectivas classificações.
- Produtos inativos ou indisponíveis não são afetados por esta mudança.

### RF-002: Período do Mês Corrente

O período do mês corrente é definido como:

- **Início**: 00:00:00 (meia-noite) do primeiro dia do mês
- **Fim**: 23:59:59 (último segundo) do último dia do mês

**Critério temporal**: Uma venda é incluída no cálculo se sua data de venda (DataVenda) cai dentro deste intervalo.

**Exclusões explícitas**:
- Vendas do mês anterior não são incluídas
- Vendas do mês seguinte não são incluídas
- Vendas futuras não são incluídas

### RF-003: Cálculo de Totais por Categoria

Cada um dos três cards exibe o total de quantidades vendidas para suas categorias associadas no mês corrente, calculado como o somatório das quantidades (Quantidade) dos itens de venda (ItemVenda) que pertencem àquela categoria, dentro do período do mês.

**Fonte de dados**: Tabela ItemVenda (itens de venda), não estoque atual.

**O que é somado**: Campo Quantidade do item de venda.

**O que NÃO é somado**: Valores monetários, descontos ou valores totais dos itens.

### RF-004: Card 1 — Botijão de Gás P13

O primeiro card exibe dois campos numéricos:

- **Campo 1**: "Gás P13 vendido" = quantidade total de botijões P13 (cheios/novos) vendidos no mês
- **Campo 2**: "Vasilhames P13 vendidos" = quantidade total de vasilhames P13 (vazios/retornados) vendidos no mês

Ambos os campos são calculados independentemente a partir de seus respectivos grupos de produtos.

### RF-005: Card 2 — Água Mineral

O segundo card exibe dois campos numéricos:

- **Campo 1**: "Galões de Água vendidos" = quantidade total de galões de água (cheios/novos) vendidos no mês
- **Campo 2**: "Vasilhames de Água vendidos" = quantidade total de vasilhames de água (vazios/retornados) vendidos no mês

Ambos os campos são calculados independentemente a partir de seus respectivos grupos de produtos.

### RF-006: Card 3 — Carvão

O terceiro card exibe dois campos numéricos:

- **Campo 1**: "Sacos de Carvão Pequenos vendidos" = quantidade total de sacos pequenos vendidos no mês
- **Campo 2**: "Sacos de Carvão Grandes vendidos" = quantidade total de sacos grandes vendidos no mês

Ambos os campos são calculados independentemente a partir de seus respectivos grupos de produtos.

### RF-007: Exibição de Valor Zero

Quando não houver nenhuma venda em uma categoria de produto durante o mês corrente, o sistema deve exibir **0** para aquele campo, sem mensagens de erro ou formatações especiais.

### RF-008: Formato de Exibição

As quantidades são exibidas como **números inteiros** (sem casas decimais).

### RF-009: Padrão Visual de Responsividade

Os três cards mantêm o padrão visual SfCard (Syncfusion) já utilizado no projeto e devem ser responsivos:

- **Telas grandes** (desktop): os três cards exibidos lado a lado
- **Telas médias** (tablet): dois ou mais cards por linha, conforme Bootstrap
- **Telas pequenas** (móvel): um card por linha

### RF-010: Atualização de Dados ao Carregar a Página

Sempre que a página Index.razor é carregada ou recarregada:

- Os totais são consultados diretamente do banco de dados
- Nenhum cache local ou dados de sessão anterior são reutilizados
- Vendas criadas em outras páginas aparecem imediatamente ao abrir ou recarregar a página inicial

### RF-011: Conformidade com Arquitetura

A página Blazor **não acessa diretamente** o DbContext. Um caso de uso (ou serviço equivalente) na camada Application é responsável por:

- Consultar os itens de venda do período
- Agrupar por classificação de produto
- Retornar os totais

## Critérios de Aceitação

### AC-001: Mapeamento de Produtos Legados

Todos os produtos existentes no banco de dados são mapeados para uma das seis classificações. Nenhum produto é removido, desativado ou tem suas regras alteradas.

### AC-002: Soma de Quantidades — Gás P13

O total de "Gás P13 vendido" é o somatório correto de Quantidade de todos os ItemVenda onde o Produto tem classificação "Gás P13" e DataVenda está no período do mês corrente.

### AC-003: Soma de Quantidades — Vasilhames P13

O total de "Vasilhames P13 vendidos" é o somatório correto de Quantidade de todos os ItemVenda onde o Produto tem classificação "Vasilhame P13" e DataVenda está no período do mês corrente.

### AC-004: Soma de Quantidades — Galões de Água

O total de "Galões de Água vendidos" é o somatório correto de Quantidade de todos os ItemVenda onde o Produto tem classificação "Galão de Água" e DataVenda está no período do mês corrente.

### AC-005: Soma de Quantidades — Vasilhames de Água

O total de "Vasilhames de Água vendidos" é o somatório correto de Quantidade de todos os ItemVenda onde o Produto tem classificação "Vasilhame de Água" e DataVenda está no período do mês corrente.

### AC-006: Soma de Quantidades — Carvão Pequeno

O total de "Sacos de Carvão Pequenos vendidos" é o somatório correto de Quantidade de todos os ItemVenda onde o Produto tem classificação "Saco de Carvão Pequeno" e DataVenda está no período do mês corrente.

### AC-007: Soma de Quantidades — Carvão Grande

O total de "Sacos de Carvão Grandes vendidos" é o somatório correto de Quantidade de todos os ItemVenda onde o Produto tem classificação "Saco de Carvão Grande" e DataVenda está no período do mês corrente.

### AC-008: Sem Vendas no Período

Se nenhuma venda de uma categoria ocorreu no período, o campo correspondente exibe **0**.

### AC-009: Inclusão da Primeira Data do Mês

Vendas realizadas às 00:00:00 do primeiro dia do mês são incluídas no cálculo.

### AC-010: Exclusão de Vendas do Mês Anterior

Vendas do mês anterior não são incluídas no somatório.

### AC-011: Exclusão de Vendas do Próximo Mês

Vendas do próximo mês não são incluídas no somatório.

### AC-012: Reatividade e Atualização

Ao recarregar a página Index.razor, os totais refletem todas as vendas registradas até o momento da consulta.

### AC-013: Reutilização de Padrão Visual

O padrão SfCard do Syncfusion é mantido; nenhuma alteração de componente visual é realizada.

### AC-014: Responsividade Mantida

Os cards funcionam corretamente em breakpoints Bootstrap sem quebras de layout.

## Cenários de Usuário (User Stories)

### P1 — Gerente Acompanha Vendas Diárias

**Papel**: Gerente da revenda

**Tarefa**: Verificar quantos produtos foram vendidos até agora no mês corrente.

**Situação**:
- Gerente acessa a página inicial (Index.razor) no início da manhã.
- Os três cards são exibidos com os totais de vendas do mês até a data anterior.
- Após cada venda registrada no sistema (em qualquer página), o gerente pode recarregar a página inicial para ver os novos totais.

**Resultado esperado**:
- Cada card exibe os dois campos (ex: "Gás P13 vendido" e "Vasilhames P13 vendidos").
- Números são inteiros e representam corretamente o volume vendido.
- Após recarregar, os novos registros de venda aparecem nos totais.

---

### P2 — Sem Vendas no Mês

**Papel**: Gerente

**Tarefa**: Verificar que o sistema está funcionando mesmo quando não há vendas.

**Situação**:
- É o primeiro dia do mês; ainda não houve nenhuma venda.
- Gerente acessa a página inicial.

**Resultado esperado**:
- Todos os seis campos (nos três cards) exibem **0**.
- Nenhuma mensagem de erro ou comportamento anômalo.
- Assim que a primeira venda for registrada, o campo correspondente é atualizado.

---

### P3 — Distinção Entre Produtos com Mesmo Nome Base

**Papel**: Gerente

**Tarefa**: Acompanhar vendas de vasilhames versus produtos cheios.

**Situação**:
- Durante o mês, foram vendidos 50 botijões P13 novos e 30 vasilhames P13 retornados.
- Gerente acessa a página inicial.

**Resultado esperado**:
- Card 1 exibe: "Gás P13 vendido: 50" e "Vasilhames P13 vendidos: 30".
- Os dois valores são claramente separados e independentes.
- Não há confusão entre as duas categorias.

---

## Entidades e Conceitos Principais

### Produto (Domínio)

- Entidade existente no sistema.
- **Nova propriedade**: Classificação de tipo (uma das seis categorias).
- Nomes existentes: "Botijão P13", "Vasilhame P13", "Galão Água", "Vasilhame Água", "Carvão Pequeno", "Carvão Grande".

### ItemVenda (Domínio)

- Entidade existente; representa cada item dentro de uma venda.
- Propriedades relevantes: Quantidade, Produto, Venda.
- Venda contém a data (DataVenda).

### Venda (Domínio)

- Entidade existente; representa uma transação de venda.
- Propriedade: DataVenda (data e hora da venda).

### Classificação de Produto (Nova Conceituação)

- Atributo que distingue produtos de mesmo tipo funcional (cheio vs. vazio).
- Associado a Produto para permitir cálculos agregados.

## Hipóteses e Suposições

1. **Período Bem-Definido**: O "mês corrente" é bem definido como primeiro até último dia, sem ambiguidades de fuso horário ou períodos sobrepostos.

2. **Dados Históricos Consistentes**: Todas as vendas anteriores têm DataVenda preenchida corretamente.

3. **Sem Venda com DataVenda Nula**: Nenhuma venda no banco de dados tem campo DataVenda nulo.

4. **Classificação Determinística**: Cada produto pode ser univocamente associado a uma das seis classificações.

5. **Sem Replicação de Dados**: Não há dados duplicados ou registros fantasma em ItemVenda ou Venda que possam distorcer os totais.

6. **Venda Efetiva**: Uma venda só é incluída no cálculo se foi confirmada e está registrada na tabela Venda.

7. **Acesso de Leitura**: A query deve apenas ler dados; nenhuma modificação é feita durante a consulta dos totais.

8. **Performance Aceitável**: A consulta dos totais mensais é executada rapidamente, mesmo com histórico de vendas grande.

## Casos Negativos e Tratamento de Erros

### CN-001: Classificação de Produto Ausente

Se um produto não foi associado a uma classificação durante a migração, ele é excluído do cálculo para todos os cards.

**Tratamento**: Logs registram o produto não classificado; o gerente investiga na tela de produtos. Não afeta a funcionalidade dos cards.

### CN-002: DataVenda Inválida

Se uma venda tem DataVenda em formato inconsistente ou nulo, ela não é incluída no período corrente.

**Tratamento**: Validação de banco de dados garante que DataVenda nunca é nula em novas vendas. Dados legados sem DataVenda são tratados como vendas "sem data" e excluídas.

### CN-003: Quantidade Negativa

Se um ItemVenda tem Quantidade negativa (caso anômalo), ele é incluído no somatório com seu valor (negativo).

**Tratamento**: A regra de negócio garante que quantidade sempre é > 0 no momento da criação de venda. Se há dados corrompidos, o valor reflete a realidade do banco.

### CN-004: Período de Transição (Meia-Noite)

Se uma venda é registrada exatamente às 00:00:00 do primeiro dia, ela é **incluída**. Se registrada às 00:00:00 do primeiro dia do próximo mês, é **excluída**.

**Tratamento**: O sistema usa comparação de data/hora com precisão de segundo; não há ambiguidade.

### CN-005: Nenhum Produto da Categoria no Banco

Se nenhum produto existe para uma classificação (ex: nenhum "Saco de Carvão Grande"), o campo correspondente exibe **0** e continua funcionando.

## Regras Especiais e Restrições

1. **Sem Alteração de Regras Existentes**: Nenhuma mudança nas regras de estoque, desconto de P13, forma de pagamento ou qualquer outra regra de negócio já implementada.

2. **Sem Remoção de Produtos**: Produtos não são removidos, apenas classificados.

3. **Sem Dados de Sessão**: Totais são sempre consultados do banco, nunca reutilizados da sessão ou cache local.

4. **Português em Rótulos**: Todos os rótulos exibidos ao usuário estão em português.

5. **Inteiros Somente**: Quantidades são exibidas sem casas decimais.

6. **SfCard Preservado**: Nenhuma alteração visual ou estrutural ao componente SfCard do Syncfusion.

## Métricas e Validação de Sucesso

| Critério | Como Validar | Resultado Esperado |
| --- | --- | --- |
| Soma P13 | Query banco para mês 11/2026 com 100 vendas P13, 50 vasilhames | Totais corretos e independentes |
| Inclusão Primeira Data | Venda de 1 un. P13 em 2026-11-01 00:00:00 | Incluída no total de novembro |
| Exclusão Mês Anterior | Venda em 2026-10-31 | Não aparece em novembro |
| Zero sem Vendas | Nenhuma venda de Carvão Grande em um mês | Campo exibe 0 |
| Responsividade | Redimensionar janela do navegador | Cards mantêm layout sem quebra |
| Atualização Live | Registrar venda, recarregar Index.razor | Novo total aparece imediatamente |

## Dependências e Integração

- **Tabelas Afetadas**: Produto (nova coluna de classificação), Venda (uso de DataVenda), ItemVenda (leitura de Quantidade).
- **Camadas Envolvidas**: 
  - Application: Novo caso de uso para consulta de totais
  - Domain: Classificação como enum ou concept
  - Infrastructure: Repositório de Venda ou query specializada
  - Blazor: Componente/página Index.razor atualizado
- **Migrações EF Core**: Necessária para adicionar classificação de produtos.

## Fora do Escopo

1. **Filtros Customizados de Período**: O sistema exibe apenas o mês corrente; não há opção de escolher outros períodos.

2. **Comparação com Meses Anteriores**: Não há gráficos ou comparativos de desempenho entre meses.

3. **Alertas ou Notificações**: Não há alertas automáticos se vendas caem abaixo de um threshold.

4. **Exportação de Dados**: Não há funcionalidade de download ou relatório gerado pelos cards.

5. **Histórico de Alterações**: O sistema não rastreia quando um produto é reclassificado.

6. **Produtos sem Classificação**: Produtos que não se encaixam nas seis categorias não aparecem nos cards (nem geram erro).

## Próximos Passos (Implantação)

1. Criar ou atualizar a especificação de classificação de produtos.
2. Planejar e executar migração de dados para classificar produtos existentes.
3. Implementar caso de uso para consulta de totais mensais.
4. Atualizar página Index.razor com componentes dos três cards.
5. Adicionar testes focados de cálculo de totais.
6. Validar responsividade em múltiplos dispositivos.
7. Testar com dados históricos e futuros.
8. Revisar arquitetura com equipe antes de implementação.
