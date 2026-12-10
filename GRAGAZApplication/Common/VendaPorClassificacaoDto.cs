using GraGasJM.Models;

namespace GraGasJM.Application.Common;

public record VendaPorClassificacaoDto(
    ClassificacaoProduto Classificacao,
    decimal TotalVendas,
    int QuantidadeItensVendidos);
