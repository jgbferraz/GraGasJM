using GraGasJM.Application.Abstractions;
using GraGasJM.Application.Common;
using GraGasJM.Models;

namespace GraGasJM.Application.Vendas;

public class CriarVendaUseCase : ICriarVendaUseCase
{
    private readonly IProdutoRepository _produtoRepository;
    private readonly IVendaRepository _vendaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CriarVendaUseCase(
        IProdutoRepository produtoRepository,
        IVendaRepository vendaRepository,
        IUnitOfWork unitOfWork)
    {
        _produtoRepository = produtoRepository;
        _vendaRepository = vendaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult<int>> ExecutarAsync(CriarVendaCommand command, CancellationToken cancellationToken = default)
    {
        if (command.Itens.Count == 0)
        {
            return OperationResult<int>.Failure("Adicione pelo menos um item à venda");
        }

        if (!Enum.IsDefined(typeof(FormaPagamento), command.FormaPagamento))
        {
            return OperationResult<int>.Failure("Forma de pagamento inválida");
        }

        // Pré-validação: buscar todos os produtos e validar antes de entrar na transação
        var produtosValidacao = new Dictionary<int, Produto>();
        foreach (var itemCommand in command.Itens)
        {
            if (itemCommand.Quantidade <= 0)
            {
                return OperationResult<int>.Failure("A quantidade de todos os itens deve ser maior que zero");
            }

            var produto = await _produtoRepository.ObterPorIdAsync(itemCommand.ProdutoId, cancellationToken);
            if (produto is null || !produto.Ativo)
            {
                return OperationResult<int>.Failure("Produto inválido ou inativo");
            }

            if (produto.QuantidadeEstoque < itemCommand.Quantidade)
            {
                return OperationResult<int>.Failure($"Estoque insuficiente para {produto.Nome}. Disponível: {produto.QuantidadeEstoque}");
            }

            produtosValidacao[itemCommand.ProdutoId] = produto;
        }

        var venda = new Venda
        {
            DataVenda = command.DataVenda,
            NomeCliente = command.NomeCliente,
            Observacoes = command.Observacoes,
            FormaPagamento = command.FormaPagamento
        };

        // Executar dentro da transação: validação, montagem da venda e atualização de estoque
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            foreach (var itemCommand in command.Itens)
            {
                var produto = produtosValidacao[itemCommand.ProdutoId];

                // Revalidar dentro da transação para garantir consistência
                if (produto.QuantidadeEstoque < itemCommand.Quantidade)
                {
                    throw new InvalidOperationException($"Estoque insuficiente para {produto.Nome}. Disponível: {produto.QuantidadeEstoque}");
                }

                // Atualizar estoque dentro da transação
                produto.QuantidadeEstoque -= itemCommand.Quantidade;

                var precoUnitario = VendaPricingPolicy.CalcularPrecoUnitario(
                    produto.PrecoVenda,
                    command.FormaPagamento,
                    produto.Nome);

                venda.Itens.Add(new ItemVenda
                {
                    ProdutoId = produto.Id,
                    Quantidade = itemCommand.Quantidade,
                    PrecoUnitario = precoUnitario
                });
            }

            venda.ValorTotal = venda.Itens.Sum(i => i.Subtotal);

            await _vendaRepository.AdicionarAsync(venda, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }, cancellationToken);

        return OperationResult<int>.Success(venda.Id);
    }
}