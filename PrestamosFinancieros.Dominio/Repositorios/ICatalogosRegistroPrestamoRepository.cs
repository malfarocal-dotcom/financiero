using PrestamosFinancieros.Dominio.Entidades;

namespace PrestamosFinancieros.Dominio.Repositorios;

public interface ICatalogosRegistroPrestamoRepository
{
    Task<IReadOnlyList<OpcionCatalogo>> BuscarClientesActivosAsync(string? buscar, CancellationToken ct = default);
    Task<IReadOnlyList<TipoPrestamo>> ListarTiposAsync(CancellationToken ct = default);
    Task<IReadOnlyList<OpcionCatalogo>> ListarModalidadesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<OpcionCatalogo>> ListarMonedasAsync(CancellationToken ct = default);
    Task<string?> ObtenerEmpleadoPorUsuarioAsync(string usuarioId, CancellationToken ct = default);
}
