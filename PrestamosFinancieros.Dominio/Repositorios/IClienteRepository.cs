using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.ObjetosValor;

namespace PrestamosFinancieros.Dominio.Repositorios;

/// <summary>
/// Puerto del agregado Cliente. La implementación combina Personas y Clientes
/// dentro de una transacción para mantener la normalización de la BD.
/// </summary>
public interface IClienteRepository
{
    Task<Cliente?> ObtenerPorIdAsync(ClienteId id, CancellationToken cancellationToken = default);

    Task<Cliente?> ObtenerPorNumeroDocumentoAsync(string numeroDocumento, CancellationToken cancellationToken = default);

    /// <param name="excluirId">Cuando se valida unicidad en una actualización, excluye al propio cliente (equivalente a "AND ClienteID &lt;&gt; @ClienteID").</param>
    Task<bool> ExisteConNumeroDocumentoAsync(string numeroDocumento, ClienteId? excluirId = null, CancellationToken cancellationToken = default);

    Task<bool> TienePrestamosNoCanceladosAsync(ClienteId id, CancellationToken cancellationToken = default);

    Task<bool> TieneSolicitudesEnEvaluacionAsync(ClienteId id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Cliente>> ListarAsync(int pagina = 1, int registrosPorPagina = 20, CancellationToken cancellationToken = default);

    Task AgregarAsync(Cliente cliente, CancellationToken cancellationToken = default);

    Task ActualizarAsync(Cliente cliente, CancellationToken cancellationToken = default);

    /// <summary>Ejecuta la baja lógica de spClientesEliminar.</summary>
    Task DesactivarAsync(ClienteId id, CancellationToken cancellationToken = default);
}
