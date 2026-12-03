# Registro de venda com múltiplos itens

## Estado

Especificação pronta para revisão.

## Objetivo

Permitir o registro de uma venda com vários produtos, validar estoque e registrar
a baixa em uma única transação.

## Requisitos

1. Informar data e forma de pagamento.
2. Permitir nome do cliente e observações opcionais.
3. Permitir adicionar pelo menos um produto ativo.
4. Permitir quantidade inteira maior que zero.
5. Rejeitar produto inexistente ou inativo.
6. Rejeitar quantidade acima do estoque disponível.
7. Aplicar R$ 3,00 de desconto por unidade P13 em dinheiro ou PIX.
8. Calcular o valor total da venda.
9. Diminuir o estoque de todos os itens.
10. Confirmar venda e estoque na mesma transação.

## Critérios de aceitação

- Venda sem itens é rejeitada.
- Quantidade inválida é rejeitada.
- Produto inativo é rejeitado.
- Estoque insuficiente é rejeitado com disponibilidade atual.
- P13 em dinheiro ou PIX usa o preço com desconto.
- P13 em cartão mantém o preço normal.
- Falha técnica desfaz venda e baixa de estoque.
- Venda válida retorna o identificador criado.
