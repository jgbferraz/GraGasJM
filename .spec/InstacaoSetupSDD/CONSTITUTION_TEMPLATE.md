# Constituição do GraGasJM

Esta constituição define regras permanentes. Uma especificação não deve
contradizer estas regras sem explicar e aprovar explicitamente a mudança.

## 1. Arquitetura em camadas

- Interface: `GRAGAZBlazor`
- Aplicação: `GRAGAZApplication`
- Domínio: `GRAGAZDomain`
- Infraestrutura: `GRAGAZInfrastructure`

A camada Blazor não deve acessar diretamente o `DbContext`. Regras de negócio
devem ficar em casos de uso, políticas ou entidades.

## 2. Casos de uso

- Use classes `*UseCase` e interfaces `I*UseCase`.
- Use um comando para entrada de dados.
- Retorne `OperationResult<T>` para falhas esperadas de negócio.
- Lance exceções apenas para falhas técnicas não esperadas.
- Valide entrada antes de criar ou modificar entidades.

## 3. Persistência

- Use repositórios para acesso a entidades.
- Use `IUnitOfWork` para `SaveChangesAsync` e transações.
- Operações de compra ou venda e a alteração de estoque devem ser transacionais.
- Não use tipos de ponto flutuante para dinheiro.
- Preserve precisão de dois dígitos para valores monetários.

## 4. Estoque

- Compra aumenta estoque.
- Venda diminui estoque.
- Não permita venda acima do estoque disponível.
- Não permita quantidade, preço ou estoque negativo fora das regras existentes.
- Não altere estoque diretamente em uma página Razor.

## 5. Regras de venda

- Uma venda deve conter pelo menos um item.
- Cada produto deve estar ativo.
- O preço de venda pode usar `VendaPricingPolicy`.
- Atualmente, P13 vendido em dinheiro ou PIX recebe R$ 3,00 de desconto por
  unidade.

## 6. Qualidade

- Alterações em casos de uso devem ter testes focados.
- Novas regras devem ter pelo menos um caso positivo e um caso negativo.
- Execute primeiro o teste do projeto e o símbolo diretamente alterado.
- Não altere cobertura ou infraestrutura sem relação com a especificação.

## 7. Interface

- Use português claro no texto para o usuário.
- Não mostre detalhes internos de exceções.
- Preserve o comportamento visual existente.
- Exiba mensagens de validação relevantes e acionáveis.

## 8. Especificações

Toda nova feature deve ter:

- objetivo;
- requisitos funcionais;
- regras de negócio;
- critérios de aceitação;
- casos de teste;
- impacto nos projetos existentes;
- plano de implementação;
- verificação.

## 9. Atualização desta constituição

Uma mudança nesta constituição exige:

- alteração explícita no documento;
- justificativa;
- revisão das especificações afetadas;
- atualização do código ou dos testes quando necessário.
