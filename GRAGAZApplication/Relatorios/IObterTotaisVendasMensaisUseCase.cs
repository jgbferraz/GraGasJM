using GraGasJM.Application.Common;

namespace GraGasJM.Application.Relatorios;

public interface IObterTotaisVendasMensaisUseCase
{
    Task<OperationResult<TotaisVendasMensaisDto>> ExecuteAsync(
        ObterTotaisVendasMensaisCommand command,
        CancellationToken cancellationToken = default);
}
