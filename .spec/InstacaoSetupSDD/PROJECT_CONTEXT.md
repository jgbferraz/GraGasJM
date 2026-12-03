# Contexto técnico do GraGasJM

## Visão geral

O GraGasJM é um sistema Blazor Server para uma revenda familiar. Ele gerencia
produtos, compras, vendas e estoque.

O projeto usa:

- .NET 10;
- Blazor Server;
- Entity Framework Core;
- SQLite;
- Syncfusion Blazor;
- uma organização em camadas: Blazor, Application, Domain, Infrastructure.

## Estrutura real

| Área | Responsabilidade |
| --- | --- |
| `GRAGAZBlazor` | Interface, formulários, navegação e composição das dependências |
| `GRAGAZApplication` | Casos de uso, comandos e regras de aplicação |
| `GRAGAZDomain` | Entidades e enums do domínio |
| `GRAGAZInfrastructure` | EF Core, SQLite, repositórios e Unit of Work |
| `tests/GraGasJM.Application.Tests` | Testes da aplicação |

O projeto usa a camada `GraGasJM.Application` para casos de uso como criar,
remover e atualizar vendas, compras e produtos.

## Domínio

Os produtos podem pertencer às categorias definidas em `CategoriaProduto`.
Atualmente, os dados iniciais representam:

- Botijão de gás P13;
- Galão de água mineral de 20 litros;
- Saco de carvão.

Uma venda contém:

- data;
- cliente opcional;
- observações;
- forma de pagamento;
- valor total;
- uma lista de itens.

Uma compra contém:

- data;
- fornecedor opcional;
- observações;
- forma de pagamento;
- valor total;
- uma lista de itens.

Cada item possui produto, quantidade e preço unitário.

## Regras de negócio já implementadas

### Produtos

- Nome é obrigatório.
- Preço de compra deve ser maior que zero.
- Preço de venda deve ser maior que zero.
- Quantidade em estoque não pode ser negativa.
- Estoque mínimo não pode ser negativo.
- Um produto pode estar ativo ou inativo.

### Compras

- A compra deve conter pelo menos um item.
- Quantidade de cada item deve ser maior que zero.
- Preço unitário de cada item deve ser maior que zero.
- Produto deve existir e estar ativo.
- Cada item aumenta o estoque do produto.
- O valor total é a soma dos subtotais.
- Registro e atualização do estoque devem ocorrer na mesma transação.

### Vendas

- A venda deve conter pelo menos um item.
- Quantidade de cada item deve ser maior que zero.
- Forma de pagamento deve ser válida.
- Produto deve existir e estar ativo.
- A quantidade solicitada não pode exceder o estoque disponível.
- A criação da venda reduz o estoque.
- O valor total é a soma dos subtotais.
- Registro da venda e atualização do estoque devem ocorrer na mesma transação.

### Política de preço da venda

Para um produto P13 pago em dinheiro ou PIX, o sistema concede R$ 3,00 de
desconto por unidade sobre o preço de venda.

Essa regra está encapsulada em `VendaPricingPolicy`. Outras categorias e formas
de pagamento não recebem desconto por essa política.

## Formas de pagamento

- Dinheiro / PIX;
- Cartão de débito;
- Cartão de crédito.

## Persistência

O banco SQLite é `GRAGAZBlazor/App_Data/gragas.db`.

O contexto EF Core está em `GRAGAZInfrastructure/Data/ApplicationDbContext.cs`.

Os valores monetários são persistidos com precisão `18,2`. Relações principais:

- Venda possui muitos `ItemVenda`;
- Compra possui muitos `ItemCompra`;
- Produto pode ter vários itens de venda e compra;
- Itens são excluídos em cascata com o cabeçalho;
- Produtos não são excluídos se estiverem referenciados por itens.

## Casos de uso

A aplicação deve preservar a separação entre interface, casos de uso e
infraestrutura:

1. A página Razor coleta a entrada.
2. O caso de uso recebe um comando.
3. O caso de uso valida a entrada e aplica as regras.
4. Repositórios acessam entidades.
5. Unit of Work persiste alterações e controla transações.
6. O resultado retorna como `OperationResult<T>`.

## Limites conhecidos

- Não inventar regras que não estejam no código ou em uma nova especificação.
- Não modificar diretamente o `DbContext` pela interface Blazor.
- Não duplicar validações de negócio em várias páginas sem necessidade.
- Não assumir que o estoque é atualizado fora dos casos de uso de compra/venda.
- Não tratar decimal de preço como ponto flutuante.

## Fontes de verdade

Para decisões técnicas, considere nesta ordem:

1. A especificação aprovada da feature.
2. O código atual dos casos de uso.
3. O modelo EF Core.
4. As páginas Blazor que usam o caso de uso.
5. Os testes existentes.
