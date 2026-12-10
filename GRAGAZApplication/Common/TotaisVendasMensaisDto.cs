namespace GraGasJM.Application.Common;

public record TotaisVendasMensaisDto(
    int Ano,
    int Mes,
    IReadOnlyList<VendaPorClassificacaoDto> VendasPorClassificacao);
