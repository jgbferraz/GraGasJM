# Quickstart: validar venda com multiplos itens

## Pre-requisitos

- .NET 10 SDK instalado.
- Solucao restaurada.
- Banco SQLite disponivel em `GRAGAZBlazor/App_Data/gragas.db`.

## Executar testes focados

```powershell
dotnet test tests/GraGasJM.Application.Tests/GraGasJM.Application.Tests.csproj
```

## Cenarios da funcionalidade

1. Criar uma venda com dois produtos ativos e estoque suficiente.
2. Criar uma venda P13 em dinheiro ou PIX e confirmar R$ 3,00 de desconto por unidade.
3. Criar uma venda P13 em cartao e confirmar que o desconto nao e aplicado.
4. Tentar vender sem itens e confirmar a rejeicao.
5. Tentar usar quantidade zero ou negativa e confirmar a rejeicao.
6. Tentar usar produto inativo e confirmar a rejeicao.
7. Tentar vender quantidade acima do estoque e confirmar a disponibilidade exibida.
8. Simular falha tecnica ao salvar e confirmar que venda e baixa nao permanecem gravadas.

## Validacao manual no Blazor

```powershell
dotnet run --project GRAGAZBlazor/GraGasJM.csproj
```

Na pagina `/venda/nova`:

- selecione pelo menos dois produtos;
- informe quantidades validas;
- confirme o total e o estoque apos finalizar;
- repita o fluxo com P13 em dinheiro, PIX e cartao;
- tente finalizar sem itens ou acima do estoque e confira a mensagem exibida.
