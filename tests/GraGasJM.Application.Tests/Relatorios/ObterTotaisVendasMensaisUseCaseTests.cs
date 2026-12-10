using GraGasJM.Application.Relatorios;
using GraGasJM.Application.Common;
using GraGasJM.Models;

namespace GraGasJM.Application.Tests.Relatorios;

public class ObterTotaisVendasMensaisUseCaseTests
{
    [Fact]
    public async Task Deve_retornar_agregacao_valida_de_p13()
    {
        var useCase = CriarUseCase(
            new VendaMensalPorClassificacao(ClassificacaoProduto.GasP13, 1150m, 10));

        var result = await useCase.ExecuteAsync(new ObterTotaisVendasMensaisCommand(2026, 12));

        Assert.True(result.IsSuccess);
        var p13 = result.Value!.VendasPorClassificacao
            .Single(v => v.Classificacao == ClassificacaoProduto.GasP13);
        Assert.Equal(10, p13.QuantidadeItensVendidos);
        Assert.Equal(1150m, p13.TotalVendas);
    }

    [Fact]
    public async Task Deve_retornar_zero_quando_mes_nao_tem_p13()
    {
        var useCase = CriarUseCase(
            new VendaMensalPorClassificacao(ClassificacaoProduto.GalaoDeAgua, 36m, 2));

        var result = await useCase.ExecuteAsync(new ObterTotaisVendasMensaisCommand(2026, 12));

        Assert.True(result.IsSuccess);
        Assert.Equal(0, ObterQuantidade(result, ClassificacaoProduto.GasP13));
        Assert.Equal(0, ObterQuantidade(result, ClassificacaoProduto.VasilhameP13));
    }

    [Fact]
    public async Task Deve_separar_p13_de_agua_e_carvao()
    {
        var useCase = CriarUseCase(
            new VendaMensalPorClassificacao(ClassificacaoProduto.GasP13, 115m, 1),
            new VendaMensalPorClassificacao(ClassificacaoProduto.GalaoDeAgua, 18m, 1),
            new VendaMensalPorClassificacao(ClassificacaoProduto.SacoCarvaoP, 25m, 1));

        var result = await useCase.ExecuteAsync(new ObterTotaisVendasMensaisCommand(2026, 12));

        Assert.True(result.IsSuccess);
        Assert.Equal(1, ObterQuantidade(result, ClassificacaoProduto.GasP13));
        Assert.Equal(1, ObterQuantidade(result, ClassificacaoProduto.GalaoDeAgua));
        Assert.Equal(1, ObterQuantidade(result, ClassificacaoProduto.SacoCarvaoP));
    }

    [Fact]
    public async Task Deve_agregar_agua_por_classificacao()
    {
        var useCase = CriarUseCase(
            new VendaMensalPorClassificacao(ClassificacaoProduto.GalaoDeAgua, 180m, 10),
            new VendaMensalPorClassificacao(ClassificacaoProduto.VasilhameDeAgua, 50m, 5));

        var result = await useCase.ExecuteAsync(new ObterTotaisVendasMensaisCommand(2026, 12));

        Assert.True(result.IsSuccess);
        Assert.Equal(10, ObterQuantidade(result, ClassificacaoProduto.GalaoDeAgua));
        Assert.Equal(5, ObterQuantidade(result, ClassificacaoProduto.VasilhameDeAgua));
    }

    [Fact]
    public async Task Deve_agregar_carvao_pequeno_e_grande_separadamente()
    {
        var useCase = CriarUseCase(
            new VendaMensalPorClassificacao(ClassificacaoProduto.SacoCarvaoP, 100m, 4),
            new VendaMensalPorClassificacao(ClassificacaoProduto.SacoCarvaoG, 180m, 6));

        var result = await useCase.ExecuteAsync(new ObterTotaisVendasMensaisCommand(2026, 12));

        Assert.True(result.IsSuccess);
        Assert.Equal(4, ObterQuantidade(result, ClassificacaoProduto.SacoCarvaoP));
        Assert.Equal(6, ObterQuantidade(result, ClassificacaoProduto.SacoCarvaoG));
    }

    [Fact]
    public async Task Deve_retornar_seis_classificacoes_mesmo_sem_vendas()
    {
        var useCase = CriarUseCase();

        var result = await useCase.ExecuteAsync(new ObterTotaisVendasMensaisCommand(2026, 12));

        Assert.True(result.IsSuccess);
        Assert.Equal(6, result.Value!.VendasPorClassificacao.Count);
        Assert.All(result.Value.VendasPorClassificacao, v => Assert.Equal(0, v.QuantidadeItensVendidos));
    }

    [Theory]
    [InlineData(0, 12)]
    [InlineData(-1, 12)]
    [InlineData(2026, 0)]
    [InlineData(2026, 13)]
    public async Task Deve_rejeitar_comando_invalido(int ano, int mes)
    {
        var useCase = CriarUseCase();

        var result = await useCase.ExecuteAsync(new ObterTotaisVendasMensaisCommand(ano, mes));

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.Error);
    }

    [Fact]
    public async Task Deve_separar_vasilhame_p13_de_gas_p13()
    {
        var useCase = CriarUseCase(
            new VendaMensalPorClassificacao(ClassificacaoProduto.GasP13, 500m, 5),
            new VendaMensalPorClassificacao(ClassificacaoProduto.VasilhameP13, 150m, 3));

        var result = await useCase.ExecuteAsync(new ObterTotaisVendasMensaisCommand(2026, 12));

        Assert.True(result.IsSuccess);
        Assert.Equal(5, ObterQuantidade(result, ClassificacaoProduto.GasP13));
        Assert.Equal(3, ObterQuantidade(result, ClassificacaoProduto.VasilhameP13));
    }

    [Fact]
    public async Task Deve_tratar_falha_do_repositorio_com_mensagem_portugues()
    {
        var useCase = new ObterTotaisVendasMensaisUseCase(
            new RelatorioVendaRepositoryFakeComExcecao());

        var result = await useCase.ExecuteAsync(new ObterTotaisVendasMensaisCommand(2026, 12));

        Assert.False(result.IsSuccess);
        Assert.Contains("Não foi possível", result.Error);
    }

    [Fact]
    public async Task Deve_incluir_mes_referencia_no_resultado()
    {
        var useCase = CriarUseCase();

        var result = await useCase.ExecuteAsync(new ObterTotaisVendasMensaisCommand(2026, 12));

        Assert.True(result.IsSuccess);
        Assert.Equal(2026, result.Value!.Ano);
        Assert.Equal(12, result.Value.Mes);
    }

    private static ObterTotaisVendasMensaisUseCase CriarUseCase(
        params VendaMensalPorClassificacao[] resultados) =>
        new(new RelatorioVendaRepositoryFake(resultados));

    private static int ObterQuantidade(
        OperationResult<TotaisVendasMensaisDto> result,
        ClassificacaoProduto classificacao) =>
        result.Value!.VendasPorClassificacao
            .Single(v => v.Classificacao == classificacao)
            .QuantidadeItensVendidos;

    private sealed class RelatorioVendaRepositoryFake(
        IReadOnlyList<VendaMensalPorClassificacao> resultados)
        : IRelatorioVendaRepository
    {
        public Task<IReadOnlyList<VendaMensalPorClassificacao>> ObterTotaisVendasMensaisAsync(
            int ano,
            int mes,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(resultados);
    }

    private sealed class RelatorioVendaRepositoryFakeComExcecao
        : IRelatorioVendaRepository
    {
        public Task<IReadOnlyList<VendaMensalPorClassificacao>> ObterTotaisVendasMensaisAsync(
            int ano,
            int mes,
            CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("Falha simulada");
    }
}
