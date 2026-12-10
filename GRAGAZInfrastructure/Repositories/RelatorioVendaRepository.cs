using GraGasJM.Application.Relatorios;
using GraGasJM.Data;
using GraGasJM.Models;
using Microsoft.EntityFrameworkCore;

namespace GraGasJM.Infrastructure.Repositories;

public class RelatorioVendaRepository : IRelatorioVendaRepository
{
    private readonly ApplicationDbContext _dbContext;

    public RelatorioVendaRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<VendaMensalPorClassificacao>> ObterTotaisVendasMensaisAsync(
        int ano,
        int mes,
        CancellationToken cancellationToken = default)
    {
        var inicio = new DateTime(ano, mes, 1, 0, 0, 0, DateTimeKind.Local);
        var fim = inicio.AddMonths(1);

        return await _dbContext.ItensVenda
            .AsNoTracking()
            .Where(item =>
                item.Venda != null &&
                item.Produto != null &&
                item.Produto.Classificacao != null &&
                item.Venda.DataVenda >= inicio &&
                item.Venda.DataVenda < fim)
            .GroupBy(item => item.Produto!.Classificacao!.Value)
            .Select(grupo => new VendaMensalPorClassificacao(
                grupo.Key,
                grupo.Sum(item => item.Quantidade * item.PrecoUnitario),
                grupo.Sum(item => item.Quantidade)))
            .ToListAsync(cancellationToken);
    }
}
