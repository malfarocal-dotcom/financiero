using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.ObjetosValor;

namespace PrestamosFinancieros.Dominio.Repositorios;

/// <summary>Puerto de persistencia del agregado Préstamo.</summary>
public interface IPrestamoRepository
{
    Task<Prestamo?> ObtenerPorIdAsync(PrestamoId id, CancellationToken ct = default);
    Task<IReadOnlyList<OpcionCatalogo>> BuscarParaCronogramaAsync(string? buscar, CancellationToken ct = default);
    Task<bool> ClienteTieneMoraOIncumplimientoAsync(ClienteId clienteId, CancellationToken cancellationToken = default);
    Task AgregarAsync(Prestamo prestamo, CancellationToken cancellationToken = default);
}
