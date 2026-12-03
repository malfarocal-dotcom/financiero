using PrestamosFinancieros.Aplicacion.DTOs;
using PrestamosFinancieros.Aplicacion.Resultados;

namespace PrestamosFinancieros.Aplicacion.Interfaces;

public interface ICronogramaAppService
{
    Task<ResultadoOperacion<IReadOnlyList<OpcionDTO>>> BuscarPrestamosAsync(string? buscar, CancellationToken ct = default);
    Task<ResultadoOperacion<FichaCronogramaDTO>> ConsultarAsync(string prestamoId, CancellationToken ct = default);
    Task<ResultadoOperacion<CronogramaDTO>> GenerarAsync(string prestamoId, CancellationToken ct = default);
}
