# Exemplo de especificação: venda com múltiplos itens

Este exemplo serve como piloto para a adoção de SDD no GraGasJM.

## Objetivo

Permitir que o usuário registre uma venda contendo vários produtos, valide o
estoque de todos os itens e atualize o estoque em uma única operação.

## Escopo

Incluído:

- seleção de vários produtos ativos;
- quantidade para cada produto;
- cálculo do subtotal de cada item;
- aplicação da política de preço de P13;
- cálculo do valor total;
- registro da venda;
- baixa simultânea do estoque;
- armazenamento em transação.

Não incluído:

- cancelamento posterior da venda;
- integração com meios de pagamento;
- emissão fiscal;
- entrega ou romaneio;
- alteração de preço manual.

## Requisitos funcionais

1. O usuário deve poder selecionar pelo menos um produto ativo.
2. O usuário deve informar uma quantidade inteira maior que zero.
3. O sistema deve rejeitar venda sem itens.
4. O sistema deve rejeitar quantidade maior que o estoque disponível.
5. A forma de pagamento deve ser uma opção válida.
6. O sistema deve calcular o subtotal de cada item.
7. O sistema deve calcular o valor total da venda.
8. O sistema deve armazenar nome do cliente e observações, quando informados.
9. A venda e a baixa de estoque devem ser confirmadas juntas.
10. Em caso de erro, nenhuma baixa parcial deve permanecer.

## Regras de negócio

- P13 em dinheiro ou PIX recebe R$ 3,00 de desconto por unidade.
- P13 em cartão mantém o preço de venda sem desconto.
- Outros produtos não recebem desconto nesta política.
- O preço unitário de uma venda deve ser maior que zero.
- O valor total usa duas casas decimais.

## Critérios de aceitação

- Uma venda com dois itens válidos registra a venda e diminui os estoques.
- Uma venda sem itens retorna erro.
- Quantidade zero ou negativa retorna erro.
- Produto inexistente ou inativo retorna erro.
- Estoque insuficiente retorna o nome do produto e a quantidade disponível.
- Falha técnica durante a gravação desfaz todas as alterações.
- P13 em dinheiro ou PIX usa o preço já descontado.

## Estrutura técnica provável

- `VendaForm.razor` coleta e exibe os dados.
- `CriarVendaUseCase` aplica regras e monta a entidade.
- `CriarVendaCommand` transporta os dados.
- `VendaPricingPolicy` calcula o preço unitário.
- `IVendaRepository` persiste a venda.
- `IProdutoRepository` consulta e atualiza os produtos.
- `IUnitOfWork` coordena a transação.

## Plano de testes

- Criar venda com múltiplos itens válidos.
- Criar venda sem itens.
- Criar venda com quantidade inválida.
- Criar venda com produto inativo.
- Criar venda com estoque insuficiente.
- Validar desconto P13 em dinheiro ou PIX.
- Confirmar que o sistema não altera estoque em falha de persistência.
