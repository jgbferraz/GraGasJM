# Research: Registro de venda com multiplos itens

## Decisao 1: entrada da venda

- **Decisao**: usar `CriarVendaCommand` e `CriarVendaItemCommand` na camada Application.
- **Motivo**: separa entrada da interface das entidades de persistencia e segue os padroes dos casos de uso existentes.
- **Alternativas consideradas**: passar entidades `Venda` e `ItemVenda` diretamente; rejeitada por acoplar Blazor ao modelo persistente e permitir alteracoes fora das regras.

## Decisao 2: persistencia atomica

- **Decisao**: usar `IUnitOfWork.ExecuteInTransactionAsync` e `SaveChangesAsync` para incluir venda e itens na mesma transacao.
- **Motivo**: o banco deve manter venda e estoque coerentes em sucesso ou falha.
- **Alternativas consideradas**: salvar a venda e o estoque em chamadas separadas; rejeitada por permitir venda sem baixa ou baixa sem venda.

## Decisao 3: politica de preco P13

- **Decisao**: centralizar o calculo em `VendaPricingPolicy`.
- **Motivo**: evita duplicar a regra em Blazor e Application.
- **Alternativas consideradas**: calcular diretamente na pagina; rejeitada pela constituicao e pelo risco de divergencia.

## Decisao 4: validacao tecnica de estoque

- **Decisao**: o caso de uso deve validar quantidade, produto ativo, estoque disponivel e forma de pagamento antes de persistir.
- **Motivo**: a interface melhora a experiencia, mas nao pode ser a unica fronteira da regra.
- **Alternativas consideradas**: validar apenas no Razor; rejeitada por permitir chamadas diretas ao caso de uso com dados invalidos.

## Lacuna identificada

A implementacao atual altera `QuantidadeEstoque` antes de entrar na transacao. Em uma falha tecnica real, o DbContext pode manter o valor rastreado em memoria mesmo apos rollback. O plano deve considerar restaurar o estoque ou realizar as alteracoes dentro da fronteira transacional e garantir que o estado em memoria seja consistente apos falha.
