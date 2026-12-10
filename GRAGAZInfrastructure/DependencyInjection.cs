using GraGasJM.Application.Abstractions;
using GraGasJM.Application.Relatorios;
using GraGasJM.Data;
using GraGasJM.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GraGasJM.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection") ?? "Data Source=gragas.db"));

        services.AddScoped<IProdutoRepository, ProdutoRepository>();
        services.AddScoped<ICompraRepository, CompraRepository>();
        services.AddScoped<IVendaRepository, VendaRepository>();
        services.AddScoped<IRelatorioVendaRepository, RelatorioVendaRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}