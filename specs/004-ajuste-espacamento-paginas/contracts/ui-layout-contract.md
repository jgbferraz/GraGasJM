# UI Layout Contract: Home, Produtos, Vendas e Compras

## Purpose

Definir o contrato de consistência visual mínimo para as páginas operacionais da feature.

## Contract Scope

- `GRAGAZBlazor/Pages/Index.razor`
- `GRAGAZBlazor/Pages/Produtos.razor`
- `GRAGAZBlazor/Pages/Vendas.razor`
- `GRAGAZBlazor/Pages/Compras.razor`

## Structural Contract

1. Cada página deve conter:
   - bloco de cabeçalho (`título` + opcional `ações`);
   - bloco principal de conteúdo em cartão;
   - estado visual para carregamento e vazio.
2. A Home deve conter separação clara entre:
   - bloco de KPIs;
   - bloco de alerta de estoque;
   - bloco de grade de resumo.
3. Produtos, Vendas e Compras devem compartilhar o mesmo padrão de:
   - alinhamento de ações;
   - mensagens de estado;
   - contêiner de grid.

## Visual Contract

1. Espaçamentos verticais entre blocos devem ser explícitos e consistentes.
2. Blocos de alerta não podem estar visualmente colados aos blocos adjacentes.
3. O padrão visual deve permanecer legível em desktop e em larguras menores usuais.
4. Textos de interface e mensagens devem permanecer em português.

## Non-Functional Contract

1. Não alterar regras de negócio, cálculos, filtros ou comportamento de dados.
2. Não alterar contratos de aplicação, domínio ou infraestrutura.
3. Mudanças devem permanecer concentradas na camada Blazor/UI.
