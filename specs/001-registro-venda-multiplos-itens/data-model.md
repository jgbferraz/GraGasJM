# Data Model: Registro de venda com multiplos itens

## Venda

Campos existentes em `GRAGAZDomain/Models/Venda.cs`:

- `Id`: inteiro, chave primaria.
- `DataVenda`: obrigatoria.
- `NomeCliente`: opcional, ate 200 caracteres.
- `Observacoes`: opcional, ate 500 caracteres.
- `ValorTotal`: decimal calculado pelos subtotais.
- `FormaPagamento`: enum valido.
- `Itens`: colecao de `ItemVenda`.

## ItemVenda

Campos existentes em `GRAGAZDomain/Models/ItemVenda.cs`:

- `Id`: inteiro, chave primaria.
- `VendaId`: chave estrangeira.
- `ProdutoId`: chave estrangeira.
- `Quantidade`: inteiro maior que zero.
- `PrecoUnitario`: decimal maior que zero.
- `Subtotal`: quantidade multiplicada pelo preco unitario.

## Produto

Dados usados pela venda:

- `Id`
- `Nome`
- `Ativo`
- `PrecoVenda`
- `QuantidadeEstoque`

## Relacionamentos

- Uma `Venda` possui muitos `ItemVenda`.
- Um `Produto` pode aparecer em muitos `ItemVenda`.
- `ItemVenda` pertence a uma venda e referencia um produto.

## Regras de validacao

- A venda precisa de pelo menos um item.
- Cada quantidade precisa ser maior que zero.
- Cada produto precisa existir e estar ativo.
- A quantidade solicitada nao pode exceder o estoque disponivel.
- P13 em `DinheiroPix` recebe R$ 3,00 de desconto por unidade.
- P13 em debito ou credito mantem o preco normal.
- O valor total usa `decimal` e e composto pelos subtotais dos itens.
