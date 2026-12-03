using PrestamosFinancieros.Aplicacion.DTOs;
using PrestamosFinancieros.Aplicacion.Resultados;

namespace PrestamosFinancieros.Aplicacion.Interfaces;

public interface IPrestamoAppService
{
    Task<ResultadoOperacion<PrestamoDTO>> RegistrarAsync(string usuarioId, RegistroPrestamoDTO datos, CancellationToken ct = default);
    Task<ResultadoOperacion<CatalogosPrestamoDTO>> CatalogosAsync(CancellationToken ct = default);
    Task<ResultadoOperacion<IReadOnlyList<OpcionDTO>>> BuscarClientesAsync(string? buscar, CancellationToken ct = default);
}
