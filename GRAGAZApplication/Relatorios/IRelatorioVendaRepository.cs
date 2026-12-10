using GraGasJM.Models;

namespace GraGasJM.Application.Relatorios;

public record VendaMensalPorClassificacao(
    ClassificacaoProduto Classificacao,
    decimal TotalVendas,
    int QuantidadeItensVendidos);

public interface IRelatorioVendaRepository
{
    Task<IReadOnlyList<VendaMensalPorClassificacao>> ObterTotaisVendasMensaisAsync(
        int ano,
        int mes,
        CancellationToken cancellationToken = default);
}
