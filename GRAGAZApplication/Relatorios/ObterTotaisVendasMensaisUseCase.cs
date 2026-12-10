using GraGasJM.Application.Common;
using GraGasJM.Models;

namespace GraGasJM.Application.Relatorios;

public class ObterTotaisVendasMensaisUseCase : IObterTotaisVendasMensaisUseCase
{
    private readonly IRelatorioVendaRepository _repository;

    public ObterTotaisVendasMensaisUseCase(IRelatorioVendaRepository repository)
    {
        _repository = repository;
    }

    public async Task<OperationResult<TotaisVendasMensaisDto>> ExecuteAsync(
        ObterTotaisVendasMensaisCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.Ano <= 0)
        {
            return OperationResult<TotaisVendasMensaisDto>.Failure("O ano informado é inválido");
        }

        if (command.Mes is < 1 or > 12)
        {
            return OperationResult<TotaisVendasMensaisDto>.Failure("O mês informado é inválido");
        }

        try
        {
            var resultados = await _repository.ObterTotaisVendasMensaisAsync(
                command.Ano,
                command.Mes,
                cancellationToken);

            var porClassificacao = resultados.ToDictionary(r => r.Classificacao);
            var classificacoes = Enum.GetValues<ClassificacaoProduto>();
            var vendas = classificacoes.Select(classificacao =>
            {
                porClassificacao.TryGetValue(classificacao, out var resultado);
                return new VendaPorClassificacaoDto(
                    classificacao,
                    resultado?.TotalVendas ?? 0m,
                    resultado?.QuantidadeItensVendidos ?? 0);
            }).ToList();

            return OperationResult<TotaisVendasMensaisDto>.Success(
                new TotaisVendasMensaisDto(command.Ano, command.Mes, vendas));
        }
        catch (Exception)
        {
            return OperationResult<TotaisVendasMensaisDto>.Failure(
                "Não foi possível consultar os totais de vendas mensais");
        }
    }
}
