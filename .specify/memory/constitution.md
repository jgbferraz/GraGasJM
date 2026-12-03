# Constituição do GraGasJM

## Arquitetura

- O projeto usa separação em Blazor, Application, Domain e Infrastructure.
- Blazor não acessa diretamente o `DbContext`.
- Casos de uso ficam em `GRAGAZApplication`.
- Entidades e enums do domínio ficam em `GRAGAZDomain`.
- EF Core, SQLite e repositórios ficam em `GRAGAZInfrastructure`.

## Casos de uso

- Use interfaces e classes `*UseCase`.
- Use comandos para entrada.
- Use `OperationResult<T>` para erros esperados.
- Use repositórios e `IUnitOfWork`.

## Domínio

- Compra aumenta estoque.
- Venda diminui estoque.
- Venda não pode exceder estoque disponível.
- Venda deve conter pelo menos um item.
- Compra deve conter pelo menos um item.
- P13 pago em dinheiro ou PIX recebe R$ 3,00 de desconto por unidade.

## Persistência

- Use transações para venda ou compra com alteração de estoque.
- Use precisão `18,2` para valores monetários.
- Use SQLite e EF Core.

## Qualidade

- Toda regra nova deve ter caso positivo e negativo.
- Novas regras de aplicação devem ter testes focados.
- A implementação não pode contradizer esta constituição sem revisão explícita.
